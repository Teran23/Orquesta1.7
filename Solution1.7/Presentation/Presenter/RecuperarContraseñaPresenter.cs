using Logic;
using Presentation.View.Interfaces;
using System;

namespace Presentation.Presenter
{
    public class RecuperarContraseñaPresenter
    {
        private readonly IRecuperarContraseñaView _view;
        private readonly L_Usuarios _logica;

        public RecuperarContraseñaPresenter(IRecuperarContraseñaView view, L_Usuarios logica)
        {
            _view = view;
            _logica = logica;
            _view.ValidarClick += ValidarClick_Accion;
        }

        private void ValidarClick_Accion(object sender, EventArgs e)
        {
            string token = _view.Token.Trim();
            string nueva = _view.NuevaContrasena;
            string confirmar = _view.ConfirmarContrasena;

            if (string.IsNullOrWhiteSpace(token))
            {
                _view.MostrarMensaje("El token es obligatorio.");
                return;
            }
            if (string.IsNullOrWhiteSpace(nueva))
            {
                _view.MostrarMensaje("La nueva contraseña es obligatoria.");
                return;
            }
            if (nueva.Length < 6)
            {
                _view.MostrarMensaje("La contraseña debe tener al menos 6 caracteres.");
                return;
            }
            if (nueva != confirmar)
            {
                _view.MostrarMensaje("Las contraseñas no coinciden.");
                return;
            }

            bool ok = _logica.RestablecerContrasena(token, nueva);
            if (ok)
            {
                _view.MostrarMensaje("Contraseña actualizada correctamente.");
                _view.CerrarConExito();
            }
            else
            {
                _view.MostrarMensaje("Token inválido o expirado.", true);
            }
        }
    }
}