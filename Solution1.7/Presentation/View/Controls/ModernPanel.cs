using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Presentation.View.Controls
{
    public class ModernPanel : Panel
    {
        // Campos privados
        private int borderRadius = 20;
        private float gradientAngle = 90F;
        private Color borderColor = Color.White;
        private int borderWidth = 2;
        private double opacity = 1.0;   // <-- Nueva propiedad Opacity

        // Colores originales (sin transparencia)
        private Color originalTop = Color.SteelBlue;
        private Color originalBottom = Color.DarkSlateGray;

        // Colores con transparencia aplicada (según Opacity)
        private Color displayTop;
        private Color displayBottom;

        // Constructor
        public ModernPanel()
        {
            // Soporte para doble búfer y transparencia
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.SupportsTransparentBackColor, true);
            this.UpdateStyles();

            // Aplicar opacidad inicial
            AplicarOpacidad();
        }

        // --- Propiedades públicas visibles en el diseñador ---

        [Category("Modern Panel")]
        [DefaultValue(1.0)]
        [Description("Opacidad del panel (0 = transparente, 1 = opaco)")]
        public double Opacity
        {
            get => opacity;
            set
            {
                if (value < 0) value = 0;
                if (value > 1) value = 1;
                opacity = value;
                AplicarOpacidad();
                this.Invalidate(); // Redibujar
            }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float GradientAngle
        {
            get => gradientAngle;
            set { gradientAngle = value; Invalidate(); }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color GradientTopColor
        {
            get => originalTop;
            set
            {
                originalTop = value;
                AplicarOpacidad();
                Invalidate();
            }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color GradientBottomColor
        {
            get => originalBottom;
            set
            {
                originalBottom = value;
                AplicarOpacidad();
                Invalidate();
            }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Modern Panel")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderWidth
        {
            get => borderWidth;
            set { borderWidth = value; Invalidate(); }
        }

        // Método que aplica la transparencia a los colores según la opacidad
        private void AplicarOpacidad()
        {
            int alpha = (int)(255 * opacity);
            displayTop = Color.FromArgb(alpha, originalTop);
            displayBottom = Color.FromArgb(alpha, originalBottom);
        }

        // --- Dibujo ---
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            using (GraphicsPath path = GetRoundedRectangle(rect, borderRadius))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(rect, displayTop, displayBottom, gradientAngle))
                {
                    g.FillPath(brush, path);
                }

                if (borderWidth > 0)
                {
                    using (Pen pen = new Pen(borderColor, borderWidth))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.Width > 0 && this.Height > 0)
            {
                using (GraphicsPath path = GetRoundedRectangle(new Rectangle(0, 0, this.Width, this.Height), borderRadius))
                {
                    this.Region = new Region(path);
                }
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arcRect = new Rectangle(rect.X, rect.Y, diameter, diameter);

            path.AddArc(arcRect, 180, 90);
            arcRect.X = rect.Right - diameter;
            path.AddArc(arcRect, 270, 90);
            arcRect.Y = rect.Bottom - diameter;
            path.AddArc(arcRect, 0, 90);
            arcRect.X = rect.Left;
            path.AddArc(arcRect, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}