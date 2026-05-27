using System.Drawing;
using System.Windows.Forms;

namespace Presentation.View.UserControls
{
    partial class FrmInstrumentos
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

        #region Código generado por el Diseñador de componentes

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            pnlSeparacion = new Panel();
            pnlSeparacion2 = new Panel();
            tlpBuscar = new TableLayoutPanel();
            pnlBuscar = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            tlpDatos = new TableLayoutPanel();
            dgvInstrumentos = new DataGridView();
            
            // Columnas del Grid
            idInstrumentoEstudia = new DataGridViewTextBoxColumn();
            idInstrumento = new DataGridViewTextBoxColumn();
            nombreInstrumento = new DataGridViewTextBoxColumn();
            marca = new DataGridViewTextBoxColumn();
            serial = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            prestadoAMusico = new DataGridViewTextBoxColumn();
            
            tlpInformacion = new TableLayoutPanel();
            pnlInformacion = new Panel();
            flpTotales = new FlowLayoutPanel();
            lblDescripcion = new Label();
            lblTituloSeccion = new Label();
            pnlInferior = new Panel();
            btnEliminar = new Krypton.Toolkit.KryptonButton();
            btnEditar = new Krypton.Toolkit.KryptonButton();
            btnAgregar = new Krypton.Toolkit.KryptonButton();
            
