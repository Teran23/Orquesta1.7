using System;

namespace Presentation.View.Interfaces
{
    public interface IMenuPrincipalView
    {
        void AbrirFormulario(UserControl formulario);

        event EventHandler? HomeClick;
        event EventHandler? PersonalClick;
        event EventHandler? AlumnosClick;
        event EventHandler? AcademicoClick;
        event EventHandler? CerrarSesionClick;
        event EventHandler? CambiarContraseñaClick;
    }
}
