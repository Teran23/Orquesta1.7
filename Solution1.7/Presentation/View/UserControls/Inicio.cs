using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Presentation.View.UserControls
{
    public partial class Inicio : UserControl
    {
        private readonly System.Windows.Forms.Timer? timer;
        public Inicio()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 segundo
            timer.Tick += (_,_) => ActualizarRelon();

            ActualizarRelon(); // Actualizar inmediatamente al cargar
            timer.Start(); // Iniciar el timer para actualizar cada segundo
            EnabledDoubleBuffered(picLogo);
            EnabledDoubleBuffered(tlpReloj);
            
            this.DoubleBuffered = true;
            if (pnlSuperior != null)
            {
                pnlSuperior.Paint += PnlSuperior_Paint;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g  = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Layer 1: Base dark gradient petrol-blue → dark slate
            using (var bg = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(255, 8, 16, 28),   // very deep petrol navy
                Color.FromArgb(255, 26, 32, 42),  // dark blue-gray
                System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

            // Layer 2: Warm orange-amber glow, bottom-right
            int glowW = (int)(Width * 0.65f);
            int glowH = (int)(Height * 0.70f);
            var glowRect = new Rectangle(Width - glowW + glowW / 4, Height / 2, glowW, glowH);
            using (var glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(glowRect);
                using (var pgb = new PathGradientBrush(glowPath))
                {
                    pgb.CenterPoint    = new PointF(glowRect.X + glowRect.Width * 0.42f,
                                                    glowRect.Y + glowRect.Height * 0.35f);
                    pgb.CenterColor    = Color.FromArgb(90, 195, 95, 18);   // warm amber
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, glowPath);
                }
            }

            // Layer 3: Cool teal highlight, upper-left
            int coolW = (int)(Width * 0.55f);
            int coolH = (int)(Height * 0.50f);
            var coolRect = new Rectangle(-coolW / 5, -coolH / 6, coolW, coolH);
            using (var coolPath = new GraphicsPath())
            {
                coolPath.AddEllipse(coolRect);
                using (var pgb = new PathGradientBrush(coolPath))
                {
                    pgb.CenterPoint    = new PointF(coolRect.X + coolRect.Width * 0.40f,
                                                    coolRect.Y + coolRect.Height * 0.40f);
                    pgb.CenterColor    = Color.FromArgb(50, 30, 90, 130);   // cool petrol
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, coolPath);
                }
            }
        }

        private void PnlSuperior_Paint(object sender, PaintEventArgs e)
        {
            var g  = e.Graphics;
            var rc = pnlSuperior.ClientRectangle;

            // Semi-transparent dark frosted fill
            using (var fill = new SolidBrush(Color.FromArgb(150, 12, 20, 32)))
                g.FillRectangle(fill, rc);

            // Top highlight shimmer
            using (var shimmer = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
                g.FillRectangle(shimmer, new Rectangle(0, 0, rc.Width, 1));

            // Bottom orange accent line
            using (var accent = new SolidBrush(Color.FromArgb(180, 255, 85, 0)))
                g.FillRectangle(accent, new Rectangle(0, rc.Height - 2, rc.Width, 2));
        }

        private void EnabledDoubleBuffered(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
        ?.SetValue(control, true);
        }
        private void ActualizarRelon()
        {
           lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
           lblFecha.Text = $"{DateTime.Now:dddd, d} de {DateTime.Now:MMMM} del {DateTime.Now:yyyy}";
        }
    }
}
