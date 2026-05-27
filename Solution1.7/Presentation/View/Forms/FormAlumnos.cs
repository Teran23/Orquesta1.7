using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Entities;

namespace Presentation.View.Forms
{
    public partial class FormAlumnos : Form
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
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        // ── Constructor para AGREGAR ──────────────────────────────
        public FormAlumnos()
        {
            InitializeComponent();
            _modoEdicion = false;
            ConfigurarCampos();
            Eventos();
        }

        // ── Constructor para EDITAR (precarga los datos del alumno) ─
        public FormAlumnos(Alumno alumno) : this()
        {
            _modoEdicion = true;
            lblTitulo.Text = "Editar Estudiante";

            // Cédula
            if (alumno.Cedula.Length > 1)
            {
                string prefijo = alumno.Cedula[..1];
                if (cmbTipoDocumento.Items.Contains(prefijo))
                    cmbTipoDocumento.SelectedItem = prefijo;
            }
            txtCedula.Text = alumno.Cedula.Length > 2 ? alumno.Cedula[2..] : alumno.Cedula;

            txtNombres.Text   = alumno.Nombres;
            txtApellidos.Text = alumno.Apellidos;
            cmbGenero.SelectedItem   = alumno.Genero;
            dtpFecha.Value = alumno.FechaNacimiento > DateTime.MinValue
                ? alumno.FechaNacimiento : DateTime.Now;

            // Dirección
            txtUbicacion.Text  = alumno.Direccion;
            txtTelefonos.Text  = alumno.Telefono;
            txtCorreo.Text     = alumno.Correo;

            // ── Parentesco: setear cmbCedulado PRIMERO para que el evento
            //    SelectedIndexChanged habilite/deshabilite los campos correctamente,
            //    y LUEGO cargar los datos del representante (sin ser borrados).
            cmbCedulado.SelectedItem = alumno.Cedulado ? "Sí" : "No";

            if (!alumno.Cedulado)
            {
                // Solo cargar datos del representante si el alumno NO está cedulado
                txtFecha.Text        = alumno.CedulaRepresentante;   // Cédula Rep
                txtNombresRep.Text   = alumno.NombresRepresentante;
                txtApellidosRep.Text = alumno.ApellidosRepresentante;

                if (!string.IsNullOrEmpty(alumno.Parentesco) &&
                    cmbParentesco.Items.Contains(alumno.Parentesco))
                    cmbParentesco.SelectedItem = alumno.Parentesco;
            }

            // Instrumento por ID
            if (alumno.IdInstrumento.HasValue)
            {
                foreach (dynamic item in cmbInstrumento.Items)
                {
                    if (item.Value == alumno.IdInstrumento.Value)
                    {
                        cmbInstrumento.SelectedItem = item;
                        break;
                    }
                }
            }

            // Bloquear cédula (clave primaria)
            cmbCedulado.Enabled      = false;
            cmbTipoDocumento.Enabled = false;
            txtCedula.Enabled        = false;
        }

        // ── Configuración inicial de los campos ───────────────────
        private void ConfigurarCampos()
        {
            cmbCedulado.SelectedIndex  = 0;   // Sí por defecto
            cmbTipoDocumento.SelectedIndex = 0;
            cmbGenero.SelectedIndex    = 0;
            cmbParentesco.SelectedIndex = 0;  // Padre por defecto

            // Estado inicial: Sí = cedulado → bloquear campos del representante
            cmbParentesco.Enabled   = false;
            txtFecha.Enabled        = false;
            txtNombresRep.Enabled   = false;
            txtApellidosRep.Enabled = false;

            // Casing automático
            txtNombres.CharacterCasing    = CharacterCasing.Upper;
            txtApellidos.CharacterCasing  = CharacterCasing.Upper;
            txtNombresRep.CharacterCasing = CharacterCasing.Upper;
            txtApellidosRep.CharacterCasing = CharacterCasing.Upper;
            txtCorreo.CharacterCasing     = CharacterCasing.Lower;
        }

        // ── Suscripción de eventos ────────────────────────────────
        private void Eventos()
        {
            btnGuardar.Click  += (s, e) => GuardarClick?.Invoke(this, EventArgs.Empty);
            btnCancelar.Click += (s, e) => LimpiarCampos();
            btnCerrar.Click   += (s, e) => this.Close();

            pnlSuperior.MouseDown += (s, e) => MoverFormulario();

            // Habilitar/deshabilitar cédula según si el alumno está cedulado
            cmbCedulado.SelectedIndexChanged += (s, e) =>
            {
                bool cedulado = cmbCedulado.SelectedItem?.ToString() == "Sí";
                txtCedula.Enabled        = cedulado;
                cmbTipoDocumento.Enabled = cedulado;
                
                // Si es cedulado, bloquear campos del representante y borrarlos. Si no lo es, habilitarlos.
                cmbParentesco.Enabled   = !cedulado;
                txtFecha.Enabled        = !cedulado;
                txtNombresRep.Enabled   = !cedulado;
                txtApellidosRep.Enabled = !cedulado;
                
                if (cedulado)
                {
                    txtFecha.Clear();
                    txtNombresRep.Clear();
                    txtApellidosRep.Clear();
                    cmbParentesco.SelectedIndex = 0;
                }
                else
                {
                    txtCedula.Clear();
                    cmbTipoDocumento.SelectedIndex = 0;
                }
            };

            // Validaciones de entrada
            txtNombres.KeyPress       += SoloLetrasYEspacio_KeyPress;
            txtApellidos.KeyPress     += SoloLetrasYEspacio_KeyPress;
            txtNombresRep.KeyPress    += SoloLetrasYEspacio_KeyPress;
            txtApellidosRep.KeyPress  += SoloLetrasYEspacio_KeyPress;
            txtTelefonos.KeyPress     += SoloNumeros_KeyPress;
            txtFecha.KeyPress         += SoloNumeros_KeyPress; // Cédula representante
        }

