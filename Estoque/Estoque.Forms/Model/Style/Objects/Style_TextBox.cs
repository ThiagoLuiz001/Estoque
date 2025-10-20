using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Estoque.Forms
{
    [DefaultEvent(nameof(TextChanged))]
    [ToolboxItem(true)]
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox _tb = new TextBox();

        private int _cornerRadius = 14;
        private int _borderSize = 1;
        private Color _borderColor = Color.Silver;
        private Color _borderFocusColor = Color.RoyalBlue;
        private Color _placeholderColor = Color.DarkGray;
        private string _placeholderText = string.Empty;
        private bool _isFocused;
        private bool _underlinedStyle = false;

        public RoundedTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            // TextBox interno
            _tb.BorderStyle = BorderStyle.None;
            _tb.Location = new Point(8, 6); // padding inicial; ajustado no OnResize
            _tb.Width = Width - 16;
            _tb.BackColor = BackColor;
            _tb.TextChanged += (s, e) => OnTextChanged(e);
            _tb.Enter += (s, e) => { _isFocused = true; Invalidate(); RemovePlaceholder(); };
            _tb.Leave += (s, e) => { _isFocused = false; Invalidate(); SetPlaceholder(); };
            Controls.Add(_tb);

            MinimumSize = new Size(40, 28);
            Size = new Size(160, 32);
            ForeColor = Color.Black;
            BackColor = Color.White;
        }

        #region Propriedades públicas (aparecem no Designer)
        [Category("Aparência")]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Aparência")]
        public int BorderSize
        {
            get => _borderSize;
            set { _borderSize = Math.Max(0, value); Invalidate(); }
        }

        [Category("Aparência")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Aparência")]
        public Color BorderFocusColor
        {
            get => _borderFocusColor;
            set { _borderFocusColor = value; Invalidate(); }
        }

        [Category("Aparência")]
        public bool UnderlinedStyle
        {
            get => _underlinedStyle;
            set { _underlinedStyle = value; Invalidate(); }
        }

        [Category("Texto")]
        public override string Text
        {
            get => _tb.Text == _placeholderText ? string.Empty : _tb.Text;
            set { _tb.Text = value; SetPlaceholder(); Invalidate(); }
        }

        [Category("Texto")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set { _placeholderText = value ?? string.Empty; SetPlaceholder(); Invalidate(); }
        }

        [Category("Texto")]
        public Color PlaceholderColor
        {
            get => _placeholderColor;
            set { _placeholderColor = value; if (IsPlaceholderActive) _tb.ForeColor = value; Invalidate(); }
        }

        [Category("Comportamento")]
        public bool Multiline
        {
            get => _tb.Multiline;
            set { _tb.Multiline = value; UpdateInnerLayout(); }
        }

        [Category("Comportamento")]
        public bool PasswordChar
        {
            get => _tb.UseSystemPasswordChar;
            set { _tb.UseSystemPasswordChar = value; SetPlaceholder(); }
        }

        [Category("Comportamento")]
        public bool ReadOnly
        {
            get => _tb.ReadOnly;
            set { _tb.ReadOnly = value; }
        }

        [Category("Aparência")]
        public override Font Font
        {
            get => base.Font;
            set { base.Font = value; _tb.Font = value; UpdateInnerLayout(); }
        }

        [Category("Aparência")]
        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; _tb.BackColor = value; Invalidate(); }
        }

        [Category("Aparência")]
        public override Color ForeColor
        {
            get => base.ForeColor;
            set { base.ForeColor = value; if (!IsPlaceholderActive) _tb.ForeColor = value; Invalidate(); }
        }

        [Category("Texto")]
        public HorizontalAlignment TextAlign
        {
            get => _tb.TextAlign;
            set { _tb.TextAlign = value; }
        }
        #endregion

        private bool IsPlaceholderActive => !string.IsNullOrEmpty(_placeholderText) && _tb.Text == _placeholderText && _tb.ForeColor == _placeholderColor;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateInnerLayout();
        }

        private void UpdateInnerLayout()
        {
            var pad = Math.Max(6, BorderSize + 6);
            if (_tb.Multiline)
            {
                _tb.Location = new Point(pad, pad);
                _tb.Size = new Size(Width - pad * 2, Height - pad * 2);
            }
            else
            {
                var th = TextRenderer.MeasureText("A", _tb.Font).Height + 2;
                _tb.Location = new Point(pad, (Height - th) / 2);
                _tb.Size = new Size(Width - pad * 2, th);
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            rect.Width -= 1; rect.Height -= 1;

            using var path = GetRoundRectangle(rect, CornerRadius);
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);

            // borda
            if (BorderSize > 0)
            {
                using var pen = new Pen(_isFocused ? BorderFocusColor : BorderColor, BorderSize);
                if (UnderlinedStyle)
                {
                    // sublinha apenas a parte de baixo
                    e.Graphics.DrawLine(pen, rect.X + CornerRadius, rect.Bottom, rect.Right - CornerRadius, rect.Bottom);
                }
                else
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private static GraphicsPath GetRoundRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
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

        #region Placeholder helpers
        private void SetPlaceholder()
        {
            if (!Focused && string.IsNullOrEmpty(_tb.Text) && !string.IsNullOrEmpty(_placeholderText) && !_tb.UseSystemPasswordChar)
            {
                _tb.ForeColor = _placeholderColor;
                _tb.Text = _placeholderText;
            }
        }

        private void RemovePlaceholder()
        {
            if (IsPlaceholderActive)
            {
                _tb.Text = string.Empty;
                _tb.ForeColor = ForeColor;
            }
        }
        #endregion

        // repassa eventos mais comuns
        public new event EventHandler TextChanged { add { _tb.TextChanged += value; } remove { _tb.TextChanged -= value; } }
        public new event KeyEventHandler KeyDown { add { _tb.KeyDown += value; } remove { _tb.KeyDown -= value; } }
        public new event KeyPressEventHandler KeyPress { add { _tb.KeyPress += value; } remove { _tb.KeyPress -= value; } }
        public new event KeyEventHandler KeyUp { add { _tb.KeyUp += value; } remove { _tb.KeyUp -= value; } }
    }
}
