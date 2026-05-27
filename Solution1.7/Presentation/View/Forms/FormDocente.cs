using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Presentation.View.Interfaces;

namespace Presentation.View.Forms
{
    public partial class FormDocente : Form, IFormDocenteView
    {
        [DllImport("user32.dll")]
        private static extern int ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        #region Propiedades

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdDocente { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? IdTelefonos { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? IdCorreos { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? IdUbicacion { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TipoDocumento
        {
            get => cmbTipoDocumento.SelectedItem?.ToString() ?? "";
            set => cmbTipoDocumento.SelectedItem = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NumeroDocumento
        {
            get => txtNumeroDocumento.Text;
            set => txtNumeroDocumento.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Nombres
        {
            get => txtNombres.Text.Trim().ToUpper();
            set => txtNombres.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Apellidos
        {
            get => txtApellidos.Text.Trim().ToUpper();
            set => txtApellidos.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Telefono
        {
            get => new string(txtTelefono.Text.Trim().Where(char.IsDigit).ToArray());
            set => txtTelefono.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Correo
        {
            get => txtCorreo.Text.Trim().ToLower();
            set => txtCorreo.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Ubicacion
        {
            get => txtUbicacion.Text;
            set => txtUbicacion.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Cargo
        {
            get => cmbCargo.SelectedValue?.ToString() ?? "";
            set { if (int.TryParse(value, out int id)) cmbCargo.SelectedValue = id; else cmbCargo.SelectedIndex = -1; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Fecha
        {
            get => dtpFecha.Value.ToString("yyyy-MM-dd");
            set { if (DateTime.TryParse(value, out DateTime dt)) dtpFecha.Value = dt; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Instrumento
        {
            get => cmbInstrumento.SelectedValue?.ToString() ?? "";
            set { if (int.TryParse(value, out int id)) cmbInstrumento.SelectedValue = id; else cmbInstrumento.SelectedIndex = -1; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Estado
        {
            get => "Activo";
            set { }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? IdInstrumentoEstudia { get; set; }
        #endregion
        private Presentation.Presenter.FormDocentePresenter _presenter;

        private readonly Entities.Docente? _docenteAEditar;

        public FormDocente(Entities.Docente? docente = null)
        {
            InitializeComponent();
            _presenter = new Presentation.Presenter.FormDocentePresenter(this);
            ConfigurarComboBoxes();
            Eventos();

            // Forzar mayúsculas y minúsculas automáticamente
            txtNombres.CharacterCasing = CharacterCasing.Upper;
            txtApellidos.CharacterCasing = CharacterCasing.Upper;
            txtCorreo.CharacterCasing = CharacterCasing.Lower;

            _docenteAEditar = docente;
            if (_docenteAEditar != null)
            {
                CargarDatosDocente();
            }
        }

        private void ConfigurarComboBoxes()
        {
            var cargos = new[] {
                new { Id = 1, Name = "Director" },
                new { Id = 2, Name = "Secretario/a" },
                new { Id = 3, Name = "Docente" },
                new { Id = 4, Name = "Obrero/a" },
                new { Id = 5, Name = "Vigilante" }
            }.ToList();
            cmbCargo.DataSource = cargos;
            cmbCargo.DisplayMember = "Name";
            cmbCargo.ValueMember = "Id";
            cmbCargo.SelectedIndex = -1;

            var instrumentos = new[] {
                new { Id = 1, Name = "Mandolina" },
                new { Id = 2, Name = "Bandola" },
                new { Id = 3, Name = "Arpa" },
                new { Id = 4, Name = "Cuatro" },
                new { Id = 5, Name = "Maracas" },
                new { Id = 6, Name = "Contrabajo" }
            }.ToList();
            cmbInstrumento.DataSource = instrumentos;
            cmbInstrumento.DisplayMember = "Name";
            cmbInstrumento.ValueMember = "Id";
            cmbInstrumento.SelectedIndex = -1;

            cmbCargo.SelectedIndexChanged += (s, e) => {
                bool isDocente = cmbCargo.Text == "Docente";
                cmbInstrumento.Enabled = isDocente;
                if (!isDocente) cmbInstrumento.SelectedIndex = -1;
            };
        }

        private void CargarDatosDocente()
        {
            if (_docenteAEditar != null)
            {
                IdDocente = _docenteAEditar.IdDocente;
                IdTelefonos = _docenteAEditar.IdTelefonos;
                IdCorreos = _docenteAEditar.IdCorreos;
                IdUbicacion = _docenteAEditar.IdUbicacion;
                TipoDocumento = _docenteAEditar.TipoDocumento;
                NumeroDocumento = _docenteAEditar.NroDoc;
                Nombres = _docenteAEditar.Nombres;
                Apellidos = _docenteAEditar.Apellidos;
                Fecha = _docenteAEditar.FechaNacimiento.ToString("yyyy-MM-dd");
                Cargo = _docenteAEditar.IdCargo?.ToString() ?? "";
                Estado = _docenteAEditar.Estado;
                Telefono = _docenteAEditar.Telefono;
                Correo = _docenteAEditar.Correo;
                Ubicacion = _docenteAEditar.Direccion;
                Instrumento = _docenteAEditar.IdInstrumento?.ToString() ?? "";
                IdInstrumentoEstudia = _docenteAEditar.IdInstrumentoEstudia;
            }
        }

        private void Eventos()
        {
            btnGuardar.Click += (s, e) =>
            {
                GuardarDocenteClick?.Invoke(this, EventArgs.Empty);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            btnCancelar.Click += (s, e) => LimpiarCamposDocenteClick?.Invoke(this, EventArgs.Empty);
            btnCerrar.Click += (s, e) => this.Close();
            pnlSuperior.MouseDown += (s, e) => MoverFormulario();

            // Suscribir eventos de validación
            txtNombres.KeyPress += SoloLetrasYEspacio_KeyPress;
            txtApellidos.KeyPress += SoloLetrasYEspacio_KeyPress;
            txtTelefono.KeyPress += SoloNumeros_KeyPress;
        }

        private void SoloLetrasYEspacio_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Permitir solo letras, control (como Backspace) y espacios
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void SoloNumeros_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos y teclas de control
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public void MoverFormulario()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        public void LimpiarCampos()
        {
            cmbTipoDocumento.SelectedIndex = -1;
            txtNumeroDocumento.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtUbicacion.Clear();
            cmbInstrumento.SelectedIndex = -1;
            cmbCargo.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
        }

        public void MostrarMensaje(string mensaje, bool esExito)
        {
            MessageBox.Show(mensaje, "Guardar Docente", MessageBoxButtons.OK,
                esExito ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }


        public event EventHandler GuardarDocenteClick;
        public event EventHandler LimpiarCamposDocenteClick;
    }
}