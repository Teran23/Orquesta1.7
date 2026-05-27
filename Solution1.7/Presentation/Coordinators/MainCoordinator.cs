using Presentation.Presenter;
using Entities;
using Presentation.View.Forms;
using Logic;
using System;
using System.Windows.Forms;

namespace Presentation.Coordinators
{
    public class MainCoordinator : ApplicationContext
    {
        //referencias a los formularios de login y menu principal (inyeccion de dependencias)
        private Login? _loginForm;
        private MenuPrincipal? _menuPrincipalForm;

        //constructor que inicia el proceso mostrando el formulario de login
        public MainCoordinator()
        {
            MostrarLogin();
        }
        //inicializa el formulario de login, crea el presenter y asigna el evento de login exitoso para mostrar el menu principal
        private void MostrarLogin()
        {
            _loginForm = new Login();
            L_Usuarios logica = new L_Usuarios();
            LoginPresenter presenter = new LoginPresenter(_loginForm, logica);
            
            presenter.LoginExitoso += Presenter_LoginExitoso;
            // condiciona si el formulario de login se cierra sin iniciar sesión, se cierra toda la aplicación
            _loginForm.FormClosed += (s, e) => {
                if (_menuPrincipalForm == null || _menuPrincipalForm.IsDisposed)
                {
                    ExitThread();
                }
            };
            
            _loginForm.Show();
        }
        //valida el login exitoso, oculta el formulario de login y muestra el menu principal
        private void Presenter_LoginExitoso(Usuarios usuarioLogueado)
        {
            // ¡Aquí guardamos los datos del usuario en la clase estática UserSesion!
            UserSesion.login(usuarioLogueado);

            if (_loginForm != null)
            {
                _loginForm.Hide();
            }
            
            _menuPrincipalForm = new MenuPrincipal(usuarioLogueado);
            MenuPrincipalPresenter menuPresenter = new MenuPrincipalPresenter(_menuPrincipalForm);
            _menuPrincipalForm.FormClosed += (s, e) => ExitThread();
            _menuPrincipalForm.Show();
        }
    }
}
