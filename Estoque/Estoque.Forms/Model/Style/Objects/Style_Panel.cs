using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Estoque.Forms
{
    [ToolboxItem(true)]
    public class StylePanel : Panel
    {
        private int _cornerRadius = 30;
        private int _borderSize = 1;
        private Color _borderColor = Color.DimGray;
        private bool _useGradient = false;
        private Color _gradientStart = Color.White;
        private Color _gradientEnd = Color.White;
        private LinearGradientMode _gradientMode = LinearGradientMode.Vertical;

        public StylePanel()
        {
            // Suavidade e menos flicker
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        #region Propriedades
        [Category("Aparência")]
        [Description("Raio dos cantos arredondados (px).")]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Espessura da borda (0 = sem borda).")]
        public int BorderSize
        {
            get => _borderSize;
            set { _borderSize = Math.Max(0, value); Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Cor da borda.")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Usar gradiente no preenchimento.")]
        public bool UseGradient
        {
            get => _useGradient;
            set { _useGradient = value; Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Cor inicial do gradiente.")]
        public Color GradientStart
        {
            get => _gradientStart;
            set { _gradientStart = value; Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Cor final do gradiente.")]
        public Color GradientEnd
        {
            get => _gradientEnd;
            set { _gradientEnd = value; Invalidate(); }
        }

        [Category("Aparência")]
        [Description("Orientação do gradiente.")]
        public LinearGradientMode GradientMode
        {
            get => _gradientMode;
            set { _gradientMode = value; Invalidate(); }
        }
        #endregion

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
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
            // Pintura custom (+ suave)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            using var path = GetRoundRectangle(rect, CornerRadius);

            if (UseGradient)
            {
                using var lg = new LinearGradientBrush(rect, GradientStart, GradientEnd, GradientMode);
                e.Graphics.FillPath(lg, path);
            }
            else
            {
                using var brush = new SolidBrush(BackColor);
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (BorderSize > 0)
            {
                var rect = ClientRectangle;
                rect.Width -= 1; rect.Height -= 1; // evita cortar a borda
                using var path = GetRoundRectangle(rect, CornerRadius);
                using var pen = new Pen(BorderColor, BorderSize);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static GraphicsPath GetRoundRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds); return path;
            }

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
