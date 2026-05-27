namespace Presentation.View.Forms
{
    partial class FormRecuperarContrasena
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecuperarContrasena));
            btnValidar = new Krypton.Toolkit.KryptonButton();
            lblTitulo = new Label();
            panelToken = new Panel();
            txtToken = new TextBox();
            panelNueva = new Panel();
            txtNuevaContrasena = new TextBox();
            panelConfirmar = new Panel();
            txtConfirmarContrasena = new TextBox();
            btnCerrar = new Button();
            panelToken.SuspendLayout();
            panelNueva.SuspendLayout();
            panelConfirmar.SuspendLayout();
            SuspendLayout();
            // 
            // btnValidar
            // 
            btnValidar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnValidar.Cursor = Cursors.Hand;
            btnValidar.Location = new Point(110, 449);
            btnValidar.Margin = new Padding(2, 2, 2, 2);
            btnValidar.Name = "btnValidar";
            btnValidar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnValidar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnValidar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnValidar.Size = new Size(184, 44);
            btnValidar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnValidar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnValidar.StateCommon.Border.Rounding = 10F;
            btnValidar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnValidar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnValidar.TabIndex = 5;
            btnValidar.Values.DropDownArrowColor = Color.Empty;
            btnValidar.Values.Text = "Validar";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(53, 59);
            lblTitulo.Margin = new Padding(2, 0, 2, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(299, 37);
            lblTitulo.TabIndex = 8;
            lblTitulo.Text = "Recuperar Contraseña";
            // 
            // panelToken
            // 
            panelToken.BackColor = Color.White;
            panelToken.BorderStyle = BorderStyle.FixedSingle;
            panelToken.Controls.Add(txtToken);
            panelToken.Location = new Point(30, 146);
            panelToken.Name = "panelToken";
            panelToken.Size = new Size(348, 52);
            panelToken.TabIndex = 10;
            // 
            // txtToken
            // 
            txtToken.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtToken.BorderStyle = BorderStyle.None;
            txtToken.Location = new Point(22, 21);
            txtToken.Name = "txtToken";
            txtToken.PlaceholderText = "Token";
            txtToken.Size = new Size(300, 20);
            txtToken.TabIndex = 1;
            // 
            // panelNueva
            // 
            panelNueva.BackColor = Color.White;
            panelNueva.BorderStyle = BorderStyle.FixedSingle;
            panelNueva.Controls.Add(txtNuevaContrasena);
            panelNueva.Location = new Point(30, 218);
            panelNueva.Name = "panelNueva";
            panelNueva.Size = new Size(348, 52);
            panelNueva.TabIndex = 11;
            // 
            // txtNuevaContrasena
            // 
            txtNuevaContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNuevaContrasena.BorderStyle = BorderStyle.None;
            txtNuevaContrasena.Location = new Point(22, 21);
            txtNuevaContrasena.Name = "txtNuevaContrasena";
            txtNuevaContrasena.PlaceholderText = "Nueva Contraseña";
            txtNuevaContrasena.Size = new Size(300, 20);
            txtNuevaContrasena.TabIndex = 1;
            txtNuevaContrasena.UseSystemPasswordChar = true;
            // 
            // panelConfirmar
            // 
            panelConfirmar.BackColor = Color.White;
            panelConfirmar.BorderStyle = BorderStyle.FixedSingle;
            panelConfirmar.Controls.Add(txtConfirmarContrasena);
            panelConfirmar.Location = new Point(30, 292);
            panelConfirmar.Name = "panelConfirmar";
            panelConfirmar.Size = new Size(348, 52);
            panelConfirmar.TabIndex = 12;
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmarContrasena.BorderStyle = BorderStyle.None;
            txtConfirmarContrasena.Location = new Point(22, 21);
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.PlaceholderText = "Confirmar Contraseña";
            txtConfirmarContrasena.Size = new Size(300, 20);
            txtConfirmarContrasena.TabIndex = 1;
            txtConfirmarContrasena.UseSystemPasswordChar = true;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(32, 41, 40);
            btnCerrar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.ImageAlign = ContentAlignment.MiddleRight;
            btnCerrar.Location = new Point(379, 10);
            btnCerrar.Margin = new Padding(2, 2, 2, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(27, 22);
            btnCerrar.TabIndex = 14;
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // FormRecuperarContrasena
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.descargar__17_;
            ClientSize = new Size(416, 526);
            Controls.Add(btnCerrar);
            Controls.Add(panelConfirmar);
            Controls.Add(panelNueva);
            Controls.Add(panelToken);
            Controls.Add(lblTitulo);
            Controls.Add(btnValidar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 2, 2, 2);
            Name = "FormRecuperarContrasena";
            Text = "Recuperar Contraseña";
            panelToken.ResumeLayout(false);
            panelToken.PerformLayout();
            panelNueva.ResumeLayout(false);
            panelNueva.PerformLayout();
            panelConfirmar.ResumeLayout(false);
            panelConfirmar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Krypton.Toolkit.KryptonButton btnValidar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelToken;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Panel panelNueva;
        private System.Windows.Forms.TextBox txtNuevaContrasena;
        private System.Windows.Forms.Panel panelConfirmar;
        private System.Windows.Forms.TextBox txtConfirmarContrasena;
        private System.Windows.Forms.Button btnCerrar;
    }
}