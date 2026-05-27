using System;
using Logic;
using Presentation.View.Interfaces;
using Entities;

namespace Presentation.Presenter
{
    internal class CambiarContraseñaPresenter
    {
        private ICambiarContraseñaView _View;
        private L_Usuarios _logicaUsuarios;

        public CambiarContraseñaPresenter(ICambiarContraseñaView View)
        {
            _View = View;
            _logicaUsuarios = new L_Usuarios();

            _View.MostrarContraseña += MostrarContraseña_Accion;
            _View.Cerrar += Cerrar_Accion;
            _View.ArrastrarFormulario += ArrastrarFormulario_Accion;
            _View.SolicitarCambioContraseña += CambiarContraseña_Accion;

        }
        private void MostrarContraseña_Accion(object? sender, EventArgs e)
        {
            _View.SecurityContraseña = !_View.SecurityContraseña;
        }

        private void Cerrar_Accion(object? sender, EventArgs e)
        {
            _View.Close();
        }

        private void ArrastrarFormulario_Accion(object? sender, EventArgs e)
        {
            _View.MoverFormulario();
        }

        private async void CambiarContraseña_Accion(object? sender, EventArgs e)
        {
            // Se asume que el usuario está logueado y su nombre de usuario está en UserSesion
            string usuario = UserSesion.Usuario; 

            if (string.IsNullOrEmpty(usuario))
            {
                _View.MostrarMensaje("No hay un usuario activo en sesión.", false);
                return;
            }

            // Llamar a la capa lógica
            Solicitud resultado = await _logicaUsuarios.CambiarContraseñaAsync(
                usuario, 
                _View.ClaveActual, 
                _View.NuevaClave, 
                _View.ConfirmarClave
            );

            if (resultado.Estado)
            {
                _View.MostrarMensaje(resultado.Mensaje, true);
                _View.LimpiarCampos();
                // Opcionalmente cerrar el formulario
                // _View.Close();
            }
            else
            {
                _View.MostrarMensaje(resultado.Mensaje, false);
            }
        }
    }
}
