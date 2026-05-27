using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentation.View.Controls
{
    public class LineComboBox : ComboBox
    {
        private Color lineColor = Color.Red;
        private int lineWidth = 2;
        private int linePadding = 2;
        private bool autoSizeWidth = false;

        [Category("Line ComboBox")]
        [DefaultValue(typeof(Color), "Red")]
        public Color LineColor
        {
            get => lineColor;
            set { lineColor = value; Invalidate(); }
        }

        [Category("Line ComboBox")]
        [DefaultValue(2)]
        public int LineWidth
        {
            get => lineWidth;
            set { lineWidth = Math.Max(1, value); Invalidate(); }
        }

        [Category("Line ComboBox")]
        [DefaultValue(2)]
        public int LinePadding
        {
            get => linePadding;
            set { linePadding = Math.Max(0, value); Invalidate(); }
        }

        [Category("Line ComboBox")]
        [DefaultValue(false)]
        public bool AutoSizeWidth
        {
            get => autoSizeWidth;
            set
            {
                autoSizeWidth = value;
                if (autoSizeWidth) AjustarAncho();
            }
        }

        public LineComboBox()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
            this.ItemHeight = 20;

            if (autoSizeWidth) AjustarAncho();
            this.SelectedIndexChanged += (s, e) => { if (autoSizeWidth) AjustarAncho(); };
        }

        private void AjustarAncho()
        {
            if (this.Items.Count == 0 || this.SelectedItem == null) return;
            using (Graphics g = this.CreateGraphics())
            {
                string texto = this.SelectedItem.ToString();
                SizeF size = g.MeasureString(texto, this.Font);
                int ancho = (int)size.Width + 30; // margen para el botón desplegable
                if (ancho > this.MaximumSize.Width && this.MaximumSize.Width > 0)
                    ancho = this.MaximumSize.Width;
                else if (ancho < this.MinimumSize.Width)
                    ancho = this.MinimumSize.Width;

                if (ancho != this.Width)
                    this.Width = ancho;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int y = this.Height - lineWidth - linePadding;
            using (Pen pen = new Pen(lineColor, lineWidth))
            {
                e.Graphics.DrawLine(pen, 0, y, this.Width, y);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}