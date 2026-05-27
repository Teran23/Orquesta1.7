using System;
using System.Collections.Generic;
using System.Linq;
using Entities;
using Logic;
using Presentation.View.Interfaces;

namespace Presentation.Presenter
{
    public class InstrumentosPresenter
    {
        private readonly IInstrumentosView _view;
        private readonly L_Instrumentos _logica;
        private List<InstrumentoEstudia> _todosLosInstrumentos = new();

        public InstrumentosPresenter(IInstrumentosView view)
        {
            _view = view;
            _logica = new L_Instrumentos();

            _view.AgregarInstrumento += AgregarInstrumento_Accion;
            _view.EditarInstrumento += EditarInstrumento_Accion;
            _view.EliminarInstrumento += EliminarInstrumento_Accion;
            _view.BuscarInstrumento += BuscarInstrumento_Accion;
        }

        private async void AgregarInstrumento_Accion(object? sender, EventArgs e)
        {
            try
            {
                InstrumentoEstudia instrumento = new()
                {
                    IdInstrumento = _view.IdInstrumentoSeleccionado,
                    Marca = _view.MarcaInstrumento,
                    SerialInstrumento = _view.SerialInstrumento,
                    Estado = string.IsNullOrWhiteSpace(_view.EstadoInstrumento) ? "Disponible" : _view.EstadoInstrumento
                };

                Solicitud resultado = await _logica.AgregarInstrumentoAsync(instrumento);
                _view.MostrarMensaje(resultado.Mensaje, resultado.Estado);

                if (resultado.Estado)
                {
                    _view.LimpiarCampos();
                    CargarLista();
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje($"Error interno: {ex.Message}", false);
            }
        }

        private async void EditarInstrumento_Accion(object? sender, EventArgs e)
        {
            var seleccionado = _view.ObtenerInstrumentoSeleccionado();
            if (seleccionado == null)
            {
                _view.MostrarMensaje("Seleccione un instrumento para editar.", false);
                return;
            }

            // Regla: Una vez dado de baja, no puede volver a estar disponible
            if (seleccionado.Estado == "Dado de baja" && _view.EstadoInstrumento != "Dado de baja")
            {
                _view.MostrarMensaje("Un instrumento 'Dado de baja' no puede cambiar a otro estado (no existe reingreso).", false);
                return;
            }

            seleccionado.IdInstrumento = _view.IdInstrumentoSeleccionado > 0 ? _view.IdInstrumentoSeleccionado : seleccionado.IdInstrumento;
            seleccionado.Marca = _view.MarcaInstrumento;
            seleccionado.SerialInstrumento = _view.SerialInstrumento;
            seleccionado.Estado = _view.EstadoInstrumento;

            var resultado = await _logica.EditarInstrumentoAsync(seleccionado);
            _view.MostrarMensaje(resultado.Mensaje, resultado.Estado);

            if (resultado.Estado)
            {
                CargarLista();
            }
        }

        private async void EliminarInstrumento_Accion(object? sender, EventArgs e)
        {
            var seleccionado = _view.ObtenerInstrumentoSeleccionado();
            if (seleccionado == null)
            {
                _view.MostrarMensaje("Seleccione un instrumento.", false);
                return;
            }

            if (System.Windows.Forms.MessageBox.Show(
                "¿Dar de baja a este instrumento? Esta acción no se puede deshacer.", "Confirmar",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning)
                == System.Windows.Forms.DialogResult.Yes)
            {
                bool ok = await _logica.EliminarInstrumentoAsync(seleccionado.IdInstrumentoEstudia);
                _view.MostrarMensaje(ok ? "Instrumento dado de baja." : "Error al eliminar.", ok);
                if (ok) CargarLista();
            }
        }

        private void BuscarInstrumento_Accion(object? sender, EventArgs e)
        {
            FiltrarLista();
        }


        public async void CargarLista()
        {
            _todosLosInstrumentos = await _logica.ObtenerInstrumentosAsync();
            CalcularTotalizadores();
            FiltrarLista();
        }

        private void FiltrarLista()
        {
            string filtro = _view.FiltroBusqueda?.Trim().ToLower() ?? "";
            if (string.IsNullOrEmpty(filtro))
            {
                _view.CargarListaInstrumentos(_todosLosInstrumentos);
            }
            else
            {
                var filtrados = _todosLosInstrumentos.FindAll(i =>
                    (!string.IsNullOrEmpty(i.SerialInstrumento) && i.SerialInstrumento.ToLower().Contains(filtro)) ||
                    (!string.IsNullOrEmpty(i.Marca) && i.Marca.ToLower().Contains(filtro)) ||
                    (!string.IsNullOrEmpty(i.NombreInstrumento) && i.NombreInstrumento.ToLower().Contains(filtro))
                );
                _view.CargarListaInstrumentos(filtrados);
            }
        }

        private void CalcularTotalizadores()
        {
            // Totalizador: Muestra el total de cada instrumento (ej. Total de Violines) sin separarlo por marca.
            var totales = _todosLosInstrumentos
                .Where(i => !string.IsNullOrEmpty(i.NombreInstrumento))
                .GroupBy(i => i.NombreInstrumento!)
                .ToDictionary(g => g.Key, g => g.Count());

            _view.ActualizarTotalizadores(totales);
        }
    }
}
