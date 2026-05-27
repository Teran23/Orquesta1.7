namespace Presentation.View.UserControls
{
    partial class Alumnos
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            pnlSeparacion = new Panel();
            pnlSeparacion2 = new Panel();
            tlpBuscar = new TableLayoutPanel();
            pnlBuscar = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            tlpDatos = new TableLayoutPanel();
            dgvNominaFIAN = new DataGridView();
            pnlInformacion = new Panel();
            lblAlumnosTotal = new Label();
            lblInformacion = new Label();
            tlpInformacion = new TableLayoutPanel();
            idEstudiantes = new DataGridViewTextBoxColumn();
            cedulado = new DataGridViewTextBoxColumn();
            cedula = new DataGridViewTextBoxColumn();
            Nombres = new DataGridViewTextBoxColumn();
            Apellidos = new DataGridViewTextBoxColumn();
            fechaNacimiento = new DataGridViewTextBoxColumn();
            idUbicacion = new DataGridViewTextBoxColumn();
            idParentesco = new DataGridViewTextBoxColumn();
            idTelefono = new DataGridViewTextBoxColumn();
            idCorreo = new DataGridViewTextBoxColumn();
            idInstrumento = new DataGridViewTextBoxColumn();
            pnlInferior = new Panel();
            btnEliminar = new Krypton.Toolkit.KryptonButton();
            btnEditar = new Krypton.Toolkit.KryptonButton();
            btnAgregar = new Krypton.Toolkit.KryptonButton();
            pnlSuperior.SuspendLayout();
            tlpBuscar.SuspendLayout();
            pnlBuscar.SuspendLayout();
            tlpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNominaFIAN).BeginInit();
            pnlInformacion.SuspendLayout();
            tlpInformacion.SuspendLayout();
            pnlInferior.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackgroundImage = Properties.Resources.WhatsApp_Image_2026_05_06_at_5_41_42_AM;
            pnlSuperior.BackgroundImageLayout = ImageLayout.Stretch;
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Margin = new Padding(4, 4, 4, 4);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(835, 50);
            pnlSuperior.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Left;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(21, 8);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(133, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "ALUMNOS";
            // 
            // pnlSeparacion
            // 
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(0, 50);
            pnlSeparacion.Margin = new Padding(4, 4, 4, 4);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(835, 38);
            pnlSeparacion.TabIndex = 3;
            // 
            // pnlSeparacion2
            // 
            pnlSeparacion2.Dock = DockStyle.Top;
            pnlSeparacion2.Location = new Point(0, 178);
            pnlSeparacion2.Margin = new Padding(4, 4, 4, 4);
            pnlSeparacion2.Name = "pnlSeparacion2";
            pnlSeparacion2.Size = new Size(835, 38);
            pnlSeparacion2.TabIndex = 13;
            // 
            // tlpBuscar
            // 
            tlpBuscar.ColumnCount = 3;
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpBuscar.Controls.Add(pnlBuscar, 1, 0);
            tlpBuscar.Dock = DockStyle.Top;
            tlpBuscar.Location = new Point(0, 216);
            tlpBuscar.Margin = new Padding(4, 4, 4, 4);
            tlpBuscar.Name = "tlpBuscar";
            tlpBuscar.RowCount = 1;
            tlpBuscar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBuscar.Size = new Size(835, 90);
            tlpBuscar.TabIndex = 14;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(lblBuscar);
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Dock = DockStyle.Fill;
            pnlBuscar.Location = new Point(87, 4);
            pnlBuscar.Margin = new Padding(4, 4, 4, 4);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(660, 82);
            pnlBuscar.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.Anchor = AnchorStyles.Right;
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(504, 16);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(67, 25);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Right;
            txtBuscar.Location = new Point(504, 45);
            txtBuscar.Margin = new Padding(4, 4, 4, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(155, 31);
            txtBuscar.TabIndex = 0;
            // 
            // tlpDatos
            // 
            tlpDatos.ColumnCount = 3;
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpDatos.Controls.Add(dgvNominaFIAN, 1, 0);
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Location = new Point(0, 306);
            tlpDatos.Margin = new Padding(4, 4, 4, 4);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.RowCount = 1;
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
            tlpDatos.Size = new Size(835, 225);
            tlpDatos.TabIndex = 15;
            // 
            // dgvNominaFIAN
            // 
            dgvNominaFIAN.AllowUserToAddRows = false;
            dgvNominaFIAN.AllowUserToDeleteRows = false;
            dgvNominaFIAN.RowHeadersVisible = false;
            dgvNominaFIAN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvNominaFIAN.BackgroundColor = Color.White;
            dgvNominaFIAN.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvNominaFIAN.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvNominaFIAN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNominaFIAN.Columns.AddRange(new DataGridViewColumn[] { idEstudiantes, cedulado, cedula, Nombres, Apellidos, fechaNacimiento, idUbicacion, idParentesco, idTelefono, idCorreo, idInstrumento });
            dgvNominaFIAN.Dock = DockStyle.Fill;
            dgvNominaFIAN.EnableHeadersVisualStyles = false;
            dgvNominaFIAN.GridColor = Color.FromArgb(221, 84, 9);
            dgvNominaFIAN.Location = new Point(87, 4);
            dgvNominaFIAN.Margin = new Padding(4, 4, 4, 4);
            dgvNominaFIAN.Name = "dgvNominaFIAN";
            dgvNominaFIAN.ReadOnly = true;
            dgvNominaFIAN.RowHeadersWidth = 51;
            dgvNominaFIAN.RowTemplate.Height = 30;
            dgvNominaFIAN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNominaFIAN.Size = new Size(660, 217);
            dgvNominaFIAN.TabIndex = 0;
            // 
            // pnlInformacion
            // 
            pnlInformacion.Controls.Add(lblInformacion);
            pnlInformacion.Controls.Add(lblAlumnosTotal);
            pnlInformacion.Dock = DockStyle.Fill;
            pnlInformacion.Location = new Point(87, 4);
            pnlInformacion.Margin = new Padding(4);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(660, 82);
            pnlInformacion.TabIndex = 0;
            // 
            // lblAlumnosTotal
            // 
            lblAlumnosTotal.AutoSize = true;
            lblAlumnosTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlumnosTotal.Location = new Point(4, 26);
            lblAlumnosTotal.Margin = new Padding(4, 0, 4, 0);
            lblAlumnosTotal.Name = "lblAlumnosTotal";
            lblAlumnosTotal.Size = new Size(160, 30);
            lblAlumnosTotal.TabIndex = 5;
            lblAlumnosTotal.Text = "Alumnos Total";
            // 
            // lblInformacion
            // 
            lblInformacion.AutoSize = true;
            lblInformacion.Location = new Point(4, 58);
            lblInformacion.Margin = new Padding(4, 0, 4, 0);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(457, 50);
            lblInformacion.TabIndex = 4;
            lblInformacion.Text = "Solo se muestran los datos puntuales de los Estudiantes\r\n\r\n";
            // 
            // tlpInformacion
            // 
            tlpInformacion.ColumnCount = 3;
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpInformacion.Controls.Add(pnlInformacion, 1, 0);
            tlpInformacion.Dock = DockStyle.Top;
            tlpInformacion.Location = new Point(0, 88);
            tlpInformacion.Margin = new Padding(4);
            tlpInformacion.Name = "tlpInformacion";
            tlpInformacion.RowCount = 1;
            tlpInformacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInformacion.Size = new Size(835, 90);
            tlpInformacion.TabIndex = 12;
            // 
            // idEstudiantes
            // 
            idEstudiantes.HeaderText = "Estudiantes";
            idEstudiantes.MinimumWidth = 6;
            idEstudiantes.Name = "idEstudiantes";
            idEstudiantes.ReadOnly = true;
            idEstudiantes.Visible = false;
            // 
            // cedulado
            // 
            cedulado.HeaderText = "Cedula";
            cedulado.MinimumWidth = 6;
            cedulado.Name = "cedulado";
            cedulado.ReadOnly = true;
            cedulado.DataPropertyName = "CeduladoTexto";
            // 
            // cedula
            // 
            cedula.HeaderText = "Nro Doc.";
            cedula.MinimumWidth = 6;
            cedula.Name = "cedula";
            cedula.ReadOnly = true;
            cedula.DataPropertyName = "CedulaMostrar";
            // 
            // Nombres
            // 
            Nombres.HeaderText = "Nombres";
            Nombres.MinimumWidth = 6;
            Nombres.Name = "Nombres";
            Nombres.ReadOnly = true;
            Nombres.DataPropertyName = "Nombres";
            // 
            // Apellidos
            // 
            Apellidos.HeaderText = "Apellidos";
            Apellidos.MinimumWidth = 6;
            Apellidos.Name = "Apellidos";
            Apellidos.ReadOnly = true;
            Apellidos.DataPropertyName = "Apellidos";
            // 
            // fechaNacimiento
            // 
            fechaNacimiento.HeaderText = "Fecha de Nacimiento";
            fechaNacimiento.MinimumWidth = 6;
            fechaNacimiento.Name = "fechaNacimiento";
            fechaNacimiento.ReadOnly = true;
            fechaNacimiento.DataPropertyName = "FechaNacimiento";
            // 
            // idUbicacion
            // 
            idUbicacion.HeaderText = "Ubicacion";
            idUbicacion.MinimumWidth = 8;
            idUbicacion.Name = "idUbicacion";
            idUbicacion.ReadOnly = true;
            idUbicacion.DataPropertyName = "Direccion";
            // 
            // idParentesco
            // 
            idParentesco.HeaderText = "Parentesco";
            idParentesco.MinimumWidth = 8;
            idParentesco.Name = "idParentesco";
            idParentesco.ReadOnly = true;
            idParentesco.DataPropertyName = "Parentesco";
            // 
            // idTelefono
            // 
            idTelefono.HeaderText = "Teléfono";
            idTelefono.MinimumWidth = 6;
            idTelefono.Name = "idTelefono";
            idTelefono.ReadOnly = true;
            idTelefono.DataPropertyName = "Telefono";
            // 
            // idCorreo
            // 
            idCorreo.HeaderText = "Correo";
            idCorreo.MinimumWidth = 6;
            idCorreo.Name = "idCorreo";
            idCorreo.ReadOnly = true;
            idCorreo.DataPropertyName = "Correo";
            // 
            // idInstrumento
            // 
            idInstrumento.HeaderText = "Instrumentos";
            idInstrumento.MinimumWidth = 6;
            idInstrumento.Name = "idInstrumento";
            idInstrumento.ReadOnly = true;
            idInstrumento.DataPropertyName = "InstrumentoNombre";
            // 
            // pnlInferior
            // 
            pnlInferior.Controls.Add(btnEliminar);
            pnlInferior.Controls.Add(btnEditar);
            pnlInferior.Controls.Add(btnAgregar);
            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Location = new Point(0, 441);
            pnlInferior.Margin = new Padding(4);
            pnlInferior.Name = "pnlInferior";
            pnlInferior.Size = new Size(835, 100);
            pnlInferior.TabIndex = 18;
            // 
            // btnEliminar
            // 
            btnEliminar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Location = new Point(596, 34);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.OverrideDefault.Back.Color1 = Color.Maroon;
            btnEliminar.OverrideDefault.Back.Color2 = Color.Maroon;
            btnEliminar.OverrideFocus.Back.Color1 = Color.Maroon;
            btnEliminar.OverrideFocus.Back.Color2 = Color.Maroon;
            btnEliminar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnEliminar.Size = new Size(151, 44);
            btnEliminar.StateCommon.Back.Color1 = Color.Maroon;
            btnEliminar.StateCommon.Back.Color2 = Color.Maroon;
            btnEliminar.StateTracking.Back.Color1 = Color.Maroon;
            btnEliminar.StateTracking.Back.Color2 = Color.Maroon;
            btnEliminar.StatePressed.Back.Color1 = Color.FromArgb(160, 0, 0);
            btnEliminar.StatePressed.Back.Color2 = Color.FromArgb(160, 0, 0);
            btnEliminar.StateCommon.Border.Rounding = 10F;
            btnEliminar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnEliminar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.TabIndex = 7;
            btnEliminar.Values.DropDownArrowColor = Color.Empty;
            btnEliminar.Values.Text = "Eliminar";
            // 
            // btnEditar
            // 
            btnEditar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Location = new Point(419, 34);
            btnEditar.Name = "btnEditar";
            btnEditar.OverrideDefault.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEditar.OverrideDefault.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEditar.OverrideFocus.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEditar.OverrideFocus.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEditar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnEditar.Size = new Size(151, 44);
            btnEditar.StateCommon.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEditar.StateCommon.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEditar.StateTracking.Back.Color1 = Color.FromArgb(247, 87, 3);
            btnEditar.StateTracking.Back.Color2 = Color.FromArgb(247, 87, 3);
            btnEditar.StatePressed.Back.Color1 = Color.FromArgb(255, 110, 30);
            btnEditar.StatePressed.Back.Color2 = Color.FromArgb(255, 110, 30);
            btnEditar.StateCommon.Border.Rounding = 10F;
            btnEditar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnEditar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.TabIndex = 6;
            btnEditar.Values.DropDownArrowColor = Color.Empty;
            btnEditar.Values.Text = "Editar";
            // 
            // btnAgregar
            // 
            btnAgregar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Location = new Point(240, 34);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.OverrideDefault.Back.Color1 = Color.Green;
            btnAgregar.OverrideDefault.Back.Color2 = Color.Green;
            btnAgregar.OverrideFocus.Back.Color1 = Color.Green;
            btnAgregar.OverrideFocus.Back.Color2 = Color.Green;
            btnAgregar.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            btnAgregar.Size = new Size(151, 44);
            btnAgregar.StateCommon.Back.Color1 = Color.Green;
            btnAgregar.StateCommon.Back.Color2 = Color.Green;
            btnAgregar.StateTracking.Back.Color1 = Color.Green;
            btnAgregar.StateTracking.Back.Color2 = Color.Green;
            btnAgregar.StatePressed.Back.Color1 = Color.FromArgb(0, 160, 0);
            btnAgregar.StatePressed.Back.Color2 = Color.FromArgb(0, 160, 0);
            btnAgregar.StateCommon.Border.Rounding = 10F;
            btnAgregar.StateCommon.Content.ShortText.Color1 = Color.White;
            btnAgregar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.TabIndex = 5;
            btnAgregar.Values.DropDownArrowColor = Color.Empty;
            btnAgregar.Values.Text = "Agregar";
            // 
            // Alumnos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlInferior);
            Controls.Add(tlpDatos);
            Controls.Add(tlpBuscar);
            Controls.Add(pnlSeparacion2);
            Controls.Add(tlpInformacion);
            Controls.Add(pnlSeparacion);
            Controls.Add(pnlSuperior);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Alumnos";
            Size = new Size(835, 541);
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            tlpBuscar.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            tlpDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNominaFIAN).EndInit();
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
            tlpInformacion.ResumeLayout(false);
            pnlInferior.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Label lblTitulo;
        private Panel pnlSeparacion;
        private Panel pnlSeparacion2;
        private TableLayoutPanel tlpBuscar;
        private Panel pnlBuscar;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private TableLayoutPanel tlpDatos;
        private DataGridView dgvNominaFIAN;
        private Panel pnlInformacion;
        private Label lblInformacion;
        private Label lblAlumnosTotal;
        private TableLayoutPanel tlpInformacion;
        private DataGridViewTextBoxColumn idEstudiantes;
        private DataGridViewTextBoxColumn cedulado;
        private DataGridViewTextBoxColumn cedula;
        private DataGridViewTextBoxColumn Nombres;
        private DataGridViewTextBoxColumn Apellidos;
        private DataGridViewTextBoxColumn fechaNacimiento;
        private DataGridViewTextBoxColumn idUbicacion;
        private DataGridViewTextBoxColumn idParentesco;
        private DataGridViewTextBoxColumn idTelefono;
        private DataGridViewTextBoxColumn idCorreo;
        private DataGridViewTextBoxColumn idInstrumento;
        private Panel pnlInferior;
        private Krypton.Toolkit.KryptonButton btnEliminar;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnAgregar;
    }
}
