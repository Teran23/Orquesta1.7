using Entities;
using System;
using System.Collections.Generic;

namespace Presentation.View.Interfaces
{
    public interface INominaFIANView
    {
        int DocenteSeleccionadoId { get; }
        List<Docente> ListaDocentes { get; set; }
        string FiltroBuscar { get; set; }

        event EventHandler AgregarClick;
        event EventHandler EditarClick;
        event EventHandler EliminarClick;
        event EventHandler BuscarClick;

        void MostrarMensaje(string mensaje, bool esError = false);
        void RefrescarLista();
    }
}