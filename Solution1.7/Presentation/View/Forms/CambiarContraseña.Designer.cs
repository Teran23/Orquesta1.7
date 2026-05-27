namespace Presentation.View.Forms
{
    partial class CambiarContraseña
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CambiarContraseña));
            la = new Panel();
            txtContraseñaActual = new TextBox();
            panel2 = new Panel();
            txtNuevaContraseña = new TextBox();
            panel3 = new Panel();
            txtConfirmarContraseña = new TextBox();
            chkMostrarContraseña = new CheckBox();
            btnValidar = new Krypton.Toolkit.KryptonButton();
            btnCerrar = new Button();
            lblCambiarContraseña = new Label();
            la.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // la
            // 
            la.BackColor = Color.White;
            la.BorderStyle = BorderStyle.FixedSingle;
            la.Controls.Add(txtContraseñaActual);
            la.Location = new Point(71, 145);
            la.Margin = new Padding(4);
            la.Name = "la";
            la.Size = new Size(443, 72);
            la.TabIndex = 0;
            // 
            // txtContraseñaActual
            // 
            txtContraseñaActual.BorderStyle = BorderStyle.None;
            txtContraseñaActual.Location = new Point(29, 24);
            txtContraseñaActual.Margin = new Padding(4);
            txtContraseñaActual.Name = "txtContraseñaActual";
            txtContraseñaActual.PlaceholderText = "Contraseña Actual";
            txtContraseñaActual.Size = new Size(384, 24);
            txtContraseñaActual.TabIndex = 1;
            txtContraseñaActual.UseSystemPasswordChar = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtNuevaContraseña);
            panel2.Location = new Point(71, 249);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(444, 72);
            panel2.TabIndex = 1;
            // 
            // txtNuevaContraseña
            // 
            txtNuevaContraseña.BorderStyle = BorderStyle.None;
            txtNuevaContraseña.Location = new Point(30, 20);
            txtNuevaContraseña.Margin = new Padding(4);
            txtNuevaContraseña.Name = "txtNuevaContraseña";
            txtNuevaContraseña.PlaceholderText = "Nueva Contraseña";
            txtNuevaContraseña.Size = new Size(384, 24);
            txtNuevaContraseña.TabIndex = 1;
            txtNuevaContraseña.UseSystemPasswordChar = true;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(txtConfirmarContraseña);
            panel3.Location = new Point(71, 356);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(444, 72);
            panel3.TabIndex = 1;
            // 
            // txtConfirmarContraseña
            // 
            txtConfirmarContraseña.BorderStyle = BorderStyle.None;
            txtConfirmarContraseña.Location = new Point(30, 25);
            txtConfirmarContraseña.Margin = new Padding(4);
            txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            txtConfirmarContraseña.PlaceholderText = "Confirmar Contraseña";
            txtConfirmarContraseña.Size = new Size(384, 24);
            txtConfirmarContraseña.TabIndex = 0;
            txtConfirmarContraseña.UseSystemPasswordChar = true;
            // 
            // chkMostrarContraseña
            // 
            chkMostrarContraseña.AutoSize = true;
            chkMostrarContraseña.BackColor = Color.Transparent;
            chkMostrarContraseña.ForeColor = Color.FromArgb(255, 128, 0);
            chkMostrarContraseña.Location = new Point(315, 452);
            chkMostrarContraseña.Margin = new Padding(4);
            chkMostrarContraseña.Name = "chkMostrarContraseña";
            chkMostrarContraseña.Size = new Size(194, 29);
            chkMostrarContraseña.TabIndex = 2;
            chkMostrarContraseña.Text = "Mostrar Contraseña";
            chkMostrarContraseña.UseVisualStyleBackColor = false;
            // 
            // btnValidar
            // 
            btnValidar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnValidar.Cursor = Cursors.Hand;
            btnValidar.Location = new Point(72, 564);
            btnValidar.Margin = new Padding(4);
            btnValidar.Name = "btnValidar";
            btnValidar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnValidar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnValidar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnValidar.Size = new Size(442, 69);
            btnValidar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnValidar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnValidar.StateCommon.Border.Rounding = 10F;
            btnValidar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnValidar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValidar.TabIndex = 5;
            btnValidar.Values.DropDownArrowColor = Color.Empty;
            btnValidar.Values.Text = "Validar";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(16, 19, 24);
            btnCerrar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.ImageAlign = ContentAlignment.MiddleRight;
            btnCerrar.Location = new Point(548, 15);
            btnCerrar.Margin = new Padding(4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(33, 34);
            btnCerrar.TabIndex = 6;
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // lblCambiarContraseña
            // 
            lblCambiarContraseña.AutoSize = true;
            lblCambiarContraseña.BackColor = Color.Transparent;
            lblCambiarContraseña.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCambiarContraseña.ForeColor = Color.White;
            lblCambiarContraseña.Location = new Point(128, 64);
            lblCambiarContraseña.Name = "lblCambiarContraseña";
            lblCambiarContraseña.Size = new Size(322, 45);
            lblCambiarContraseña.TabIndex = 7;
            lblCambiarContraseña.Text = "Cambiar Contraseña";
            // 
            // CambiarContraseña
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.descargar__17_;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(596, 710);
            Controls.Add(lblCambiarContraseña);
            Controls.Add(btnCerrar);
            Controls.Add(btnValidar);
            Controls.Add(chkMostrarContraseña);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(la);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "CambiarContraseña";
            Text = "Form1";
            la.ResumeLayout(false);
            la.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel la;
        private Panel panel2;
        private Panel panel3;
        private CheckBox chkMostrarContraseña;
        private TextBox txtNuevaContraseña;
        private TextBox txtConfirmarContraseña;
        private TextBox txtContraseñaActual;
        private Krypton.Toolkit.KryptonButton btnValidar;
        private Button btnCerrar;
        private Label lblCambiarContraseña;
    }
}