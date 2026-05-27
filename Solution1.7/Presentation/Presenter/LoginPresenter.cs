using Entities;
using Logic;
using Presentation.View.Forms;
using Presentation.View.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation.Presenter
{
    internal class LoginPresenter
    {
        public event Action<Usuarios>? LoginExitoso;
        private IloginView _View;
        private L_Usuarios _Logica = new L_Usuarios();

        public LoginPresenter(IloginView View, L_Usuarios Logica)
        {
            _View = View;
            _Logica = Logica;

            _View.Cerrar += Cerrar_Accion;
            _View.ArrastrarFormulario += ArrastrarFormulario_Accion;
            _View.IniciarSesion += IniciarSesion_Accion;
            _View.MostrarContraseña += MostrarContraseña_Accion;
            _View.RecuperarContraseña += RecuperarContraseña_Accion;

        }

        private void MostrarContraseña_Accion(object? sender, EventArgs e)
        {
            _View.SecurityContraseña = !_View.SecurityContraseña;
        }


        private void RecuperarContraseña_Accion(object sender, EventArgs e)
        {
            FormRecuperarContrasena frm = new FormRecuperarContrasena();
            frm.ShowDialog();
        }
        private async void IniciarSesion_Accion(object? sender, EventArgs e)
        {
            _View.MostrarEstatus("Validando Credenciales", TipoMensaje.Normal);
            await Task.Delay(250);

            // Validar que el usuario y contraseña no estén vacíos antes de proceder
            if (string.IsNullOrWhiteSpace(_View.Usuario) || string.IsNullOrWhiteSpace(_View.Contraseña))
            {
                _View.MostrarEstatus("Usuario y Contraseña Requeridos", TipoMensaje.Error);
                return;
            }

            var resultado = await _Logica.ValidarCredencialesAsync(_View.Usuario, _View.Contraseña);
            await Task.Delay(250);

            //El compilador jura que el login exitoso puede ser nulo, por eso se hace esta validacion, aunque en la logica se asegura que no lo sea
            if (resultado != null && resultado.Estado)
            {
                _View.MostrarEstatus("Inicio de Sesión Exitoso", TipoMensaje.Exito);
                await Task.Delay(350);

               
                // Validar que Datos contenga un Usuarios no nulo antes de invocar el event

                var usuario = resultado.Datos as Usuarios;

                if (usuario != null)
                {
                    LoginExitoso?.Invoke(usuario);
                }
                else
                {
                    // Manejo en caso de que no se obtengan datos válidos
                    _View.MostrarEstatus("No se pudieron obtener los datos del usuario.", TipoMensaje.Error);
                }
            }
            else
            {
                _View.MostrarEstatus($"{resultado?.Mensaje}", TipoMensaje.Error);
            }

        }

        private void ArrastrarFormulario_Accion(object? sender, EventArgs e)
        {
            _View.MoverFormulario();
        }
        private void Cerrar_Accion(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
