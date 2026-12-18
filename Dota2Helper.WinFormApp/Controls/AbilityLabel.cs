using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Dota2Helper.WinFormApp.Controls
{
    public sealed class AbilityTextRun
    {
        public AbilityTextRun(string text, Color color)
        {
            Text = text ?? string.Empty;
            Color = color;
        }

        public string Text { get; }
        public Color Color { get; }
    }

    public class AbilityLabel : Label
    {
        // Label's GDI text renderer starts the first glyph at x = 3 and y = 4
        // inside the client area and advances by the font's measured line height.
        private const int GlyphLeftPadding = 3;

        private List<AbilityTextRun> _runs;
        private bool _settingTextFromRuns;

        public AbilityLabel()
        {
            UseCompatibleTextRendering = false;
        }

        public void SetRuns(IEnumerable<AbilityTextRun> runs)
        {
            var next = runs?.Where(run => run != null).ToList() ?? new List<AbilityTextRun>();
            if (SameRuns(_runs, next)) return;

            _runs = next;
            var text = string.Concat(next.Select(run => run.Text));

            _settingTextFromRuns = true;
            try
            {
                base.Text = text;
            }
            finally
            {
                _settingTextFromRuns = false;
            }

            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (!_settingTextFromRuns)
            {
                // Someone set .Text directly; draw it as plain text.
                _runs = null;
            }

            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var runs = _runs;
            if (runs == null)
            {
                if (string.IsNullOrEmpty(Text)) return;
                runs = new List<AbilityTextRun> { new AbilityTextRun(Text, Color.Empty) };
            }

            if (runs.Count == 0) return;

            var lines = SplitLines(runs);
            if (lines.Count == 0) return;

            var measureFlags = TextFormatFlags.Left
                | TextFormatFlags.Top
                | TextFormatFlags.NoPadding
                | TextFormatFlags.NoPrefix
                | TextFormatFlags.SingleLine;

            var lineHeight = TextRenderer.MeasureText(
                e.Graphics,
                "Ag",
                Font,
                new Size(int.MaxValue, int.MaxValue),
                measureFlags).Height;
            if (lineHeight <= 0) lineHeight = Font.Height;

            var face = new Rectangle(
                Padding.Left,
                Padding.Top,
                Math.Max(0, ClientSize.Width - Padding.Horizontal),
                Math.Max(0, ClientSize.Height - Padding.Vertical));

            var totalHeight = lineHeight * lines.Count;

            int top;
            switch (TextAlign)
            {
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.MiddleRight:
                    top = face.Top + (face.Height - totalHeight) / 2;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    top = face.Bottom - totalHeight;
                    break;
                default:
                    top = face.Top;
                    break;
            }

            var widths = new int[lines.Count];
            for (var i = 0; i < lines.Count; ++i)
            {
                var width = 0;
                foreach (var run in lines[i])
                {
                    if (run.Text.Length == 0) continue;
                    width += MeasureRun(e.Graphics, run.Text, measureFlags);
                }

                widths[i] = width;
            }

            for (var i = 0; i < lines.Count; ++i)
            {
                int x;
                switch (TextAlign)
                {
                    case ContentAlignment.TopCenter:
                    case ContentAlignment.MiddleCenter:
                    case ContentAlignment.BottomCenter:
                        x = face.Left + (face.Width - widths[i]) / 2;
                        break;
                    case ContentAlignment.TopRight:
                    case ContentAlignment.MiddleRight:
                    case ContentAlignment.BottomRight:
                        x = face.Right - GlyphLeftPadding - widths[i];
                        break;
                    default:
                        x = face.Left + GlyphLeftPadding;
                        break;
                }

                var y = top + lineHeight * i;

                foreach (var run in lines[i])
                {
                    if (run.Text.Length == 0) continue;

                    var color = run.Color.IsEmpty ? ForeColor : run.Color;
                    TextRenderer.DrawText(e.Graphics, run.Text, Font, new Point(x, y), color, measureFlags);
                    x += MeasureRun(e.Graphics, run.Text, measureFlags);
                }
            }
        }

        private int MeasureRun(Graphics graphics, string text, TextFormatFlags flags)
        {
            return TextRenderer.MeasureText(
                graphics,
                text,
                Font,
                new Size(int.MaxValue, int.MaxValue),
                flags).Width;
        }

        private static List<List<AbilityTextRun>> SplitLines(List<AbilityTextRun> runs)
        {
            var lines = new List<List<AbilityTextRun>> { new List<AbilityTextRun>() };

            foreach (var run in runs)
            {
                var parts = run.Text.Split('\n');
                for (var i = 0; i < parts.Length; ++i)
                {
                    if (i > 0) lines.Add(new List<AbilityTextRun>());
                    if (parts[i].Length > 0)
                    {
                        lines[lines.Count - 1].Add(new AbilityTextRun(parts[i], run.Color));
                    }
                }
            }

            return lines;
        }

        private static bool SameRuns(List<AbilityTextRun> current, List<AbilityTextRun> next)
        {
            if (ReferenceEquals(current, next)) return true;
            if (current == null || next == null || current.Count != next.Count) return false;

            for (var i = 0; i < current.Count; ++i)
            {
                if (current[i].Text != next[i].Text || current[i].Color != next[i].Color)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
