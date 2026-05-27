namespace Presentation.View.UserControls
{
    partial class Inicio
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            pnlSeparacion = new Panel();
            tlpLogo = new TableLayoutPanel();
            picLogo = new PictureBox();
            tlpReloj = new TableLayoutPanel();
            lblFecha = new Label();
            lblHora = new Label();
            pnlSuperior.SuspendLayout();
            tlpLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tlpReloj.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(0, 20, 28, 38);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(4, 4);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1464, 44);
            pnlSuperior.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Left;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(123, 28);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "EL SISTEMA";
            // 
            // pnlSeparacion
            // 
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(4, 44);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(1464, 30);
            pnlSeparacion.TabIndex = 1;
            // 
            // tlpLogo
            // 
            tlpLogo.BackColor = Color.Transparent;
            tlpLogo.ColumnCount = 1;
            tlpLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLogo.Controls.Add(picLogo, 0, 0);
            tlpLogo.Dock = DockStyle.Top;
            tlpLogo.Location = new Point(4, 74);
            tlpLogo.Name = "tlpLogo";
            tlpLogo.RowCount = 1;
            tlpLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpLogo.Size = new Size(1464, 613);
            tlpLogo.TabIndex = 2;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.BackgroundImageLayout = ImageLayout.Stretch;
            picLogo.Dock = DockStyle.Fill;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(3, 3);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(1458, 607);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // tlpReloj
            // 
            tlpReloj.AutoSize = true;
            tlpReloj.ColumnCount = 3;
            tlpReloj.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpReloj.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReloj.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tlpReloj.Controls.Add(lblFecha, 1, 1);
            tlpReloj.Controls.Add(lblHora, 1, 0);
            tlpReloj.Dock = DockStyle.Top;
            tlpReloj.Location = new Point(4, 687);
            tlpReloj.Name = "tlpReloj";
            tlpReloj.RowCount = 2;
            tlpReloj.RowStyles.Add(new RowStyle());
            tlpReloj.RowStyles.Add(new RowStyle());
            tlpReloj.Size = new Size(1464, 74);
            tlpReloj.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.Transparent;
            lblFecha.Dock = DockStyle.Fill;
            lblFecha.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFecha.ForeColor = Color.FromArgb(200, 200, 210);
            lblFecha.Location = new Point(43, 46);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(1378, 28);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "label1";
            lblFecha.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.BackColor = Color.Transparent;
            lblHora.Dock = DockStyle.Fill;
            lblHora.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHora.ForeColor = Color.White;
            lblHora.Location = new Point(43, 0);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(1378, 46);
            lblHora.TabIndex = 0;
            lblHora.Text = "label1";
            lblHora.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(18, 24, 32);
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(tlpReloj);
            Controls.Add(tlpLogo);
            Controls.Add(pnlSeparacion);
            Controls.Add(pnlSuperior);
            Name = "Inicio";
            Padding = new Padding(4);
            Size = new Size(1472, 779);
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            tlpLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tlpReloj.ResumeLayout(false);
            tlpReloj.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSuperior;
        private Label lblTitulo;
        private Panel panel1;
        private TableLayoutPanel tlpLogo;
        private PictureBox picLogo;
        private Panel pnlSeparacion;
        private TableLayoutPanel tlpReloj;
        private Label lblHora;
        private Label lblFecha;
    }
}
