using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Estoque.Forms
{
    [ToolboxItem(true)]
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 24;
        private int _borderSize = 1;
        private Color _borderColor = Color.DimGray;

        // Sombra
        private bool _drawShadow = true;
        private int _shadowSize = 6;
        private int _shadowBlur = 12; // “maciez” da sombra
        private Color _shadowColor = Color.FromArgb(60, Color.Black);

        // Gradiente
        private bool _useGradient = false;
        private Color _gradientStart = Color.White;
        private Color _gradientEnd = Color.White;
        private LinearGradientMode _gradientMode = LinearGradientMode.Vertical;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            BackColor = Color.White;
            Padding = new Padding(8); // dá “respiro” ao conteúdo nos cantos
        }

        #region Propriedades (aparecem no Designer)
        [Category("Aparência")] public int CornerRadius { get => _cornerRadius; set { _cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); } }
        [Category("Aparência")] public int BorderSize { get => _borderSize; set { _borderSize = Math.Max(0, value); Invalidate(); } }
        [Category("Aparência")] public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        [Category("Sombra")] public bool DrawShadow { get => _drawShadow; set { _drawShadow = value; Invalidate(); } }
        [Category("Sombra")] public int ShadowSize { get => _shadowSize; set { _shadowSize = Math.Max(0, value); Invalidate(); } }
        [Category("Sombra")] public int ShadowBlur { get => _shadowBlur; set { _shadowBlur = Math.Max(0, value); Invalidate(); } }
        [Category("Sombra")] public Color ShadowColor { get => _shadowColor; set { _shadowColor = value; Invalidate(); } }

        [Category("Gradiente")] public bool UseGradient { get => _useGradient; set { _useGradient = value; Invalidate(); } }
        [Category("Gradiente")] public Color GradientStart { get => _gradientStart; set { _gradientStart = value; Invalidate(); } }
        [Category("Gradiente")] public Color GradientEnd { get => _gradientEnd; set { _gradientEnd = value; Invalidate(); } }
        [Category("Gradiente")] public LinearGradientMode GradientMode { get => _gradientMode; set { _gradientMode = value; Invalidate(); } }
        #endregion

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            using var path = GetRoundRectangle(ClientRectangle, CornerRadius);
            Region?.Dispose();
            Region = new Region(path);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // custom background (sem flicker)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            // sombra (desenhada “fora” do retângulo principal)
            if (DrawShadow && ShadowSize > 0)
                DrawDropShadow(e.Graphics);

            using var path = GetRoundRectangle(rect, CornerRadius);

            if (UseGradient)
            {
                using var lg = new LinearGradientBrush(rect, GradientStart, GradientEnd, GradientMode);
                e.Graphics.FillPath(lg, path);
            }
            else
            {
                using var br = new SolidBrush(BackColor);
                e.Graphics.FillPath(br, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (BorderSize > 0)
            {
                var rect = ClientRectangle; rect.Width -= 1; rect.Height -= 1;
                using var path = GetRoundRectangle(rect, CornerRadius);
                using var pen = new Pen(BorderColor, BorderSize);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void DrawDropShadow(Graphics g)
        {
            // cria um retângulo expandido para a sombra (direita/baixo)
            var rect = new Rectangle(
                ShadowSize / 2,
                ShadowSize / 2,
                Width - 1 + ShadowSize,
                Height - 1 + ShadowSize);

            using var gp = GetRoundRectangle(rect, CornerRadius + ShadowSize / 2);
            using var path = new GraphicsPath();
            path.AddRectangle(new Rectangle(-ShadowBlur, -ShadowBlur, Width + ShadowSize + ShadowBlur * 2, Height + ShadowSize + ShadowBlur * 2));
            path.AddPath(gp, false);
            using var pgb = new PathGradientBrush(path)
            {
                CenterColor = Color.FromArgb(0, ShadowColor),
                SurroundColors = new[] { ShadowColor },
                FocusScales = new PointF(
                    (float)(Width) / (Width + ShadowSize + ShadowBlur * 2),
                    (float)(Height) / (Height + ShadowSize + ShadowBlur * 2))
            };
            g.FillPath(pgb, path);
        }

        private static GraphicsPath GetRoundRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0) { path.AddRectangle(bounds); return path; }

            int d = Math.Min(Math.Min(bounds.Width, bounds.Height), Math.Max(0, radius) * 2);
            if (d <= 0) { path.AddRectangle(bounds); return path; }

            var tl = new Rectangle(bounds.X, bounds.Y, d, d);
            var tr = new Rectangle(bounds.Right - d, bounds.Y, d, d);
            var br = new Rectangle(bounds.Right - d, bounds.Bottom - d, d, d);
            var bl = new Rectangle(bounds.X, bounds.Bottom - d, d, d);

            path.AddArc(tl, 180, 90);
            path.AddArc(tr, 270, 90);
            path.AddArc(br, 0, 90);
            path.AddArc(bl, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
