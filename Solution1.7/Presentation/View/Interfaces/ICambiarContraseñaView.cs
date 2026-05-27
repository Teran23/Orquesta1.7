 using System;

namespace Presentation.View.Interfaces
{
    internal interface ICambiarContraseñaView
    {
        string ClaveActual { get; }
        string NuevaClave { get; }
        string ConfirmarClave { get; }

        bool SecurityContraseña { get; set; }

        event EventHandler? MostrarContraseña;
        event EventHandler? Cerrar;
        event EventHandler? ArrastrarFormulario;
        event EventHandler? SolicitarCambioContraseña; // Evento renombrado para evitar conflicto con el nombre de la clase

        void MostrarMensaje(string mensaje, bool esExito);
        void LimpiarCampos();

        void MoverFormulario();
        void Close();
    }
}