        private void SoloLetrasYEspacio_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void SoloNumeros_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        public void MoverFormulario()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        // ── LimpiarCampos ─────────────────────────────────────────
        public void LimpiarCampos()
        {
            cmbCedulado.SelectedIndex      = 0;
            cmbTipoDocumento.SelectedIndex = 0;
            cmbGenero.SelectedIndex        = 0;
            cmbParentesco.SelectedIndex    = 0;
            cmbInstrumento.SelectedIndex   = -1;

            txtCedula.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtUbicacion.Clear();
            txtFecha.Clear();
            txtNombresRep.Clear();
            txtApellidosRep.Clear();
            txtTelefonos.Clear();
            txtCorreo.Clear();

            dtpFecha.Value = DateTime.Now;
        }

        // ══════════════════════════════════════════════════════════
        //  Propiedades que implementan IAlumnosView
        // ══════════════════════════════════════════════════════════

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsCedulado => cmbCedulado.SelectedItem?.ToString() == "Sí";

        /// <summary>Cédula completa: Tipo + "-" + Número (ej. V-12345678)</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CedulaAlumno
        {
            get => IsCedulado
                ? $"{cmbTipoDocumento.SelectedItem?.ToString()}-{txtCedula.Text.Trim()}"
                : "";
            set { /* solo lectura en binding */ }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NombresAlumno
        {
            get => txtNombres.Text.Trim().ToUpper();
            set => txtNombres.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ApellidosAlumno
        {
            get => txtApellidos.Text.Trim().ToUpper();
            set => txtApellidos.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string GeneroAlumno
        {
            get => cmbGenero.SelectedItem?.ToString() ?? "";
            set { if (cmbGenero.Items.Contains(value)) cmbGenero.SelectedItem = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FechaNacimiento => dtpFecha.Value.ToString("yyyy-MM-dd");

        // ── Dirección ─────────────────────────────────────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DireccionAlumno
        {
            get => txtUbicacion.Text.Trim();
            set => txtUbicacion.Text = value;
        }

        // ── Parentesco ────────────────────────────────────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ParentescoRepresentante
        {
            get => cmbParentesco.SelectedItem?.ToString() ?? "Padre";
            set { if (cmbParentesco.Items.Contains(value)) cmbParentesco.SelectedItem = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CedulaRepresentante
        {
            get => new string(txtFecha.Text.Trim().Where(char.IsDigit).ToArray());
            set => txtFecha.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NombresRepresentante
        {
            get => txtNombresRep.Text.Trim().ToUpper();
            set => txtNombresRep.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ApellidosRepresentante
        {
            get => txtApellidosRep.Text.Trim().ToUpper();
            set => txtApellidosRep.Text = value;
        }

        // ── Teléfono ──────────────────────────────────────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TelefonoAlumno
        {
            get => new string(txtTelefonos.Text.Trim().Where(char.IsDigit).ToArray());
            set => txtTelefonos.Text = value;
        }

        // ── Correo ────────────────────────────────────────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CorreoAlumno
        {
            get => txtCorreo.Text.Trim().ToLower();
            set => txtCorreo.Text = value;
        }

        // ── Instrumento — devuelve el ID seleccionado ─────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdInstrumentoSeleccionado
        {
            get
            {
                if (cmbInstrumento.SelectedItem is null) return 0;
                dynamic item = cmbInstrumento.SelectedItem;
                return (int)item.Value;
            }
            set
            {
                foreach (dynamic item in cmbInstrumento.Items)
                {
                    if ((int)item.Value == value)
                    {
                        cmbInstrumento.SelectedItem = item;
                        return;
                    }
                }
                cmbInstrumento.SelectedIndex = -1;
            }
        }

        // ── Filtro cátedra ─────────────────────────────────────────────
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FiltroCatedra
        {
            get => "";
            set { }
        }

        // ── Modo de edición ───────────────────────────────────────
        public bool EsModoEdicion => _modoEdicion;

        // ── Evento de guardar ────────────────────────────────────
        public event EventHandler? GuardarClick;

        // ── MostrarMensaje ────────────────────────────────────────
        public void MostrarMensaje(string mensaje, bool exito)
        {
            MessageBoxIcon icono = exito ? MessageBoxIcon.Information : MessageBoxIcon.Error;
            MessageBox.Show(mensaje, exito ? "Éxito" : "Error", MessageBoxButtons.OK, icono);
        }

        // ── Métodos vacíos requeridos por el Designer ─────────────
        private void tlpDatos_Paint(object sender, PaintEventArgs e) { }
        private void lblCorreo_Click(object sender, EventArgs e)     { }
        private void lblFecha_Click(object sender, EventArgs e)      { }
        private void txtFecha_TextChanged(object sender, EventArgs e){ }
        private void txtCargo_TextChanged(object sender, EventArgs e){ }
        private void lblMatricula_Click(object sender, EventArgs e)  { }
        private void textBox3_TextChanged(object sender, EventArgs e){ }
    }
}
