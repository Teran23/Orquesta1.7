using Entities;
using Logic;
using Presentation.Presenter;
using Presentation.View.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentation.View.UserControls
{
    public partial class NominaFIAN : UserControl, INominaFIANView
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

        private NominaFIANPresenter _presenter;

        public NominaFIAN()
        {
            InitializeComponent();

            // Configurar DataGridView (opcional: hazlo en el diseñador)
            dgvNominaFIAN.AutoGenerateColumns = false;
            dgvNominaFIAN.AllowUserToAddRows = false;
            dgvNominaFIAN.ReadOnly = true;
            dgvNominaFIAN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNominaFIAN.Dock = DockStyle.Fill;

            _presenter = new NominaFIANPresenter(this);

            // Eventos estilo "delegate" como lo pides
            btnAgregar.Click += delegate { AgregarClick?.Invoke(this, EventArgs.Empty); };
            btnEditar.Click += delegate { EditarClick?.Invoke(this, EventArgs.Empty); };
            btnEliminar.Click += delegate { EliminarClick?.Invoke(this, EventArgs.Empty); };
            txtBuscar.TextChanged += delegate { BuscarClick?.Invoke(this, EventArgs.Empty); };

            this.Load += delegate { _presenter.CargarLista(); dgvNominaFIAN.Focus(); };
        }

        // ========== Implementación de INominaFianView ==========

        public int DocenteSeleccionadoId
        {
            get
            {
                if (dgvNominaFIAN.CurrentRow?.DataBoundItem is Docente docente)
                    return docente.IdDocente;
                return 0;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Docente> ListaDocentes { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FiltroBuscar
        {
            get => txtBuscar.Text.Trim();
            set => txtBuscar.Text = value;
        }

        public event EventHandler AgregarClick;
        public event EventHandler EditarClick;
        public event EventHandler EliminarClick;
        public event EventHandler BuscarClick;

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, esError ? "Error" : "Información",
                MessageBoxButtons.OK, esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        public void RefrescarLista()
        {
            dgvNominaFIAN.DataSource = null;
            dgvNominaFIAN.DataSource = ListaDocentes;
        }
    }
}