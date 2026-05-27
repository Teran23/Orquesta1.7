using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Entities;

namespace Presentation.View.Forms
{
    public partial class FrmMantenimientoInstrumento : Form
    {
        [DllImport("user32.dll")]
        private static extern int ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private readonly bool _modoEdicion;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // Double buffering para prevenir parpadeo en renderizado
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        // Evento para notificar al presentador/vista padre que guarde los cambios
        public event EventHandler? GuardarClick;

        // ── Constructor para AGREGAR ──────────────────────────────
        public FrmMantenimientoInstrumento()
        {
            InitializeComponent();
            _modoEdicion = false;
            ConfigurarCampos();
            AsociarEventos();
        }

        // ── Constructor para EDITAR ───────────────────────────────
        public FrmMantenimientoInstrumento(InstrumentoEstudia instrumento) : this()
        {
            _modoEdicion = true;
            lblTitulo.Text = "Editar Instrumento";

            // Cargar marca y serial
            txtMarca.Text = instrumento.Marca;
            txtSerial.Text = instrumento.SerialInstrumento;

            // Seleccionar tipo de instrumento en cmbTipo
            foreach (dynamic item in cmbTipo.Items)
            {
                if ((int)item.Value == instrumento.IdInstrumento)
                {
                    cmbTipo.SelectedItem = item;
                    break;
                }
            }

            // Seleccionar estado
            if (!string.IsNullOrEmpty(instrumento.Estado) && cmbEstado.Items.Contains(instrumento.Estado))
            {
                cmbEstado.SelectedItem = instrumento.Estado;
            }

            // Si es edición y ya está "Dado de baja", podemos limitar el cambio de estado si fuera necesario,
            // pero el presentador se encarga de esa validación específica de negocio.
        }

        private void ConfigurarCampos()
        {
            if (cmbTipo.Items.Count > 0)
                cmbTipo.SelectedIndex = 0;
            
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0; // Disponible por defecto

            txtMarca.CharacterCasing = CharacterCasing.Upper;
            txtSerial.CharacterCasing = CharacterCasing.Upper;
        }

        private void AsociarEventos()
        {
            btnGuardar.Click += (s, e) =>
            {
                if (ValidarCampos())
                {
                    GuardarClick?.Invoke(this, EventArgs.Empty);
                }
            };

            btnCancelar.Click += (s, e) => this.Close();
            btnCerrar.Click += (s, e) => this.Close();

            // Mover el formulario arrastrando desde el panel superior
            pnlSuperior.MouseDown += (s, e) => MoverFormulario();
        }

        private bool ValidarCampos()
        {
            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione un Tipo de Instrumento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Por favor, ingrese la Marca.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMarca.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSerial.Text))
            {
                MessageBox.Show("Por favor, ingrese el Serial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSerial.Focus();
                return false;
            }
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione el Estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void MoverFormulario()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        // ══════════════════════════════════════════════════════════
        //  Propiedades públicas expuestas
        // ══════════════════════════════════════════════════════════
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdInstrumentoSeleccionado
        {
            get
            {
                if (cmbTipo.SelectedItem is null) return 0;
                dynamic item = cmbTipo.SelectedItem;
                return (int)item.Value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MarcaInstrumento
        {
            get => txtMarca.Text.Trim().ToUpper();
            set => txtMarca.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SerialInstrumento
        {
            get => txtSerial.Text.Trim().ToUpper();
            set => txtSerial.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EstadoInstrumento
        {
            get => cmbEstado.SelectedItem?.ToString() ?? "Disponible";
            set
            {
                if (cmbEstado.Items.Contains(value))
                {
                    cmbEstado.SelectedItem = value;
                }
            }
        }
    }
}
