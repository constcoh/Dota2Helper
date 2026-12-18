using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Dota2Helper.Core;
using Tesseract;

namespace Dota2Helper.WinFormApp.InputControllers
{
    public class Dota2ScreenParser
    {
        private const int XMin = 152;
        private const int XMax = 255;

        private const int YBaseWhite = 75;
        private const int YBaseBlack = 394;
        private const int DyHero = 59;

        private const int DyHeroToMin = 22;
        private const int DyHeroToMax = 33;
        private const int Dy2LineHeroToMin = 16;
        private const int Dy2LineHeroToMax = 42;

        private const int TextScale = 3;
        private const int OutputBorder = 12;

        private static readonly object EngineLock = new object();
        private static TesseractEngine _engine;

        static Dota2ScreenParser()
        {
            AppDomain.CurrentDomain.ProcessExit += (sender, args) =>
            {
                lock (EngineLock)
                {
                    _engine?.Dispose();
                    _engine = null;
                }
            };
        }

        public string[] GetGame(byte[] memory)
        {
            var result = new string[10];

            using (var ms = new MemoryStream(memory))
            using (var screenshot = new Bitmap(ms))
            {
                var height = DyHeroToMax - DyHeroToMin + 1;
                var height2Line = Dy2LineHeroToMax - Dy2LineHeroToMin + 1;
                var width = XMax - XMin + 1;

                // TesseractEngine is not thread-safe and is expensive to create,
                // so keep one instance and serialize access to it.
                lock (EngineLock)
                {
                    var engine = GetEngine();

                    for (int i = 0; i < 10; ++i)
                    {
                        var yBase = i < 5 ? YBaseWhite : YBaseBlack;
                        var row = i % 5;
                        var y = yBase + DyHero * row;

                        result[i] = ParseRow(
                            engine,
                            screenshot,
                            XMin, y + DyHeroToMin, width, height,
                            XMin, y + Dy2LineHeroToMin, width, height2Line);

                        Console.WriteLine($"{i}: {result[i]}");
                    }
                }
            }

            return result;
        }

        private static TesseractEngine GetEngine()
        {
            if (_engine != null) return _engine;

            var tessData = Path.Combine(AppContext.BaseDirectory, "source-best");
            if (!Directory.Exists(tessData)) tessData = "source-best";

            var engine = new TesseractEngine(tessData, "eng", EngineMode.LstmOnly);
            engine.SetVariable("tessedit_char_whitelist", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz ");
            engine.SetVariable("load_system_dawg", "0");
            engine.SetVariable("load_freq_dawg", "0");
            engine.SetVariable("user_defined_dpi", "300");

            _engine = engine;
            return engine;
        }

        private static string ParseRow(
            TesseractEngine engine,
            Bitmap screenshot,
            int x1, int y1, int width1, int height1,
            int x2, int y2, int width2, int height2)
        {
            // Hero names that wrap onto two lines are only readable from the taller rect,
            // while the taller rect can include the player's name. Read both and keep
            // whichever text is closest to a known hero name.
            var best = BestOf(
                ReadText(engine, screenshot, x1, y1, width1, height1, PageSegMode.SingleLine, true),
                ReadText(engine, screenshot, x2, y2, width2, height2, PageSegMode.SingleBlock, true));

            // If the preprocessed crops did not give an exact hero-name match, also try
            // the raw crops. Preprocessing helps small/blurry text, but on some rows the
            // original pixels read better.
            if (best.Hero == null || best.Distance > 0)
            {
                best = BestOf(
                    best,
                    ReadText(engine, screenshot, x1, y1, width1, height1, PageSegMode.SingleLine, false),
                    ReadText(engine, screenshot, x2, y2, width2, height2, PageSegMode.SingleBlock, false));
            }

            if (best.Hero == null) return string.Empty;

            var allowedDistance = Math.Max(1, best.Hero.HeroName.FormattedName.Length / 4);
            return best.Distance <= allowedDistance ? best.Text : string.Empty;
        }

        private static Candidate BestOf(params Candidate[] candidates)
        {
            var best = new Candidate();
            foreach (var candidate in candidates)
            {
                if (candidate.Distance < best.Distance
                    || (candidate.Distance == best.Distance && candidate.Confidence > best.Confidence))
                {
                    best = candidate;
                }
            }
            return best;
        }

        private static Candidate ReadText(
            TesseractEngine engine,
            Bitmap screenshot,
            int x, int y, int width, int height,
            PageSegMode pageSegMode,
            bool preprocess)
        {
            if (x < 0 || y < 0 || x + width > screenshot.Width || y + height > screenshot.Height)
            {
                return new Candidate();
            }

            using (var crop = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(crop))
                {
                    g.DrawImage(
                        screenshot,
                        new Rectangle(0, 0, width, height),
                        new Rectangle(x, y, width, height),
                        GraphicsUnit.Pixel);
                }

                Bitmap prepared = null;
                try
                {
                    var image = crop;
                    if (preprocess)
                    {
                        prepared = Prepare(crop);
                        image = prepared;
                    }

                    using (var pix = ToPix(image))
                    using (var page = engine.Process(pix, pageSegMode))
                    {
                        var text = (page.GetText() ?? string.Empty).Trim();
                        var confidence = page.GetMeanConfidence();

                        Console.WriteLine($"{x},{y} {pageSegMode} {(preprocess ? "prep" : "raw")}: '{text.Replace("\n", "\\n")}' conf={confidence:0.00}");

                        var candidate = Evaluate(text);
                        candidate.Confidence = confidence;
                        return candidate;
                    }
                }
                finally
                {
                    prepared?.Dispose();
                }
            }
        }

