using System;
using Presentation.View.Forms;
using Presentation.View.Interfaces;

namespace Presentation.Presenter
{
    public class MenuPrincipalPresenter
    {
        private readonly IMenuPrincipalView _View;

        public MenuPrincipalPresenter(IMenuPrincipalView vista)
        {
            _View = vista;

            _View.PersonalClick += AbrirPantallaPersonal_Accion;
            _View.AlumnosClick += AbrirPantallaAlumnos_Accion;
            _View.AcademicoClick += AbrirPantallaAcademico_Accion;
            _View.HomeClick += AbrirPantallaHome_Accion;
            _View.CerrarSesionClick += AbrirPantallaCerrarSesion_Accion;
            _View.CambiarContraseñaClick += AbrirPantallaCambiarContraseña_Accion;
        }
        private void AbrirPantallaCambiarContraseña_Accion(object? sender, EventArgs e)
        {
            var vistaCambiarContraseña = new Presentation.View.Forms.CambiarContraseña();
            var presenter = new Presentation.Presenter.CambiarContraseñaPresenter(vistaCambiarContraseña);
            vistaCambiarContraseña.ShowDialog();
        }
        private void AbrirPantallaHome_Accion(object? sender, EventArgs e)
        {
            var vistaHome = new Presentation.View.UserControls.Inicio();
            _View.AbrirFormulario(vistaHome);
        }

        private void AbrirPantallaAcademico_Accion(object? sender, EventArgs e)
        {

        }

        private void AbrirPantallaAlumnos_Accion(object? sender, EventArgs e)
        {
            var vistaAlumnos = new Presentation.View.UserControls.Alumnos();
            // El AlumnosPresenter se crea automáticamente dentro del constructor del UserControl
            _View.AbrirFormulario(vistaAlumnos);
        }

        private void AbrirPantallaPersonal_Accion(object? sender, EventArgs e)
        {
            var vistaPersonal = new Presentation.View.UserControls.NominaFIAN();
            _View.AbrirFormulario(vistaPersonal);
        }

        private void AbrirPantallaCerrarSesion_Accion(object? sender, EventArgs e)
        {
            Entities.UserSesion.logout();
            System.Windows.Forms.Application.Restart();

        }
    }
}
