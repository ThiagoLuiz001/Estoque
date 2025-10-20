using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Estoque.Forms
{
    [ToolboxItem(true)]
    public class StyleButton : Button
    {
        private int _cornerRadius = 20;

        [Category("Aparência")]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value < 0 ? 0 : value; UpdateRegion(); }
        }

        public StyleButton()
        {
            // sem UserPaint: deixa o Button desenhar (para FlatAppearance funcionar)
            FlatStyle = FlatStyle.Flat;           // habilita FlatAppearance
            // NÃO force BorderSize aqui; o usuário decide no Designer
        }

        protected override void OnResize(System.EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            using var path = GetRoundRectangle(ClientRectangle, _cornerRadius);
            Region?.Dispose();
            Region = new Region(path);
        }

        private static GraphicsPath GetRoundRectangle(Rectangle bounds, int radius)
        {
            var gp = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0 || radius <= 0) { gp.AddRectangle(bounds); return gp; }

            int d = System.Math.Min(System.Math.Min(bounds.Width, bounds.Height), radius * 2);
            var tl = new Rectangle(bounds.X, bounds.Y, d, d);
            var tr = new Rectangle(bounds.Right - d, bounds.Y, d, d);
            var br = new Rectangle(bounds.Right - d, bounds.Bottom - d, d, d);
            var bl = new Rectangle(bounds.X, bounds.Bottom - d, d, d);

            gp.AddArc(tl, 180, 90);
            gp.AddArc(tr, 270, 90);
            gp.AddArc(br, 0, 90);
            gp.AddArc(bl, 90, 90);
            gp.CloseFigure();
            return gp;
        }
    }
}
