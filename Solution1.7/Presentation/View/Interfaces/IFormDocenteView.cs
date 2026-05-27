using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.View.Interfaces
{
    public interface IFormDocenteView
    {
        int IdDocente { get; set; }
        int? IdTelefonos { get; set; }
        int? IdCorreos { get; set; }
        int? IdUbicacion { get; set; }
        string TipoDocumento { get; set; }
        string NumeroDocumento { get; set; }
        string Nombres { get; set; }
        string Apellidos { get; set; }
        string Fecha { get; set; }
        string Cargo { get; set; }
        string Estado { get; set; }
        string Ubicacion { get; set; }
        string Telefono { get; set; }
        string Correo { get; set; }
        string Instrumento { get; set; }
        int? IdInstrumentoEstudia { get; set; }

        event EventHandler GuardarDocenteClick;
        event EventHandler LimpiarCamposDocenteClick;

        void LimpiarCampos();
        void MostrarMensaje(string mensaje, bool esError = false);
       
    }
}
