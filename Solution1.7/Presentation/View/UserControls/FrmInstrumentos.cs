using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Entities;
using Presentation.Presenter;
using Presentation.View.Forms;
using Presentation.View.Interfaces;

namespace Presentation.View.UserControls
{
    public partial class FrmInstrumentos : UserControl, IInstrumentosView
    {
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // Previene parpadeo en renderizado
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private readonly InstrumentosPresenter _presenter;

        // Backing fields que se envían al presenter desde FrmMantenimientoInstrumento
        private int _idInstrumentoSeleccionado = 0;
        private string _marcaInstrumento = string.Empty;
        private string _serialInstrumento = string.Empty;
        private string _estadoInstrumento = string.Empty;

        private InstrumentoEstudia? _instrumentoSeleccionado = null;

        public FrmInstrumentos()
        {
            InitializeComponent();
            _presenter = new InstrumentosPresenter(this);
            AsociarEventos();
            
            this.Load += (s, e) =>
            {
                dgvInstrumentos.Focus();
                _presenter.CargarLista();
            };
        }

        private void AsociarEventos()
        {
            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            // Búsqueda
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            txtBuscar.TextChanged += (s, e) => BuscarInstrumento?.Invoke(this, EventArgs.Empty);

            // Selección de fila
            dgvInstrumentos.SelectionChanged += DgvInstrumentos_SelectionChanged;
        }

        // ── AGREGAR ───────────────────────────────────────────────
        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            var frm = new FrmMantenimientoInstrumento();
            frm.GuardarClick += (s, ev) =>
            {
                // Transferir datos del formulario a backing fields
                _idInstrumentoSeleccionado = frm.IdInstrumentoSeleccionado;
                _marcaInstrumento = frm.MarcaInstrumento;
                _serialInstrumento = frm.SerialInstrumento;
                _estadoInstrumento = frm.EstadoInstrumento;

                AgregarInstrumento?.Invoke(this, EventArgs.Empty);
                frm.Close();
            };
            frm.ShowDialog();
        }

        // ── EDITAR ────────────────────────────────────────────────
        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_instrumentoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un instrumento de la lista para editar.",
                    "Editar Instrumento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var frm = new FrmMantenimientoInstrumento(_instrumentoSeleccionado);
            frm.GuardarClick += (s, ev) =>
            {
                // Transferir datos modificados a backing fields
                _idInstrumentoSeleccionado = frm.IdInstrumentoSeleccionado;
                _marcaInstrumento = frm.MarcaInstrumento;
                _serialInstrumento = frm.SerialInstrumento;
                _estadoInstrumento = frm.EstadoInstrumento;

                EditarInstrumento?.Invoke(this, EventArgs.Empty);
                frm.Close();
            };
            frm.ShowDialog();
        }

        // ── ELIMINAR ──────────────────────────────────────────────
        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_instrumentoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un instrumento de la lista para dar de baja.",
                    "Dar de baja Instrumento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Delegamos la confirmación y eliminación al presentador
            EliminarInstrumento?.Invoke(this, EventArgs.Empty);
        }



        // ── BÚSQUEDA ──────────────────────────────────────────────
        private void TxtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuscarInstrumento?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void DgvInstrumentos_SelectionChanged(object? sender, EventArgs e)
        {
            _instrumentoSeleccionado = dgvInstrumentos.CurrentRow?.DataBoundItem as InstrumentoEstudia;
        }

        // ══════════════════════════════════════════════════════════
        //  Propiedades de IInstrumentosView
        // ══════════════════════════════════════════════════════════
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdInstrumentoSeleccionado => _idInstrumentoSeleccionado;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MarcaInstrumento
        {
            get => _marcaInstrumento;
            set => _marcaInstrumento = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SerialInstrumento
        {
            get => _serialInstrumento;
            set => _serialInstrumento = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EstadoInstrumento
        {
            get => _estadoInstrumento;
            set => _estadoInstrumento = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FiltroBusqueda => txtBuscar.Text.Trim();

        // ══════════════════════════════════════════════════════════
        //  Eventos de IInstrumentosView
        // ══════════════════════════════════════════════════════════
        public event EventHandler? AgregarInstrumento;
        public event EventHandler? EditarInstrumento;
        public event EventHandler? EliminarInstrumento;
        public event EventHandler? BuscarInstrumento;

        // ══════════════════════════════════════════════════════════
        //  Métodos de IInstrumentosView
        // ══════════════════════════════════════════════════════════
        public void MostrarMensaje(string mensaje, bool esExito)
        {
            MessageBoxIcon icono = esExito ? MessageBoxIcon.Information : MessageBoxIcon.Error;
            MessageBox.Show(mensaje, esExito ? "Éxito" : "Error", MessageBoxButtons.OK, icono);
        }

        public void LimpiarCampos()
        {
            _idInstrumentoSeleccionado = 0;
            _marcaInstrumento = string.Empty;
            _serialInstrumento = string.Empty;
            _estadoInstrumento = string.Empty;
            _instrumentoSeleccionado = null;
            txtBuscar.Clear();
        }

        public void CargarListaInstrumentos(List<InstrumentoEstudia> instrumentos)
        {
            dgvInstrumentos.AutoGenerateColumns = false;
            dgvInstrumentos.DataSource = null;
            dgvInstrumentos.DataSource = instrumentos;
            lblTituloSeccion.Text = $"Instrumentos (Total: {instrumentos.Count})";
        }

        public InstrumentoEstudia? ObtenerInstrumentoSeleccionado()
        {
            return _instrumentoSeleccionado;
        }

        public void ActualizarTotalizadores(Dictionary<string, int> totales)
        {
            flpTotales.Controls.Clear();
            flpTotales.SuspendLayout();

            foreach (var par in totales)
            {
                Label lblBadge = new Label
                {
                    Text = $"{par.Key.ToUpper()}: {par.Value}",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(221, 84, 9), // Naranja corporativo
                    Padding = new Padding(8, 4, 8, 4),
                    Margin = new Padding(3),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                
                // Efecto visual: bordes planos o redondeados si el control lo soportara. 
                // En WinForms estándar un control Label con un color de fondo y padding actúa muy bien como "badge".
                flpTotales.Controls.Add(lblBadge);
            }

            flpTotales.ResumeLayout();
        }
    }
}
