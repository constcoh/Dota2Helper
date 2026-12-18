using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Dota2Helper.Core;

namespace Dota2Helper.WinFormApp.InputControllers
{
    public class HeroIconRecognizer
    {
        // Reference hero-icon layout (1440x900 game capture). The search below
        // tolerates the small layout differences caused by other resolutions.
        private const int IconX = 75;
        private const int WhiteRowTop = 80;
        private const int BlackRowTop = 399;
        private const int RowHeight = 59;

        private const int IconWidth = 72;
        private const int IconHeight = 44;

        private const int SearchRadius = 16;
        private const int SearchStep = 4;

        private const int DescriptorWidth = 32;
        private const int DescriptorHeight = 18;

        private const float MinimumScore = 0.60f;
        private const float MinimumMargin = 0.10f;

        private static readonly object TemplatesLock = new object();
        private static List<HeroTemplate> _templates;

        public string[] GetGame(byte[] memory)
        {
            var result = new string[10];
            var templates = GetTemplates();
            if (templates.Count == 0) return result;

            using (var stream = new MemoryStream(memory))
            using (var screenshot = new Bitmap(stream))
            {
                for (var i = 0; i < result.Length; ++i)
                {
                    var top = (i < 5 ? WhiteRowTop : BlackRowTop) + RowHeight * (i % 5);
                    result[i] = Recognize(screenshot, IconX, top, templates);
                }
            }

            return result;
        }

        private static string Recognize(Bitmap screenshot, int expectedX, int expectedY, List<HeroTemplate> templates)
        {
            var bestByTemplate = new float[templates.Count];
            for (var i = 0; i < bestByTemplate.Length; ++i)
            {
                bestByTemplate[i] = -2f;
            }

            for (var dx = -SearchRadius; dx <= SearchRadius; dx += SearchStep)
            {
                for (var dy = -SearchRadius; dy <= SearchRadius; dy += SearchStep)
                {
                    var candidate = CreateDescriptor(screenshot, expectedX + dx, expectedY + dy, IconWidth, IconHeight);
                    if (candidate == null) continue;

                    for (var t = 0; t < templates.Count; ++t)
                    {
                        var template = templates[t].Vector;
                        float score = 0f;
                        for (var k = 0; k < candidate.Length; ++k)
                        {
                            score += candidate[k] * template[k];
                        }

                        if (score > bestByTemplate[t]) bestByTemplate[t] = score;
                    }
                }
            }

            var best = -2f;
            var second = -2f;
            var bestIndex = -1;

            for (var i = 0; i < bestByTemplate.Length; ++i)
            {
                var score = bestByTemplate[i];
                if (score > best)
                {
                    second = best;
                    best = score;
                    bestIndex = i;
                }
                else if (score > second)
                {
                    second = score;
                }
            }

            if (bestIndex < 0 || best < MinimumScore || best - second < MinimumMargin)
            {
                return string.Empty;
            }

            return templates[bestIndex].HeroName;
        }

        private static List<HeroTemplate> GetTemplates()
        {
            if (_templates != null) return _templates;

            lock (TemplatesLock)
            {
                if (_templates != null) return _templates;

                var templates = new List<HeroTemplate>();
                var iconsDirectory = Path.Combine(AppContext.BaseDirectory, "hero-icons");
                if (!Directory.Exists(iconsDirectory))
                {
                    iconsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "hero-icons");
                }

                if (Directory.Exists(iconsDirectory))
                {
                    foreach (var hero in AllHeroSettings.Heroes)
                    {
                        if (string.IsNullOrEmpty(hero.Key)) continue;

                        var iconPath = Path.Combine(iconsDirectory, hero.Key + ".png");
                        if (!File.Exists(iconPath)) continue;

                        try
                        {
                            using (var icon = new Bitmap(iconPath))
                            {
                                var vector = CreateDescriptor(icon, 0, 0, icon.Width, icon.Height);
                                if (vector != null)
                                {
                                    templates.Add(new HeroTemplate
                                    {
                                        HeroName = hero.Name,
                                        Vector = vector,
                                    });
                                }
                            }
                        }
                        catch
                        {
                            // Ignore unreadable icon files so one bad file doesn't
                            // disable the whole recognizer.
                        }
                    }
                }

                _templates = templates;
                return templates;
            }
        }

        private static float[] CreateDescriptor(Bitmap source, int x, int y, int width, int height)
        {
            if (x < 0 || y < 0 || x + width > source.Width || y + height > source.Height) return null;

            using (var resized = new Bitmap(DescriptorWidth, DescriptorHeight, PixelFormat.Format32bppArgb))
            {
                using (var graphics = Graphics.FromImage(resized))
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.DrawImage(
                        source,
                        new Rectangle(0, 0, DescriptorWidth, DescriptorHeight),
                        new Rectangle(x, y, width, height),
                        GraphicsUnit.Pixel);
                }

                return NormalizeDescriptor(resized);
            }
        }

        private static float[] NormalizeDescriptor(Bitmap resized)
        {
            var rectangle = new Rectangle(0, 0, DescriptorWidth, DescriptorHeight);
            var data = resized.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var values = new float[DescriptorWidth * DescriptorHeight];

            try
            {
                var buffer = new byte[data.Stride * DescriptorHeight];
                Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                var index = 0;
                for (var y = 0; y < DescriptorHeight; ++y)
                {
                    var row = y * data.Stride;
                    for (var x = 0; x < DescriptorWidth; ++x)
                    {
                        var offset = row + x * 4;
                        var blue = buffer[offset];
                        var green = buffer[offset + 1];
                        var red = buffer[offset + 2];
                        values[index++] = (red + green + blue) / 3f;
                    }
                }
            }
            finally
            {
                resized.UnlockBits(data);
            }

            return Normalize(values);
        }

        private static float[] Normalize(float[] values)
        {
            double sum = 0;
            for (var i = 0; i < values.Length; ++i)
            {
                sum += values[i];
            }

            var mean = (float)(sum / values.Length);
            double sumSquares = 0;
            for (var i = 0; i < values.Length; ++i)
            {
                var value = values[i] - mean;
                values[i] = value;
                sumSquares += value * value;
            }

            var norm = Math.Sqrt(sumSquares);
            if (norm < 1e-6) return null;

            var factor = (float)(1.0 / norm);
            for (var i = 0; i < values.Length; ++i)
            {
                values[i] *= factor;
            }

            return values;
        }

        private sealed class HeroTemplate
        {
            public string HeroName { get; set; }
            public float[] Vector { get; set; }
        }
    }
}
