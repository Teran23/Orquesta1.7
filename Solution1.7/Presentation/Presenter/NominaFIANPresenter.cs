using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Entities;
using Logic;
using Presentation.View.Forms;
using Presentation.View.Interfaces;

namespace Presentation.Presenter
{
    public class NominaFIANPresenter
    {
        private readonly INominaFIANView _view;
        private readonly L_Docente _logica;
        private List<Docente> _todosLosDocentes = new();

        public NominaFIANPresenter(INominaFIANView view)
        {
            _view = view;
            _logica = new L_Docente();

            _view.AgregarClick += AgregarClick_Accion;
            _view.EditarClick += EditarClick_Accion;
            _view.EliminarClick += EliminarClick_Accion;
            _view.BuscarClick += BuscarClick_Accion;
        }

        private void AgregarClick_Accion(object sender, EventArgs e)
        {
            using (FormDocente frm = new FormDocente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarLista();
            }
        }

        private void EditarClick_Accion(object sender, EventArgs e)
        {
            int id = _view.DocenteSeleccionadoId;
            if (id <= 0)
            {
                _view.MostrarMensaje("Seleccione un docente.");
                return;
            }

            var docenteAEditar = _view.ListaDocentes.Find(d => d.IdDocente == id);
            if (docenteAEditar == null) return;

            using (FormDocente frm = new FormDocente(docenteAEditar))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarLista();
            }
        }

        private async void EliminarClick_Accion(object sender, EventArgs e)
        {
            int id = _view.DocenteSeleccionadoId;
            if (id <= 0)
            {
                _view.MostrarMensaje("Seleccione un docente.");
                return;
            }
            if (MessageBox.Show("¿Dar de baja a este docente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool ok = await _logica.EliminarDocenteAsync(id);
                if (ok)
                {
                    _view.MostrarMensaje("Docente dado de baja.");
                    CargarLista();
                }
                else
                    _view.MostrarMensaje("Error al eliminar.", true);
            }
        }

        private void BuscarClick_Accion(object sender, EventArgs e)
        {
            FiltrarDocentes();
        }

        private void FiltrarDocentes()
        {
            string filtro = _view.FiltroBuscar.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                _view.ListaDocentes = _todosLosDocentes;
            }
            else
            {
                _view.ListaDocentes = _todosLosDocentes.FindAll(d =>
                    (!string.IsNullOrEmpty(d.NroDoc) && d.NroDoc.ToLower().Contains(filtro)) ||
                    (!string.IsNullOrEmpty(d.Nombres) && d.Nombres.ToLower().Contains(filtro)) ||
                    (!string.IsNullOrEmpty(d.Apellidos) && d.Apellidos.ToLower().Contains(filtro)) ||
                    (!string.IsNullOrEmpty(d.Cargo) && d.Cargo.ToLower().Contains(filtro)) ||
                    (d.IdInstrumento.ToString().Contains(filtro))
                );
            }
            _view.RefrescarLista();
        }

        public async void CargarLista()
        {
            _todosLosDocentes = await _logica.ObtenerDocentesActivosAsync();
            FiltrarDocentes();
        }
    }
}