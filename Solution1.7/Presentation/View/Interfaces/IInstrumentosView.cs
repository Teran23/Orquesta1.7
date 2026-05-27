using System;
using System.Collections.Generic;
using Entities;

namespace Presentation.View.Interfaces
{
    public interface IInstrumentosView
    {
        // Propiedades de la vista (Campos del formulario)
        int IdInstrumentoSeleccionado { get; }
        string MarcaInstrumento { get; set; }
        string SerialInstrumento { get; set; }
        string EstadoInstrumento { get; set; }
        string FiltroBusqueda { get; }

        // Eventos
        event EventHandler AgregarInstrumento;
        event EventHandler EditarInstrumento;
        event EventHandler EliminarInstrumento;
        event EventHandler BuscarInstrumento;

        // Métodos para interactuar con la vista
        void MostrarMensaje(string mensaje, bool esExito);
        void LimpiarCampos();
        void CargarListaInstrumentos(List<InstrumentoEstudia> instrumentos);
        InstrumentoEstudia? ObtenerInstrumentoSeleccionado();

        // Totalizadores
        void ActualizarTotalizadores(Dictionary<string, int> totales);
    }
}
