using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tarea3._3_Login_OADG.formularios
{
    public class RoundedTextBox : UserControl
    {
        private TextBox textBox = new TextBox();
        private Color borderColor = Color.MediumSlateBlue;
        private int borderRadius = 15;
        private int borderSize = 2;
        private bool autoWidth = false;
        private bool autoHeight = false;

        private string placeholderText = " ";
        private bool isPlaceholderActive = false;

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        [Category("Appearance")]
        public int BorderSize
        {
            get => borderSize;
            set { borderSize = value; Invalidate(); }
        }

        [Category("Behavior")]
        public bool AutoWidth
        {
            get => autoWidth;
            set => autoWidth = value;
        }

        [Category("Behavior")]
        public bool AutoHeight
        {
            get => autoHeight;
            set => autoHeight = value;
        }

        [Category("Appearance")]
        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                textBox.BackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public override Color ForeColor
        {
            get => textBox.ForeColor;
            set => textBox.ForeColor = value;
        }

        [Category("Appearance")]
        public override Font Font
        {
            get => textBox.Font;
            set { textBox.Font = value; }
        }

        [Category("Appearance")]
        public string Texts
        {
            get => isPlaceholderActive ? string.Empty : textBox.Text;
            set
            {
                textBox.Text = value;
                RemovePlaceholder();
                AdjustSize();
            }
        }

        [Category("Behavior")]
        public char PasswordChar
        {
            get => textBox.PasswordChar;
            set => textBox.PasswordChar = value;
        }
        
        [Category("Appearance")]
        public string PlaceholderText
        {
            get => placeholderText;
            set
            {
                placeholderText = value;
                SetPlaceholder();
            }
        }

        public RoundedTextBox()
        {
            textBox.BorderStyle = BorderStyle.None;
            textBox.Multiline = false;
            textBox.Dock = DockStyle.Fill;

            this.Padding = new Padding(borderRadius / 2);
            this.Controls.Add(textBox);

            textBox.TextChanged += (s, e) => AdjustSize();
            textBox.GotFocus += RemovePlaceholder;
            textBox.LostFocus += SetPlaceholder;

            // Colores por defecto
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;

            PasswordChar = '*';

            // Inicializa placeholder
            SetPlaceholder();
        }

        private void AdjustSize()
        {
            Size textSize = TextRenderer.MeasureText(
                textBox.Text.Length > 0 ? textBox.Text : "Text",
                textBox.Font);

            if (autoWidth)
                this.Width = textSize.Width + Padding.Left + Padding.Right + 20;

            if (autoHeight)
                this.Height = textSize.Height + Padding.Top + Padding.Bottom + 10;
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectSurface = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            using (GraphicsPath pathSurface = GetFigurePath(rectSurface, borderRadius))
            using (Pen penBorder = new Pen(borderColor, borderSize))
            using (SolidBrush brushSurface = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillPath(brushSurface, pathSurface);
                this.Region = new Region(pathSurface);
                e.Graphics.DrawPath(penBorder, pathSurface);
            }
        }

        private void SetPlaceholder(object sender, EventArgs e) => SetPlaceholder();

        private void SetPlaceholder()
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                isPlaceholderActive = true;
                textBox.ForeColor = Color.Gray;
                textBox.Text = placeholderText;
                if (textBox.PasswordChar != '\0')
                    textBox.PasswordChar = '\0'; // mostrar el placeholder sin ocultarlo
            }
        }

        private void RemovePlaceholder(object sender, EventArgs e) => RemovePlaceholder();

        private void RemovePlaceholder()
        {
            if (isPlaceholderActive)
            {
                isPlaceholderActive = false;
                textBox.Text = "";
                textBox.ForeColor = this.ForeColor;
            }
        }
    }
}