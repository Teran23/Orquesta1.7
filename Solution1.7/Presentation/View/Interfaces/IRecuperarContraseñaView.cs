using System;
namespace Presentation.View.Interfaces
{
    public interface IRecuperarContraseñaView
    {
        string Token { get; set; }
        string NuevaContrasena { get; set; }
        string ConfirmarContrasena { get; set; }

        event EventHandler ValidarClick;

        void CerrarConExito();
        void MostrarMensaje(string mensaje, bool esError = false);
    }
}