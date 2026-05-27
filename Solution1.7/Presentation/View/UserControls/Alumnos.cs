using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Entities;
using Presentation.Presenter;
using Presentation.View.Forms;
using Presentation.View.Interfaces;

namespace Presentation.View.UserControls
{
    public partial class Alumnos : UserControl, IAlumnosView
    {
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private readonly AlumnosPresenter _presenter;

        // ── Backing fields (se populan desde FormAlumnos) ────────
        private string _cedulaAlumno          = string.Empty;
        private string _nombresAlumno         = string.Empty;
        private string _apellidosAlumno       = string.Empty;
        private string _direccionAlumno       = string.Empty;
        private string _parentescoRep         = string.Empty;
        private string _cedulaRep             = string.Empty;
        private string _nombresRep            = string.Empty;
        private string _apellidosRep          = string.Empty;
        private string _telefonoAlumno        = string.Empty;
        private string _correoAlumno          = string.Empty;
        private int    _idInstrumento         = 0;
        private string _generoAlumno          = string.Empty;
        private string _fechaNacimiento       = string.Empty;
        private bool   _isCedulado            = true;

        private Alumno? _alumnoSeleccionado = null;

        public Alumnos()
        {
            InitializeComponent();
            _presenter = new AlumnosPresenter(this);
            AsociarEventos();
            this.Load += (s, e) =>
            {
                dgvNominaFIAN.Focus();
                _presenter.CargarLista();
            };
        }

        // ════════════════════════════════════════════════════════
        //  ASOCIAR EVENTOS
        // ════════════════════════════════════════════════════════
        private void AsociarEventos()
        {
            btnAgregar.Click  += BtnAgregar_Click;
            btnEditar.Click   += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            txtBuscar.KeyDown     += TxtBuscar_KeyDown;
            txtBuscar.TextChanged += delegate { BuscarAlumno?.Invoke(this, EventArgs.Empty); };

            dgvNominaFIAN.SelectionChanged += DgvNominaFIAN_SelectionChanged;
        }

        // ────────────────────────────────────────────────────────
        //  AGREGAR
        // ────────────────────────────────────────────────────────
        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            var frm = new FormAlumnos();
            frm.GuardarClick += (s, ev) =>
            {
                // Transferir todos los datos del form a los backing fields
                _cedulaAlumno     = frm.CedulaAlumno;
                _nombresAlumno    = frm.NombresAlumno;
                _apellidosAlumno  = frm.ApellidosAlumno;
                _generoAlumno     = frm.GeneroAlumno;
                _fechaNacimiento  = frm.FechaNacimiento;
                _isCedulado       = frm.IsCedulado;

                _direccionAlumno  = frm.DireccionAlumno;
                _parentescoRep    = frm.ParentescoRepresentante;
                _cedulaRep        = frm.CedulaRepresentante;
                _nombresRep       = frm.NombresRepresentante;
                _apellidosRep     = frm.ApellidosRepresentante;
                _telefonoAlumno   = frm.TelefonoAlumno;
                _correoAlumno     = frm.CorreoAlumno;
                _idInstrumento    = frm.IdInstrumentoSeleccionado;

                AgregarAlumno?.Invoke(this, EventArgs.Empty);
                frm.Close();
            };
            frm.ShowDialog();
        }

