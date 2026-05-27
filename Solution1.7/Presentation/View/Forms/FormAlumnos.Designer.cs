namespace Presentation.View.Forms
{
    partial class FormAlumnos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(FormAlumnos));

            // ── Declaraciones ────────────────────────────────────
            pnlSuperior       = new Panel();
            btnCerrar         = new Button();
            lblTitulo         = new Label();
            pnlSeparacion     = new Panel();
            pnlIzquierdo      = new Panel();
            pnlDerecho        = new Panel();
            tlpDatos          = new TableLayoutPanel();

            // Fila 0 – Cedulado
            lblCedulado       = new Label();
            cmbCedulado       = new ComboBox();
            // Fila 1 – Cédula
            lblCedula         = new Label();
            pnlCedula         = new Panel();
            cmbTipoDocumento  = new ComboBox();
            txtCedula         = new TextBox();
            // Fila 2 – Nombres
            lblNombres        = new Label();
            txtNombres        = new TextBox();
            // Fila 3 – Apellidos
            lblApellido       = new Label();
            txtApellidos      = new TextBox();
            // Fila 4 – Género
            lblGenero         = new Label();
            cmbGenero         = new ComboBox();
            // Fila 5 – Fecha Nacimiento
            lblFechaNac       = new Label();
            dtpFecha          = new DateTimePicker();
            // Fila 6 – Dirección
            lblUbicacion      = new Label();
            txtUbicacion      = new TextBox();
            // Fila 7 – Parentesco
            lblParentesco     = new Label();
            cmbParentesco     = new ComboBox();
            // Fila 8 – Cédula Representante
            lblFecha          = new Label();
            txtFecha          = new TextBox();
            // Fila 9 – Nombres Representante
            lblNombresRep     = new Label();
            txtNombresRep     = new TextBox();
            // Fila 10 – Apellidos Representante
            lblApellidosRep   = new Label();
            txtApellidosRep   = new TextBox();
            // Fila 11 – Teléfono
            lblTelefonos      = new Label();
            txtTelefonos      = new TextBox();
            // Fila 12 – Correo
            lblCorreo         = new Label();
            txtCorreo         = new TextBox();
            // Fila 13 – Instrumento
            lblInstrumento    = new Label();
            cmbInstrumento    = new ComboBox();

            // Botones
            btnGuardar        = new Krypton.Toolkit.KryptonButton();
            btnCancelar       = new Krypton.Toolkit.KryptonButton();

            pnlSuperior.SuspendLayout();
            pnlCedula.SuspendLayout();
            tlpDatos.SuspendLayout();
            SuspendLayout();

            // ── pnlSuperior ──────────────────────────────────────
            pnlSuperior.BackgroundImage = Properties.Resources.WhatsApp_Image_2026_05_06_at_5_41_42_AM;
            pnlSuperior.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSuperior.Controls.Add(btnCerrar);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(549, 40);
            pnlSuperior.TabIndex = 3;

            // ── btnCerrar ─────────────────────────────────────────
            btnCerrar.BackColor = Color.FromArgb(17, 12, 16);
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

            // ── lblTitulo ─────────────────────────────────────────
            lblTitulo.Anchor = AnchorStyles.Left;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(17, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(180, 28);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Nuevo Estudiante";

            // ── pnlSeparacion ─────────────────────────────────────
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(0, 40);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(549, 20);
            pnlSeparacion.TabIndex = 4;

            // ── pnlIzquierdo / pnlDerecho ────────────────────────
            pnlIzquierdo.Dock = DockStyle.Left;
            pnlIzquierdo.Location = new Point(0, 60);
            pnlIzquierdo.Name = "pnlIzquierdo";
            pnlIzquierdo.Size = new Size(30, 680);
            pnlIzquierdo.TabIndex = 7;

            pnlDerecho.Dock = DockStyle.Right;
            pnlDerecho.Location = new Point(519, 60);
            pnlDerecho.Name = "pnlDerecho";
            pnlDerecho.Size = new Size(30, 680);
            pnlDerecho.TabIndex = 8;

            // ── tlpDatos — 14 filas ───────────────────────────────
            tlpDatos.ColumnCount = 2;
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpDatos.RowCount = 14;
            for (int i = 0; i < 14; i++)
                tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Location = new Point(30, 60);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.Size = new Size(489, 532);
            tlpDatos.TabIndex = 9;
            tlpDatos.Paint += tlpDatos_Paint;

            // Fila 0 – Cedulado
            tlpDatos.Controls.Add(lblCedulado,  0, 0);
            tlpDatos.Controls.Add(cmbCedulado,  1, 0);
            // Fila 1 – Cédula
            tlpDatos.Controls.Add(lblCedula,    0, 1);
            tlpDatos.Controls.Add(pnlCedula,    1, 1);
            // Fila 2 – Nombres
            tlpDatos.Controls.Add(lblNombres,   0, 2);
            tlpDatos.Controls.Add(txtNombres,   1, 2);
            // Fila 3 – Apellidos
            tlpDatos.Controls.Add(lblApellido,  0, 3);
            tlpDatos.Controls.Add(txtApellidos, 1, 3);
            // Fila 4 – Género
            tlpDatos.Controls.Add(lblGenero,    0, 4);
            tlpDatos.Controls.Add(cmbGenero,    1, 4);
            // Fila 5 – Fecha Nacimiento
            tlpDatos.Controls.Add(lblFechaNac,  0, 5);
            tlpDatos.Controls.Add(dtpFecha,     1, 5);
            // Fila 6 – Dirección
            tlpDatos.Controls.Add(lblUbicacion, 0, 6);
            tlpDatos.Controls.Add(txtUbicacion, 1, 6);
            // Fila 7 – Parentesco
            tlpDatos.Controls.Add(lblParentesco, 0, 7);
            tlpDatos.Controls.Add(cmbParentesco, 1, 7);
            // Fila 8 – Cédula Representante
            tlpDatos.Controls.Add(lblFecha,     0, 8);
            tlpDatos.Controls.Add(txtFecha,     1, 8);
            // Fila 9 – Nombres Representante
            tlpDatos.Controls.Add(lblNombresRep, 0, 9);
            tlpDatos.Controls.Add(txtNombresRep, 1, 9);
            // Fila 10 – Apellidos Representante
            tlpDatos.Controls.Add(lblApellidosRep, 0, 10);
            tlpDatos.Controls.Add(txtApellidosRep, 1, 10);
            // Fila 11 – Teléfono
            tlpDatos.Controls.Add(lblTelefonos, 0, 11);
            tlpDatos.Controls.Add(txtTelefonos, 1, 11);
            // Fila 12 – Correo
            tlpDatos.Controls.Add(lblCorreo,    0, 12);
            tlpDatos.Controls.Add(txtCorreo,    1, 12);
            // Fila 13 – Instrumento
            tlpDatos.Controls.Add(lblInstrumento, 0, 13);
            tlpDatos.Controls.Add(cmbInstrumento, 1, 13);

            // ── Controles individuales ────────────────────────────

            // lblCedulado
            lblCedulado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCedulado.Dock = DockStyle.Fill;
            lblCedulado.Name = "lblCedulado";
            lblCedulado.Text = "¿Cedulado?";
            lblCedulado.TextAlign = ContentAlignment.MiddleLeft;
            lblCedulado.Padding = new Padding(4, 0, 0, 0);
            lblCedulado.TabIndex = 0;

            // cmbCedulado
            cmbCedulado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCedulado.Items.AddRange(new object[] { "Sí", "No" });
            cmbCedulado.Dock = DockStyle.Fill;
            cmbCedulado.Name = "cmbCedulado";
            cmbCedulado.TabIndex = 1;

            // lblCedula
            lblCedula.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCedula.Dock = DockStyle.Fill;
            lblCedula.Name = "lblCedula";
            lblCedula.Text = "Número de Documento:";
            lblCedula.TextAlign = ContentAlignment.MiddleLeft;
            lblCedula.Padding = new Padding(4, 0, 0, 0);
            lblCedula.TabIndex = 2;

            // pnlCedula
            pnlCedula.Controls.Add(cmbTipoDocumento);
            pnlCedula.Controls.Add(txtCedula);
            pnlCedula.Dock = DockStyle.Fill;
            pnlCedula.Margin = new Padding(0);
            pnlCedula.Name = "pnlCedula";
            pnlCedula.TabIndex = 3;

            // cmbTipoDocumento
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.Items.AddRange(new object[] { "V", "E", "P" });
            cmbTipoDocumento.Location = new Point(0, 5);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(50, 27);
            cmbTipoDocumento.TabIndex = 0;

            // txtCedula
            txtCedula.Location = new Point(54, 5);
            txtCedula.MaxLength = 8;
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(150, 27);
            txtCedula.TabIndex = 1;

            // lblNombres
            lblNombres.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNombres.Dock = DockStyle.Fill;
            lblNombres.Name = "lblNombres";
            lblNombres.Text = "Nombres:";
            lblNombres.TextAlign = ContentAlignment.MiddleLeft;
            lblNombres.Padding = new Padding(4, 0, 0, 0);
            lblNombres.TabIndex = 4;

            // txtNombres
            txtNombres.Dock = DockStyle.Fill;
            txtNombres.MaxLength = 100;
            txtNombres.Name = "txtNombres";
            txtNombres.TabIndex = 5;

            // lblApellido
            lblApellido.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblApellido.Dock = DockStyle.Fill;
            lblApellido.Name = "lblApellido";
            lblApellido.Text = "Apellidos:";
            lblApellido.TextAlign = ContentAlignment.MiddleLeft;
            lblApellido.Padding = new Padding(4, 0, 0, 0);
            lblApellido.TabIndex = 6;

            // txtApellidos
            txtApellidos.Dock = DockStyle.Fill;
            txtApellidos.MaxLength = 100;
            txtApellidos.Name = "txtApellidos";
            txtApellidos.TabIndex = 7;

            // lblGenero
            lblGenero.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGenero.Dock = DockStyle.Fill;
            lblGenero.Name = "lblGenero";
            lblGenero.Text = "Género:";
            lblGenero.TextAlign = ContentAlignment.MiddleLeft;
            lblGenero.Padding = new Padding(4, 0, 0, 0);
            lblGenero.TabIndex = 8;

            // cmbGenero
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenero.Items.AddRange(new object[] { "Masculino", "Femenino" });
            cmbGenero.Dock = DockStyle.Fill;
            cmbGenero.Name = "cmbGenero";
            cmbGenero.TabIndex = 9;

            // lblFechaNac
            lblFechaNac.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFechaNac.Dock = DockStyle.Fill;
            lblFechaNac.Name = "lblFechaNac";
            lblFechaNac.Text = "Fecha de Nacimiento:";
            lblFechaNac.TextAlign = ContentAlignment.MiddleLeft;
            lblFechaNac.Padding = new Padding(4, 0, 0, 0);
            lblFechaNac.TabIndex = 10;

            // dtpFecha
            dtpFecha.Dock = DockStyle.Fill;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Name = "dtpFecha";
            dtpFecha.TabIndex = 11;

            // lblUbicacion
            lblUbicacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUbicacion.Dock = DockStyle.Fill;
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Text = "Dirección:";
            lblUbicacion.TextAlign = ContentAlignment.MiddleLeft;
            lblUbicacion.Padding = new Padding(4, 0, 0, 0);
            lblUbicacion.TabIndex = 12;

            // txtUbicacion
            txtUbicacion.Dock = DockStyle.Fill;
            txtUbicacion.MaxLength = 255;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.TabIndex = 13;

            // lblParentesco
            lblParentesco.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblParentesco.Dock = DockStyle.Fill;
            lblParentesco.Name = "lblParentesco";
            lblParentesco.Text = "Parentesco:";
            lblParentesco.TextAlign = ContentAlignment.MiddleLeft;
            lblParentesco.Padding = new Padding(4, 0, 0, 0);
            lblParentesco.TabIndex = 14;

            // cmbParentesco
            cmbParentesco.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParentesco.Items.AddRange(new object[] { "Padre", "Madre", "Representante" });
            cmbParentesco.Dock = DockStyle.Fill;
            cmbParentesco.Name = "cmbParentesco";
            cmbParentesco.TabIndex = 15;

            // lblFecha (Cédula Representante)
            lblFecha.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFecha.Dock = DockStyle.Fill;
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Cédula Representante:";
            lblFecha.TextAlign = ContentAlignment.MiddleLeft;
            lblFecha.Padding = new Padding(4, 0, 0, 0);
            lblFecha.TabIndex = 16;
            lblFecha.Click += lblFecha_Click;

            // txtFecha (reutilizado como cédula del representante)
            txtFecha.Dock = DockStyle.Fill;
            txtFecha.MaxLength = 150;
            txtFecha.Name = "txtFecha";
            txtFecha.TabIndex = 17;
            txtFecha.TextChanged += txtFecha_TextChanged;

            // lblNombresRep
            lblNombresRep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNombresRep.Dock = DockStyle.Fill;
            lblNombresRep.Name = "lblNombresRep";
            lblNombresRep.Text = "Nombres Representante:";
            lblNombresRep.TextAlign = ContentAlignment.MiddleLeft;
            lblNombresRep.Padding = new Padding(4, 0, 0, 0);
            lblNombresRep.TabIndex = 18;

            // txtNombresRep
            txtNombresRep.Dock = DockStyle.Fill;
            txtNombresRep.MaxLength = 150;
            txtNombresRep.Name = "txtNombresRep";
            txtNombresRep.TabIndex = 19;

            // lblApellidosRep
            lblApellidosRep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblApellidosRep.Dock = DockStyle.Fill;
            lblApellidosRep.Name = "lblApellidosRep";
            lblApellidosRep.Text = "Apellidos Representante:";
            lblApellidosRep.TextAlign = ContentAlignment.MiddleLeft;
            lblApellidosRep.Padding = new Padding(4, 0, 0, 0);
            lblApellidosRep.TabIndex = 20;

            // txtApellidosRep
            txtApellidosRep.Dock = DockStyle.Fill;
            txtApellidosRep.MaxLength = 150;
            txtApellidosRep.Name = "txtApellidosRep";
            txtApellidosRep.TabIndex = 21;

            // lblTelefonos
            lblTelefonos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTelefonos.Dock = DockStyle.Fill;
            lblTelefonos.Name = "lblTelefonos";
            lblTelefonos.Text = "Teléfono:";
            lblTelefonos.TextAlign = ContentAlignment.MiddleLeft;
            lblTelefonos.Padding = new Padding(4, 0, 0, 0);
            lblTelefonos.TabIndex = 22;

            // txtTelefonos
            txtTelefonos.Dock = DockStyle.Fill;
            txtTelefonos.MaxLength = 50;
            txtTelefonos.Name = "txtTelefonos";
            txtTelefonos.TabIndex = 23;

            // lblCorreo
            lblCorreo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCorreo.Dock = DockStyle.Fill;
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo Electrónico:";
            lblCorreo.TextAlign = ContentAlignment.MiddleLeft;
            lblCorreo.Padding = new Padding(4, 0, 0, 0);
            lblCorreo.TabIndex = 24;
            lblCorreo.Click += lblCorreo_Click;

            // txtCorreo
            txtCorreo.Dock = DockStyle.Fill;
            txtCorreo.MaxLength = 50;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.TabIndex = 25;

            // lblInstrumento
            lblInstrumento.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblInstrumento.Dock = DockStyle.Fill;
            lblInstrumento.Name = "lblInstrumento";
            lblInstrumento.Text = "Instrumento:";
            lblInstrumento.TextAlign = ContentAlignment.MiddleLeft;
            lblInstrumento.Padding = new Padding(4, 0, 0, 0);
            lblInstrumento.TabIndex = 26;

            // cmbInstrumento — IDs fijos de la tabla instrumento
            cmbInstrumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstrumento.DisplayMember = "Text";
            cmbInstrumento.ValueMember   = "Value";
            cmbInstrumento.Items.AddRange(new object[]
            {
                new { Text = "1 - Mandolina",  Value = 1 },
                new { Text = "2 - Bandolina",  Value = 2 },
                new { Text = "3 - Arpa",        Value = 3 },
                new { Text = "4 - Cuatro",      Value = 4 },
                new { Text = "5 - Maracas",     Value = 5 },
                new { Text = "6 - Contrabajo",  Value = 6 },
            });
            cmbInstrumento.Dock = DockStyle.Fill;
            cmbInstrumento.Name = "cmbInstrumento";
            cmbInstrumento.TabIndex = 27;

            // ── btnGuardar ─────────────────────────────────────────
            btnGuardar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Location = new Point(80, 608);
            btnGuardar.Margin = new Padding(2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnGuardar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnGuardar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnGuardar.Size = new Size(130, 35);
            btnGuardar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnGuardar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnGuardar.StateCommon.Border.Rounding = 10F;
            btnGuardar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnGuardar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnGuardar.TabIndex = 30;
            btnGuardar.Values.DropDownArrowColor = Color.Empty;
            btnGuardar.Values.Text = "Guardar";

            // ── btnCancelar ───────────────────────────────────────
            btnCancelar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Location = new Point(310, 608);
            btnCancelar.Margin = new Padding(2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnCancelar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnCancelar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnCancelar.Size = new Size(130, 35);
            btnCancelar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnCancelar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnCancelar.StateCommon.Border.Rounding = 10F;
            btnCancelar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnCancelar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnCancelar.TabIndex = 31;
            btnCancelar.Values.DropDownArrowColor = Color.Empty;
            btnCancelar.Values.Text = "Limpiar";

            // ── FormAlumnos ───────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(549, 656);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(tlpDatos);
            Controls.Add(pnlDerecho);
            Controls.Add(pnlIzquierdo);
            Controls.Add(pnlSeparacion);
            Controls.Add(pnlSuperior);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAlumnos";
            Text = "FormAlumnos";

            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlCedula.ResumeLayout(false);
            pnlCedula.PerformLayout();
            tlpDatos.ResumeLayout(false);
            tlpDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Button btnCerrar;
        private Label lblTitulo;
        private Panel pnlSeparacion;
        private Panel pnlIzquierdo;
        private Panel pnlDerecho;
        private TableLayoutPanel tlpDatos;

        private Label   lblCedulado;
        private ComboBox cmbCedulado;

        private Label   lblCedula;
        private Panel   pnlCedula;
        private ComboBox cmbTipoDocumento;
        private TextBox  txtCedula;

        private Label   lblNombres;
        private TextBox txtNombres;

        private Label   lblApellido;
        private TextBox txtApellidos;

        private Label   lblGenero;
        private ComboBox cmbGenero;

        private Label          lblFechaNac;
        private DateTimePicker dtpFecha;

        private Label   lblUbicacion;
        private TextBox txtUbicacion;

        private Label    lblParentesco;
        private ComboBox cmbParentesco;

        private Label   lblFecha;       // Cédula Representante
        private TextBox txtFecha;

        private Label   lblNombresRep;
        private TextBox txtNombresRep;

        private Label   lblApellidosRep;
        private TextBox txtApellidosRep;

        private Label   lblTelefonos;
        private TextBox txtTelefonos;

        private Label   lblCorreo;
        private TextBox txtCorreo;

        private Label    lblInstrumento;
        private ComboBox cmbInstrumento;

        private Krypton.Toolkit.KryptonButton btnGuardar;
        private Krypton.Toolkit.KryptonButton btnCancelar;

        // Remanentes del designer original (no usados, se mantienen para no romper refs)
        private Label lblCargo = new Label();
        private TextBox txtParentesco = new TextBox();
        private TextBox txtInstrumentos = new TextBox();
    }
}
