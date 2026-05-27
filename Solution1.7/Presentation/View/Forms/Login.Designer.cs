namespace Presentation.View.Forms
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            picLogo = new PictureBox();
            btnCerrar = new Button();
            pnlUsuario = new Panel();
            txtUsuario = new TextBox();
            picUsuario = new PictureBox();
            pnlContraseña = new Panel();
            txtContraseña = new TextBox();
            picContraseña = new PictureBox();
            lblRecuperarContraseña = new Label();
            btnEntrar = new Krypton.Toolkit.KryptonButton();
            chkContraseña = new CheckBox();
            lblEstado = new Label();
            pnlSuperior = new Panel();
            lblLogin = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUsuario).BeginInit();
            pnlContraseña.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picContraseña).BeginInit();
            pnlSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = Properties.Resources.WhatsApp_Image_2026_04_12_at_3_33_47_PM_Photoroom;
            picLogo.Location = new Point(0, 0);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(542, 290);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(34, 34, 34);
            btnCerrar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 50);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.ImageAlign = ContentAlignment.MiddleRight;
            btnCerrar.Location = new Point(496, 12);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(34, 27);
            btnCerrar.TabIndex = 5;
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // pnlUsuario
            // 
            pnlUsuario.BackColor = Color.FromArgb(245, 245, 248);
            pnlUsuario.BorderStyle = BorderStyle.FixedSingle;
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Controls.Add(picUsuario);
            pnlUsuario.Location = new Point(21, 85);
            pnlUsuario.Margin = new Padding(3, 4, 3, 4);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Size = new Size(381, 46);
            pnlUsuario.TabIndex = 0;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(245, 245, 248);
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.FromArgb(60, 60, 60);
            txtUsuario.Location = new Point(46, 9);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "USUARIO";
            txtUsuario.Size = new Size(322, 20);
            txtUsuario.TabIndex = 0;
            // 
            // picUsuario
            // 
            picUsuario.Image = Properties.Resources.descargar__15__Photoroom;
            picUsuario.Location = new Point(2, 4);
            picUsuario.Margin = new Padding(3, 4, 3, 4);
            picUsuario.Name = "picUsuario";
            picUsuario.Size = new Size(35, 42);
            picUsuario.SizeMode = PictureBoxSizeMode.Zoom;
            picUsuario.TabIndex = 0;
            picUsuario.TabStop = false;
            // 
            // pnlContraseña
            // 
            pnlContraseña.BackColor = Color.FromArgb(245, 245, 248);
            pnlContraseña.BorderStyle = BorderStyle.FixedSingle;
            pnlContraseña.Controls.Add(txtContraseña);
            pnlContraseña.Controls.Add(picContraseña);
            pnlContraseña.Location = new Point(21, 159);
            pnlContraseña.Margin = new Padding(3, 4, 3, 4);
            pnlContraseña.Name = "pnlContraseña";
            pnlContraseña.Size = new Size(381, 48);
            pnlContraseña.TabIndex = 1;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.FromArgb(245, 245, 248);
            txtContraseña.BorderStyle = BorderStyle.None;
            txtContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContraseña.ForeColor = Color.FromArgb(60, 60, 60);
            txtContraseña.Location = new Point(46, 12);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PlaceholderText = "CONTRASEÑA";
            txtContraseña.Size = new Size(322, 20);
            txtContraseña.TabIndex = 1;
            txtContraseña.UseSystemPasswordChar = true;
            // 
            // picContraseña
            // 
            picContraseña.Image = (Image)resources.GetObject("picContraseña.Image");
            picContraseña.Location = new Point(-1, 2);
            picContraseña.Margin = new Padding(3, 4, 3, 4);
            picContraseña.Name = "picContraseña";
            picContraseña.Size = new Size(39, 42);
            picContraseña.SizeMode = PictureBoxSizeMode.Zoom;
            picContraseña.TabIndex = 1;
            picContraseña.TabStop = false;
            // 
            // lblRecuperarContraseña
            // 
            lblRecuperarContraseña.AutoSize = true;
            lblRecuperarContraseña.Cursor = Cursors.Hand;
            lblRecuperarContraseña.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecuperarContraseña.ForeColor = Color.FromArgb(255, 85, 0);
            lblRecuperarContraseña.Location = new Point(231, 229);
            lblRecuperarContraseña.Name = "lblRecuperarContraseña";
            lblRecuperarContraseña.Size = new Size(153, 19);
            lblRecuperarContraseña.TabIndex = 3;
            lblRecuperarContraseña.Text = "¿Olvido su Contraseña?";
            // 
            // btnEntrar
            // 
            btnEntrar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.Location = new Point(30, 314);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEntrar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEntrar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnEntrar.Size = new Size(354, 55);
            btnEntrar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEntrar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEntrar.StateCommon.Border.Rounding = 10F;
            btnEntrar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnEntrar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.TabIndex = 4;
            btnEntrar.Values.DropDownArrowColor = Color.Empty;
            btnEntrar.Values.Text = "Entrar";
            // 
            // chkContraseña
            // 
            chkContraseña.AutoSize = true;
            chkContraseña.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkContraseña.ForeColor = Color.FromArgb(70, 70, 70);
            chkContraseña.Location = new Point(30, 229);
            chkContraseña.Name = "chkContraseña";
            chkContraseña.Size = new Size(151, 23);
            chkContraseña.TabIndex = 2;
            chkContraseña.Text = "Mostrar contraseña";
            chkContraseña.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEstado.Location = new Point(30, 274);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(354, 28);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Validando Credenciales...";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.Visible = false;
            // 
            // pnlSuperior
            // 
            pnlSuperior.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSuperior.BackColor = Color.White;
            pnlSuperior.BorderStyle = BorderStyle.None;
            pnlSuperior.Controls.Add(lblEstado);
            pnlSuperior.Controls.Add(lblLogin);
            pnlSuperior.Controls.Add(chkContraseña);
            pnlSuperior.Controls.Add(btnEntrar);
            pnlSuperior.Controls.Add(lblRecuperarContraseña);
            pnlSuperior.Controls.Add(pnlContraseña);
            pnlSuperior.Controls.Add(pnlUsuario);
            pnlSuperior.Location = new Point(50, 268);
            pnlSuperior.Margin = new Padding(3, 4, 3, 4);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(436, 408);
            pnlSuperior.TabIndex = 1;
            // 
            // lblLogin
            // 
            lblLogin.BackColor = Color.Transparent;
            lblLogin.Dock = DockStyle.Top;
            lblLogin.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.ForeColor = Color.FromArgb(30, 30, 30);
            lblLogin.Location = new Point(0, 0);
            lblLogin.Name = "lblLogin";
            lblLogin.Padding = new Padding(0, 18, 0, 0);
            lblLogin.Size = new Size(432, 60);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "INICIAR SESIÓN";
            lblLogin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(542, 713);
            Controls.Add(btnCerrar);
            Controls.Add(pnlSuperior);
            Controls.Add(picLogo);
            DoubleBuffered = true;
            Font = new Font("Nirmala UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUsuario).EndInit();
            pnlContraseña.ResumeLayout(false);
            pnlContraseña.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picContraseña).EndInit();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox1;
        private PictureBox picLogo;
        private Button btnCerrar;
        private Panel pnlUsuario;
        private TextBox txtUsuario;
        private PictureBox picUsuario;
        private Panel pnlContraseña;
        private TextBox txtContraseña;
        private PictureBox picContraseña;
        private Label lblRecuperarContraseña;
        private Krypton.Toolkit.KryptonButton btnEntrar;
        private CheckBox chkContraseña;
        private Label lblEstado;
        private Panel pnlSuperior;
        private Label lblLogin;
        private Controls.ModernPanel pnlContenedor;
    }
}