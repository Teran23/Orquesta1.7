using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentation.View.Forms
{
    partial class FrmMantenimientoInstrumento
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAlumnos)); // Reutilizamos recursos de alumnos para consistencia

            pnlSuperior = new Panel();
            btnCerrar = new Button();
            lblTitulo = new Label();
            pnlSeparacion = new Panel();
            pnlIzquierdo = new Panel();
            pnlDerecho = new Panel();
            tlpDatos = new TableLayoutPanel();
            
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            
            lblMarca = new Label();
            txtMarca = new TextBox();
            
            lblSerial = new Label();
            txtSerial = new TextBox();
            
            lblEstado = new Label();
            cmbEstado = new ComboBox();

            btnGuardar = new Krypton.Toolkit.KryptonButton();
            btnCancelar = new Krypton.Toolkit.KryptonButton();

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
            pnlSuperior.Size = new Size(500, 40);
            pnlSuperior.TabIndex = 0;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(17, 12, 16);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            // Intentamos cargar la imagen de cierre del recurso de la app, si falla usamos texto "X"
            try
            {
                btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            }
            catch
            {
                btnCerrar.Text = "X";
                btnCerrar.ForeColor = Color.White;
                btnCerrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            }
            btnCerrar.Location = new Point(466, 0);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(34, 40);
            btnCerrar.TabIndex = 1;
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
            lblTitulo.Size = new Size(190, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Nuevo Instrumento";
            // 
            // pnlSeparacion
            // 
            pnlSeparacion.Dock = DockStyle.Top;
            pnlSeparacion.Location = new Point(0, 40);
            pnlSeparacion.Name = "pnlSeparacion";
            pnlSeparacion.Size = new Size(500, 20);
            pnlSeparacion.TabIndex = 1;
            // 
            // pnlIzquierdo
            // 
            pnlIzquierdo.Dock = DockStyle.Left;
            pnlIzquierdo.Location = new Point(0, 60);
            pnlIzquierdo.Name = "pnlIzquierdo";
            pnlIzquierdo.Size = new Size(30, 260);
            pnlIzquierdo.TabIndex = 2;
            // 
            // pnlDerecho
            // 
            pnlDerecho.Dock = DockStyle.Right;
            pnlDerecho.Location = new Point(470, 60);
            pnlDerecho.Name = "pnlDerecho";
            pnlDerecho.Size = new Size(30, 260);
            pnlDerecho.TabIndex = 3;
            // 
            // tlpDatos
            // 
            tlpDatos.ColumnCount = 2;
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpDatos.Controls.Add(lblTipo, 0, 0);
            tlpDatos.Controls.Add(cmbTipo, 1, 0);
            tlpDatos.Controls.Add(lblMarca, 0, 1);
            tlpDatos.Controls.Add(txtMarca, 1, 1);
            tlpDatos.Controls.Add(lblSerial, 0, 2);
            tlpDatos.Controls.Add(txtSerial, 1, 2);
            tlpDatos.Controls.Add(lblEstado, 0, 3);
            tlpDatos.Controls.Add(cmbEstado, 1, 3);
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Location = new Point(30, 60);
            tlpDatos.Name = "tlpDatos";
            tlpDatos.RowCount = 4;
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpDatos.Size = new Size(440, 152);
            tlpDatos.TabIndex = 4;
            // 
            // lblTipo
            // 
            lblTipo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTipo.Dock = DockStyle.Fill;
            lblTipo.Name = "lblTipo";
            lblTipo.Text = "Tipo de Instrumento:";
            lblTipo.TextAlign = ContentAlignment.MiddleLeft;
            lblTipo.Padding = new Padding(4, 0, 0, 0);
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.DisplayMember = "Text";
            cmbTipo.ValueMember = "Value";
            cmbTipo.Items.AddRange(new object[]
            {
                new { Text = "1 - Mandolina",  Value = 1 },
                new { Text = "2 - Bandolina",  Value = 2 },
                new { Text = "3 - Arpa",        Value = 3 },
                new { Text = "4 - Cuatro",      Value = 4 },
                new { Text = "5 - Maracas",     Value = 5 },
                new { Text = "6 - Contrabajo",  Value = 6 },
            });
            cmbTipo.Dock = DockStyle.Fill;
            cmbTipo.Name = "cmbTipo";
            cmbTipo.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMarca.Dock = DockStyle.Fill;
            lblMarca.Name = "lblMarca";
            lblMarca.Text = "Marca:";
            lblMarca.TextAlign = ContentAlignment.MiddleLeft;
            lblMarca.Padding = new Padding(4, 0, 0, 0);
            // 
            // txtMarca
            // 
            txtMarca.Dock = DockStyle.Fill;
            txtMarca.MaxLength = 100;
            txtMarca.Name = "txtMarca";
            txtMarca.TabIndex = 1;
            // 
            // lblSerial
            // 
            lblSerial.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSerial.Dock = DockStyle.Fill;
            lblSerial.Name = "lblSerial";
            lblSerial.Text = "Serial:";
            lblSerial.TextAlign = ContentAlignment.MiddleLeft;
            lblSerial.Padding = new Padding(4, 0, 0, 0);
            // 
            // txtSerial
            // 
            txtSerial.Dock = DockStyle.Fill;
            txtSerial.MaxLength = 100;
            txtSerial.Name = "txtSerial";
            txtSerial.TabIndex = 2;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Estado:";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Padding = new Padding(4, 0, 0, 0);
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[]
            {
                "Disponible",
                "Prestado",
                "En reparación",
                "Dado de baja"
            });
            cmbEstado.Dock = DockStyle.Fill;
            cmbEstado.Name = "cmbEstado";
            cmbEstado.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Location = new Point(80, 240);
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
            btnGuardar.TabIndex = 5;
            btnGuardar.Values.Text = "Guardar";
            // 
            // btnCancelar
            // 
            btnCancelar.ButtonStyle = Krypton.Toolkit.ButtonStyle.Custom1;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Location = new Point(290, 240);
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
            btnCancelar.TabIndex = 6;
            btnCancelar.Values.Text = "Cancelar";
            // 
            // FrmMantenimientoInstrumento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(500, 300);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(tlpDatos);
            Controls.Add(pnlDerecho);
            Controls.Add(pnlIzquierdo);
            Controls.Add(pnlSeparacion);
            Controls.Add(pnlSuperior);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmMantenimientoInstrumento";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmMantenimientoInstrumento";

            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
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
        
        private Label lblTipo;
        private ComboBox cmbTipo;
        
        private Label lblMarca;
        private TextBox txtMarca;
        
        private Label lblSerial;
        private TextBox txtSerial;
        
        private Label lblEstado;
        private ComboBox cmbEstado;

        private Krypton.Toolkit.KryptonButton btnGuardar;
        private Krypton.Toolkit.KryptonButton btnCancelar;
    }
}