        // ────────────────────────────────────────────────────────
        //  EDITAR
        // ────────────────────────────────────────────────────────
        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_alumnoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un alumno de la lista para editar.",
                    "Editar Alumno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var frm = new FormAlumnos(_alumnoSeleccionado);
            frm.GuardarClick += (s, ev) =>
            {
                // Actualizar backing fields con los datos editados
                _nombresAlumno   = frm.NombresAlumno;
                _apellidosAlumno = frm.ApellidosAlumno;
                _generoAlumno    = frm.GeneroAlumno;
                _fechaNacimiento = frm.FechaNacimiento;

                _direccionAlumno = frm.DireccionAlumno;
                _parentescoRep   = frm.ParentescoRepresentante;
                _cedulaRep       = frm.CedulaRepresentante;
                _nombresRep      = frm.NombresRepresentante;
                _apellidosRep    = frm.ApellidosRepresentante;
                _telefonoAlumno  = frm.TelefonoAlumno;
                _correoAlumno    = frm.CorreoAlumno;
                _idInstrumento   = frm.IdInstrumentoSeleccionado;

                EditarAlumno?.Invoke(this, EventArgs.Empty);
                frm.Close();
            };
            frm.ShowDialog();
        }

        // ────────────────────────────────────────────────────────
        //  ELIMINAR
        // ────────────────────────────────────────────────────────
        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_alumnoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un alumno de la lista para eliminar.",
                    "Eliminar Alumno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"¿Dar de baja al alumno {_alumnoSeleccionado.Nombres} {_alumnoSeleccionado.Apellidos}?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _cedulaAlumno = _alumnoSeleccionado.Cedula;
                EliminarAlumno?.Invoke(this, EventArgs.Empty);
            }
        }

        // ────────────────────────────────────────────────────────
        //  BUSCAR
        // ────────────────────────────────────────────────────────
        private void TxtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _cedulaAlumno = txtBuscar.Text.Trim();
                BuscarAlumno?.Invoke(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void DgvNominaFIAN_SelectionChanged(object? sender, EventArgs e)
        {
            _alumnoSeleccionado = dgvNominaFIAN.CurrentRow?.DataBoundItem is Alumno a ? a : null;
        }

        // ════════════════════════════════════════════════════════
        //  PROPIEDADES — IAlumnosView
        // ════════════════════════════════════════════════════════

        string IAlumnosView.CedulaAlumno
        {
            get => _cedulaAlumno;
            set => _cedulaAlumno = value;
        }
        string IAlumnosView.NombresAlumno
        {
            get => _nombresAlumno;
            set => _nombresAlumno = value;
        }
        string IAlumnosView.ApellidosAlumno
        {
            get => _apellidosAlumno;
            set => _apellidosAlumno = value;
        }
        string IAlumnosView.GeneroAlumno
        {
            get => _generoAlumno;
            set => _generoAlumno = value;
        }
        string IAlumnosView.FechaNacimiento => _fechaNacimiento;
        bool   IAlumnosView.IsCedulado      => _isCedulado;

        string IAlumnosView.DireccionAlumno
        {
            get => _direccionAlumno;
            set => _direccionAlumno = value;
        }
        string IAlumnosView.ParentescoRepresentante
        {
            get => _parentescoRep;
            set => _parentescoRep = value;
        }
        string IAlumnosView.CedulaRepresentante
        {
            get => _cedulaRep;
            set => _cedulaRep = value;
        }
        string IAlumnosView.NombresRepresentante
        {
            get => _nombresRep;
            set => _nombresRep = value;
        }
        string IAlumnosView.ApellidosRepresentante
        {
            get => _apellidosRep;
            set => _apellidosRep = value;
        }
        string IAlumnosView.TelefonoAlumno
        {
            get => _telefonoAlumno;
            set => _telefonoAlumno = value;
        }
        string IAlumnosView.CorreoAlumno
        {
            get => _correoAlumno;
            set => _correoAlumno = value;
        }
        int IAlumnosView.IdInstrumentoSeleccionado
        {
            get => _idInstrumento;
            set => _idInstrumento = value;
        }
        string IAlumnosView.FiltroCatedra
        {
            get => txtBuscar.Text.Trim();
            set => txtBuscar.Text = value;
        }

        // ════════════════════════════════════════════════════════
        //  EVENTOS — IAlumnosView
        // ════════════════════════════════════════════════════════
        public event EventHandler? AgregarAlumno;
        public event EventHandler? EditarAlumno;
        public event EventHandler? EliminarAlumno;
        public event EventHandler? BuscarAlumno;
        public event EventHandler? ListarPorCatedra;

        // ════════════════════════════════════════════════════════
        //  MÉTODOS — IAlumnosView
        // ════════════════════════════════════════════════════════
        public void MostrarMensaje(string mensaje, bool exito)
        {
            lblInformacion.Text      = mensaje;
            lblInformacion.ForeColor = exito ? Color.Green : Color.Crimson;
        }

        public void CargarListaAlumnos(List<Alumno> alumnos)
        {
            dgvNominaFIAN.AutoGenerateColumns = false;
            dgvNominaFIAN.DataSource = null;
            dgvNominaFIAN.DataSource = alumnos;
            lblAlumnosTotal.Text = $"Alumnos: {alumnos.Count}";
        }

        public void MostrarDatosAlumno(Alumno alumno)
        {
            _cedulaAlumno    = alumno.Cedula;
            _nombresAlumno   = alumno.Nombres;
            _apellidosAlumno = alumno.Apellidos;
            _direccionAlumno = alumno.Direccion;
            _cedulaRep       = alumno.CedulaRepresentante;
            _nombresRep      = alumno.NombresRepresentante;
            _apellidosRep    = alumno.ApellidosRepresentante;

            lblInformacion.ForeColor = Color.DarkSlateGray;
            lblInformacion.Text =
                $"{alumno.Nombres} {alumno.Apellidos} | " +
                $"Instrumento ID: {alumno.IdInstrumento} | " +
                $"Estatus: {alumno.Estado}";
        }

        public void LimpiarCampos()
        {
            _cedulaAlumno    = string.Empty;
            _nombresAlumno   = string.Empty;
            _apellidosAlumno = string.Empty;
            _direccionAlumno = string.Empty;
            _parentescoRep   = string.Empty;
            _cedulaRep       = string.Empty;
            _nombresRep      = string.Empty;
            _apellidosRep    = string.Empty;
            _telefonoAlumno  = string.Empty;
            _correoAlumno    = string.Empty;
            _idInstrumento   = 0;
            _alumnoSeleccionado = null;

            txtBuscar.Clear();
            lblInformacion.Text      = "Solo se muestran los datos puntuales de los Estudiantes";
            lblInformacion.ForeColor = SystemColors.ControlText;
        }

        public Alumno? ObtenerAlumnoSeleccionado() => _alumnoSeleccionado;
    }
}