            pnlSuperior.SuspendLayout();
            tlpBuscar.SuspendLayout();
            pnlBuscar.SuspendLayout();
            tlpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).BeginInit();
            tlpInformacion.SuspendLayout();
            pnlInformacion.SuspendLayout();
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
            pnlSuperior.Margin = new Padding(4);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(835, 50);
            pnlSuperior.TabIndex = 0;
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
            lblTitulo.Size = new Size(185, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "INSTRUMENTOS";
            // 
            // pnlSeparacion
            // 
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(0, 50);
            pnlSeparacion.Margin = new Padding(4);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(835, 20);
            pnlSeparacion.TabIndex = 1;
            // 
            // pnlSeparacion2
            // 
            pnlSeparacion2.Dock = DockStyle.Top;
            pnlSeparacion2.Location = new Point(0, 190);
            pnlSeparacion2.Margin = new Padding(4);
            pnlSeparacion2.Name = "pnlSeparacion2";
            pnlSeparacion2.Size = new Size(835, 20);
            pnlSeparacion2.TabIndex = 3;
            // 
            // tlpBuscar
            // 
            tlpBuscar.ColumnCount = 3;
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpBuscar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpBuscar.Controls.Add(pnlBuscar, 1, 0);
            tlpBuscar.Dock = DockStyle.Top;
            tlpBuscar.Location = new Point(0, 210);
            tlpBuscar.Margin = new Padding(4);
            tlpBuscar.Name = "tlpBuscar";
            tlpBuscar.RowCount = 1;
            tlpBuscar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBuscar.Size = new Size(835, 60);
            tlpBuscar.TabIndex = 4;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(lblBuscar);
            pnlBuscar.Controls.Add(txtBuscar);
            pnlBuscar.Dock = DockStyle.Fill;
            pnlBuscar.Location = new Point(87, 4);
            pnlBuscar.Margin = new Padding(4);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(660, 52);
            pnlBuscar.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.Anchor = AnchorStyles.Right;
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(410, 15);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(67, 25);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Right;
            txtBuscar.Location = new Point(485, 12);
            txtBuscar.Margin = new Padding(4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(170, 31);
            txtBuscar.TabIndex = 1;
            // 
            // tlpDatos
            // 
            tlpDatos.ColumnCount = 3;
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpDatos.Controls.Add(dgvInstrumentos, 1, 0);
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Location = new Point(0, 270);
            tlpDatos.Margin = new Padding(4);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.RowCount = 1;
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDatos.Size = new Size(835, 230);
            tlpDatos.TabIndex = 5;
            // 
            // dgvInstrumentos
            // 
            dgvInstrumentos.AllowUserToAddRows = false;
            dgvInstrumentos.AllowUserToDeleteRows = false;
            dgvInstrumentos.RowHeadersVisible = false;
            dgvInstrumentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInstrumentos.BackgroundColor = Color.White;
            dgvInstrumentos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInstrumentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInstrumentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstrumentos.Columns.AddRange(new DataGridViewColumn[] { idInstrumentoEstudia, idInstrumento, nombreInstrumento, marca, serial, estado, prestadoAMusico });
            dgvInstrumentos.Dock = DockStyle.Fill;
            dgvInstrumentos.EnableHeadersVisualStyles = false;
            dgvInstrumentos.GridColor = Color.FromArgb(221, 84, 9);
            dgvInstrumentos.Location = new Point(87, 4);
            dgvInstrumentos.Margin = new Padding(4);
            dgvInstrumentos.Name = "dgvInstrumentos";
            dgvInstrumentos.ReadOnly = true;
            dgvInstrumentos.RowHeadersWidth = 51;
            dgvInstrumentos.RowTemplate.Height = 30;
            dgvInstrumentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInstrumentos.Size = new Size(660, 222);
            dgvInstrumentos.TabIndex = 0;
            // 
            // idInstrumentoEstudia
            // 
            idInstrumentoEstudia.HeaderText = "ID Estudia";
            idInstrumentoEstudia.MinimumWidth = 6;
            idInstrumentoEstudia.Name = "idInstrumentoEstudia";
            idInstrumentoEstudia.ReadOnly = true;
            idInstrumentoEstudia.Visible = false;
            idInstrumentoEstudia.DataPropertyName = "IdInstrumentoEstudia";
            // 
            // idInstrumento
            // 
            idInstrumento.HeaderText = "ID Tipo";
            idInstrumento.MinimumWidth = 6;
            idInstrumento.Name = "idInstrumento";
            idInstrumento.ReadOnly = true;
            idInstrumento.Visible = false;
            idInstrumento.DataPropertyName = "IdInstrumento";
            // 
            // nombreInstrumento
            // 
            nombreInstrumento.HeaderText = "Instrumento";
            nombreInstrumento.MinimumWidth = 6;
            nombreInstrumento.Name = "nombreInstrumento";
            nombreInstrumento.ReadOnly = true;
            nombreInstrumento.DataPropertyName = "NombreInstrumento";
            // 
            // marca
            // 
            marca.HeaderText = "Marca";
            marca.MinimumWidth = 6;
            marca.Name = "marca";
            marca.ReadOnly = true;
            marca.DataPropertyName = "Marca";
            // 
            // serial
            // 
            serial.HeaderText = "Serial";
            serial.MinimumWidth = 6;
            serial.Name = "serial";
            serial.ReadOnly = true;
            serial.DataPropertyName = "SerialInstrumento";
            // 
            // estado
            // 
            estado.HeaderText = "Estado";
            estado.MinimumWidth = 6;
            estado.Name = "estado";
            estado.ReadOnly = true;
            estado.DataPropertyName = "Estado";
            // 
            // prestadoAMusico
            // 
            prestadoAMusico.HeaderText = "Prestado A";
            prestadoAMusico.MinimumWidth = 6;
            prestadoAMusico.Name = "prestadoAMusico";
            prestadoAMusico.ReadOnly = true;
            prestadoAMusico.DataPropertyName = "PrestadoAMusico";
            // 
            // tlpInformacion
            // 
            tlpInformacion.ColumnCount = 3;
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpInformacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpInformacion.Controls.Add(pnlInformacion, 1, 0);
            tlpInformacion.Dock = DockStyle.Top;
            tlpInformacion.Location = new Point(0, 70);
            tlpInformacion.Margin = new Padding(4);
            tlpInformacion.Name = "tlpInformacion";
            tlpInformacion.RowCount = 1;
            tlpInformacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInformacion.Size = new Size(835, 120);
            tlpInformacion.TabIndex = 2;
            // 
            // pnlInformacion
            // 
            pnlInformacion.Controls.Add(flpTotales);
            pnlInformacion.Controls.Add(lblDescripcion);
            pnlInformacion.Controls.Add(lblTituloSeccion);
            pnlInformacion.Dock = DockStyle.Fill;
            pnlInformacion.Location = new Point(87, 4);
            pnlInformacion.Margin = new Padding(4);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(660, 112);
            pnlInformacion.TabIndex = 0;
            // 
            // flpTotales
            // 
            flpTotales.AutoScroll = true;
            flpTotales.Dock = DockStyle.Bottom;
            flpTotales.Location = new Point(0, 57);
            flpTotales.Margin = new Padding(4);
            flpTotales.Name = "flpTotales";
            flpTotales.Size = new Size(660, 55);
            flpTotales.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(4, 30);
            lblDescripcion.Margin = new Padding(4, 0, 4, 0);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(544, 25);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Solo se muestran los datos puntuales de los Instrumentos registrados en el Inventario";
            // 
            // lblTituloSeccion
            // 
            lblTituloSeccion.AutoSize = true;
            lblTituloSeccion.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloSeccion.Location = new Point(4, 0);
            lblTituloSeccion.Margin = new Padding(4, 0, 4, 0);
            lblTituloSeccion.Name = "lblTituloSeccion";
            lblTituloSeccion.Size = new Size(150, 30);
            lblTituloSeccion.TabIndex = 0;
            lblTituloSeccion.Text = "Instrumentos";
            // 
            // pnlInferior
            // 
            pnlInferior.Controls.Add(btnEliminar);
            pnlInferior.Controls.Add(btnEditar);
            pnlInferior.Controls.Add(btnAgregar);
            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Location = new Point(0, 500);
            pnlInferior.Margin = new Padding(4);
            pnlInferior.Name = "pnlInferior";
            pnlInferior.Size = new Size(835, 100);
            pnlInferior.TabIndex = 6;
            // 
            // 
            // btnEliminar
            // 
            btnEliminar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Location = new Point(420, 28);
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
            btnEliminar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnEliminar.TabIndex = 3;
            btnEliminar.Values.Text = "Eliminar";
            // 
            // btnEditar
            // 
            btnEditar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Location = new Point(250, 28);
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
            btnEditar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnEditar.TabIndex = 2;
            btnEditar.Values.Text = "Editar";
            // 
            // btnAgregar
            // 
            btnAgregar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Location = new Point(80, 28);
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
            btnAgregar.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnAgregar.TabIndex = 1;
            btnAgregar.Values.Text = "Agregar";
            // 
            // FrmInstrumentos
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
            Margin = new Padding(4);
            Name = "FrmInstrumentos";
            Size = new Size(835, 600);
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            tlpBuscar.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            tlpDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInstrumentos).EndInit();
            tlpInformacion.ResumeLayout(false);
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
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
        private DataGridView dgvInstrumentos;
        private TableLayoutPanel tlpInformacion;
        private Panel pnlInformacion;
        private FlowLayoutPanel flpTotales;
        private Label lblDescripcion;
        private Label lblTituloSeccion;
        private Panel pnlInferior;
        private Krypton.Toolkit.KryptonButton btnEliminar;
        private Krypton.Toolkit.KryptonButton btnEditar;
        private Krypton.Toolkit.KryptonButton btnAgregar;

        private DataGridViewTextBoxColumn idInstrumentoEstudia;
        private DataGridViewTextBoxColumn idInstrumento;
        private DataGridViewTextBoxColumn nombreInstrumento;
        private DataGridViewTextBoxColumn marca;
        private DataGridViewTextBoxColumn serial;
        private DataGridViewTextBoxColumn estado;
        private DataGridViewTextBoxColumn prestadoAMusico;
    }
}
