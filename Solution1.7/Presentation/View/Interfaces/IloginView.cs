 using System;

namespace Presentation.View.Interfaces
{
    public enum TipoMensaje
    {
        Normal,
        Exito,
        Error
    }
    internal interface IloginView
    {
        string Usuario { get; set; }
        string Contraseña { get; set; }
        bool SecurityContraseña { get; set; }

        void MoverFormulario();

        void MostrarVentanaEmergente(string titulo, string menaje);

        void MostrarEstatus(string mensaje, TipoMensaje tipo);

        event EventHandler? IniciarSesion;
        event EventHandler? Cerrar;
        event EventHandler? RecuperarContraseña;
        event EventHandler? ArrastrarFormulario;
        event EventHandler? MostrarContraseña;

    }
}