        private static Candidate Evaluate(string text)
        {
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                return new Candidate();
            }

            var heroName = new HeroName(text);
            HeroSettings bestHero = null;
            var bestDistance = int.MaxValue;

            foreach (var hero in AllHeroSettings.Heroes)
            {
                var distance = hero.HeroName.GetDistanceTo(heroName);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestHero = hero;
                }
            }

            return new Candidate
            {
                Text = text,
                Hero = bestHero,
                Distance = bestDistance,
            };
        }

        private static Bitmap Prepare(Bitmap crop)
        {
            var width = crop.Width;
            var height = crop.Height;
            var gray = new int[width * height];

            for (var y = 0; y < height; ++y)
            {
                for (var x = 0; x < width; ++x)
                {
                    var pixel = crop.GetPixel(x, y);
                    // Hero names are near-white; taking the darkest channel suppresses
                    // the coloured underlines / row highlights around the text.
                    gray[y * width + x] = Math.Min(pixel.R, Math.Min(pixel.G, pixel.B));
                }
            }

            var threshold = OtsuThreshold(gray, width, height);

            var result = new Bitmap(
                width * TextScale + OutputBorder * 2,
                height * TextScale + OutputBorder * 2,
                PixelFormat.Format32bppArgb);

            using (var g = Graphics.FromImage(result))
            {
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var binary = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                {
                    for (var y = 0; y < height; ++y)
                    {
                        for (var x = 0; x < width; ++x)
                        {
                            // Tesseract wants dark text on a light background.
                            var v = gray[y * width + x] >= threshold ? 0 : 255;
                            binary.SetPixel(x, y, Color.FromArgb(v, v, v));
                        }
                    }

                    g.DrawImage(
                        binary,
                        new Rectangle(
                            OutputBorder,
                            OutputBorder,
                            width * TextScale,
                            height * TextScale),
                        0,
                        0,
                        width,
                        height,
                        GraphicsUnit.Pixel);
                }
            }

            return result;
        }

        private static int OtsuThreshold(int[] gray, int width, int height)
        {
            var histogram = new int[256];
            foreach (var value in gray)
            {
                ++histogram[Math.Max(0, Math.Min(255, value))];
            }

            var total = width * height;
            double sumAll = 0;
            for (var i = 0; i < 256; ++i)
            {
                sumAll += i * histogram[i];
            }

            double sumBackground = 0;
            var backgroundWeight = 0;
            var bestThreshold = 128;
            double bestVariance = -1;

            for (var t = 0; t < 256; ++t)
            {
                backgroundWeight += histogram[t];
                if (backgroundWeight == 0) continue;

                var foregroundWeight = total - backgroundWeight;
                if (foregroundWeight == 0) break;

                sumBackground += t * histogram[t];
                var backgroundMean = sumBackground / backgroundWeight;
                var foregroundMean = (sumAll - sumBackground) / foregroundWeight;
                var variance = (double)backgroundWeight * foregroundWeight
                    * (backgroundMean - foregroundMean) * (backgroundMean - foregroundMean);

                if (variance > bestVariance)
                {
                    bestVariance = variance;
                    bestThreshold = t;
                }
            }

            return bestThreshold;
        }

        private static Pix ToPix(Bitmap bitmap)
        {
            using (var ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return Pix.LoadFromMemory(ms.ToArray());
            }
        }

        private sealed class Candidate
        {
            public string Text { get; set; } = string.Empty;
            public float Confidence { get; set; }
            public HeroSettings Hero { get; set; }
            public int Distance { get; set; } = int.MaxValue;
        }
    }
}
