namespace Presentation.View.Forms
{
    partial class FormDocente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDocente));
            pnlSuperior = new Panel();
            btnCerrar = new Button();
            lblTitulo = new Label();
            pnlSeparacion = new Panel();
            pnlIzquierdo = new Panel();
            pnlDerecho = new Panel();
            btnGuardar = new Krypton.Toolkit.KryptonButton();
            btnCancelar = new Krypton.Toolkit.KryptonButton();
            tlpDatos = new TableLayoutPanel();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            cmbTipoDocumento = new ComboBox();
            cmbInstrumento = new ComboBox();
            lblApellido = new Label();
            lblNombres = new Label();
            lblNumeroDocumento = new Label();
            lblTipoDocumento = new Label();
            txtUbicacion = new TextBox();
            dtpFecha = new DateTimePicker();
            cmbCargo = new ComboBox();
            txtApellidos = new TextBox();
            txtNombres = new TextBox();
            txtNumeroDocumento = new TextBox();
            lblUbicacion = new Label();
            lblCargo = new Label();
            lblFecha = new Label();
            lblTelefonos = new Label();
            lblCorreo = new Label();
            lblInstrumento = new Label();
            pnlSuperior.SuspendLayout();
            tlpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackgroundImage = Properties.Resources.WhatsApp_Image_2026_05_06_at_5_41_42_AM;
            pnlSuperior.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSuperior.Controls.Add(btnCerrar);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(549, 40);
            pnlSuperior.TabIndex = 2;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(17, 12, 16);
            btnCerrar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.ImageAlign = ContentAlignment.MiddleRight;
            btnCerrar.Location = new Point(515, 0);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(34, 40);
            btnCerrar.TabIndex = 6;
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Left;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(17, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(159, 28);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Nuevo Docente";
            // 
            // pnlSeparacion
            // 
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(0, 40);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(549, 30);
            pnlSeparacion.TabIndex = 3;
            // 
            // pnlIzquierdo
            // 
            pnlIzquierdo.Dock = DockStyle.Left;
            pnlIzquierdo.Location = new Point(0, 70);
            pnlIzquierdo.Name = "pnlIzquierdo";
            pnlIzquierdo.Size = new Size(40, 498);
            pnlIzquierdo.TabIndex = 6;
            // 
            // pnlDerecho
            // 
            pnlDerecho.Dock = DockStyle.Right;
            pnlDerecho.Location = new Point(509, 70);
            pnlDerecho.Name = "pnlDerecho";
            pnlDerecho.Size = new Size(40, 498);
            pnlDerecho.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(117, 513);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(112, 31);
            btnGuardar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnGuardar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnGuardar.StateCommon.Border.Rounding = 5F;
            btnGuardar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnGuardar.StateCommon.Content.ShortText.Color2 = Color.White;
            btnGuardar.TabIndex = 8;
            btnGuardar.Values.DropDownArrowColor = Color.Empty;
            btnGuardar.Values.Text = "Guardar";
            // 
            // btnCancelar
            // 
            btnCancelar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Location = new Point(315, 513);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnCancelar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnCancelar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnCancelar.Size = new Size(112, 31);
            btnCancelar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnCancelar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnCancelar.StateCommon.Border.Rounding = 10F;
            btnCancelar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnCancelar.StateCommon.Content.ShortText.Color2 = Color.White;
            btnCancelar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.TabIndex = 9;
            btnCancelar.Values.DropDownArrowColor = Color.Empty;
            btnCancelar.Values.Text = "Limpiar";
            // 
            // tlpDatos
            // 
            tlpDatos.ColumnCount = 2;
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDatos.Controls.Add(txtCorreo, 1, 8);
            tlpDatos.Controls.Add(txtTelefono, 1, 7);
            tlpDatos.Controls.Add(cmbTipoDocumento, 1, 0);
            tlpDatos.Controls.Add(cmbInstrumento, 1, 9);
            tlpDatos.Controls.Add(lblApellido, 0, 3);
            tlpDatos.Controls.Add(lblNombres, 0, 2);
            tlpDatos.Controls.Add(lblNumeroDocumento, 0, 1);
            tlpDatos.Controls.Add(lblTipoDocumento, 0, 0);
            tlpDatos.Controls.Add(txtUbicacion, 1, 6);
            tlpDatos.Controls.Add(dtpFecha, 1, 4);
            tlpDatos.Controls.Add(cmbCargo, 1, 5);
            tlpDatos.Controls.Add(txtApellidos, 1, 3);
            tlpDatos.Controls.Add(txtNombres, 1, 2);
            tlpDatos.Controls.Add(txtNumeroDocumento, 1, 1);
            tlpDatos.Controls.Add(lblUbicacion, 0, 6);
            tlpDatos.Controls.Add(lblCargo, 0, 5);
            tlpDatos.Controls.Add(lblFecha, 0, 4);
            tlpDatos.Controls.Add(lblTelefonos, 0, 7);
            tlpDatos.Controls.Add(lblCorreo, 0, 8);
            tlpDatos.Controls.Add(lblInstrumento, 0, 9);
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Location = new Point(40, 70);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.RowCount = 11;
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 9.090908F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpDatos.Size = new Size(469, 400);
            tlpDatos.TabIndex = 10;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(237, 291);
            txtCorreo.MaxLength = 100;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(226, 27);
            txtCorreo.TabIndex = 50;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(237, 255);
            txtTelefono.MaxLength = 100;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(226, 27);
            txtTelefono.TabIndex = 49;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "V", "E", "P" });
            cmbTipoDocumento.Location = new Point(237, 3);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(226, 28);
            cmbTipoDocumento.TabIndex = 48;
            // 
            // cmbInstrumento
            // 
            cmbInstrumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstrumento.Location = new Point(237, 327);
            cmbInstrumento.Name = "cmbInstrumento";
            cmbInstrumento.Size = new Size(226, 28);
            cmbInstrumento.TabIndex = 45;
            // 
            // lblApellido
            // 
            lblApellido.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApellido.Location = new Point(3, 108);
            lblApellido.Name = "lblApellido";
            lblApellido.Padding = new Padding(0, 2, 0, 0);
            lblApellido.Size = new Size(228, 25);
            lblApellido.TabIndex = 12;
            lblApellido.Text = "Apellidos:";
            lblApellido.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombres
            // 
            lblNombres.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombres.Location = new Point(3, 72);
            lblNombres.Name = "lblNombres";
            lblNombres.Padding = new Padding(0, 2, 0, 0);
            lblNombres.Size = new Size(228, 25);
            lblNombres.TabIndex = 10;
            lblNombres.Text = "Nombres:";
            lblNombres.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNumeroDocumento
            // 
            lblNumeroDocumento.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumeroDocumento.Location = new Point(3, 36);
            lblNumeroDocumento.Name = "lblNumeroDocumento";
            lblNumeroDocumento.Padding = new Padding(0, 2, 0, 0);
            lblNumeroDocumento.Size = new Size(228, 25);
            lblNumeroDocumento.TabIndex = 8;
            lblNumeroDocumento.Text = "Nro Doc:";
            lblNumeroDocumento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTipoDocumento
            // 
            lblTipoDocumento.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoDocumento.Location = new Point(3, 0);
            lblTipoDocumento.Name = "lblTipoDocumento";
            lblTipoDocumento.Padding = new Padding(0, 2, 0, 0);
            lblTipoDocumento.Size = new Size(228, 25);
            lblTipoDocumento.TabIndex = 0;
            lblTipoDocumento.Text = "Tipo:";
            lblTipoDocumento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(237, 219);
            txtUbicacion.MaxLength = 100;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(226, 27);
            txtUbicacion.TabIndex = 33;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(237, 147);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(226, 27);
            dtpFecha.TabIndex = 34;
            dtpFecha.Format = DateTimePickerFormat.Short;
            // 
            // cmbCargo
            // 
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCargo.Location = new Point(237, 183);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(226, 28);
            cmbCargo.TabIndex = 28;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(237, 111);
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(226, 27);
            txtApellidos.TabIndex = 27;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(237, 75);
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(226, 27);
            txtNombres.TabIndex = 26;
            // 
            // txtNumeroDocumento
            // 
            txtNumeroDocumento.Location = new Point(237, 39);
            txtNumeroDocumento.MaxLength = 8;
            txtNumeroDocumento.Name = "txtNumeroDocumento";
            txtNumeroDocumento.Size = new Size(226, 27);
            txtNumeroDocumento.TabIndex = 25;
            // 
            // lblUbicacion
            // 
            lblUbicacion.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUbicacion.Location = new Point(3, 216);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Padding = new Padding(0, 2, 0, 0);
            lblUbicacion.Size = new Size(228, 25);
            lblUbicacion.TabIndex = 41;
            lblUbicacion.Text = "Ubicacion:";
            lblUbicacion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCargo
            // 
            lblCargo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCargo.Location = new Point(3, 180);
            lblCargo.Name = "lblCargo";
            lblCargo.Padding = new Padding(0, 2, 0, 0);
            lblCargo.Size = new Size(228, 25);
            lblCargo.TabIndex = 32;
            lblCargo.Text = "Cargo:";
            lblCargo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFecha
            // 
            lblFecha.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(3, 144);
            lblFecha.Name = "lblFecha";
            lblFecha.Padding = new Padding(0, 2, 0, 0);
            lblFecha.Size = new Size(228, 25);
            lblFecha.TabIndex = 39;
            lblFecha.Text = "Fecha de Nacimiento :";
            lblFecha.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTelefonos
            // 
            lblTelefonos.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefonos.Location = new Point(3, 252);
            lblTelefonos.Name = "lblTelefonos";
            lblTelefonos.Padding = new Padding(0, 2, 0, 0);
            lblTelefonos.Size = new Size(228, 25);
            lblTelefonos.TabIndex = 37;
            lblTelefonos.Text = "Telefono:";
            lblTelefonos.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCorreo
            // 
            lblCorreo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCorreo.Location = new Point(3, 288);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Padding = new Padding(0, 2, 0, 0);
            lblCorreo.Size = new Size(228, 25);
            lblCorreo.TabIndex = 30;
            lblCorreo.Text = "Correo Electronico:";
            lblCorreo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblInstrumento
            // 
            lblInstrumento.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInstrumento.Location = new Point(3, 324);
            lblInstrumento.Name = "lblInstrumento";
            lblInstrumento.Padding = new Padding(0, 2, 0, 0);
            lblInstrumento.Size = new Size(228, 25);
            lblInstrumento.TabIndex = 43;
            lblInstrumento.Text = "Intrumento:";
            lblInstrumento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormDocente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = Color.White;
            ClientSize = new Size(549, 568);
            Controls.Add(tlpDatos);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(pnlDerecho);
            Controls.Add(pnlIzquierdo);
            Controls.Add(pnlSeparacion);
            Controls.Add(pnlSuperior);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormDocente";
            Text = "FormEmpleado";
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            tlpDatos.ResumeLayout(false);
            tlpDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlSuperior;
        private Label lblTitulo;
        private Panel pnlSeparacion;
        private Panel pnlIzquierdo;
        private Panel pnlDerecho;
        private Krypton.Toolkit.KryptonButton btnGuardar;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Button btnCerrar;
        private TableLayoutPanel tlpDatos;
        private ComboBox cmbTipoDocumento;
        private TextBox txtTelefono;
        private Label lblTelefonos;
        private Label lblApellido;
        private Label lblNombres;
        private Label lblNumeroDocumento;
        private Label lblTipoDocumento;
        private TextBox txtUbicacion;
        private DateTimePicker dtpFecha;
        private ComboBox cmbCargo;
        private TextBox txtApellidos;
        private TextBox txtNombres;
        private TextBox txtNumeroDocumento;
        private Label lblUbicacion;
        private Label lblCargo;
        private Label lblFecha;
        private Label lblCorreo;
        private Label lblInstrumento;
        private ComboBox cmbInstrumento;
        private TextBox txtCorreo;
    }
}