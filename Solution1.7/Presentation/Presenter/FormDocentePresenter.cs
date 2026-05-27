using System;
using Entities;
using Logic;
using Presentation.View.Interfaces;

namespace Presentation.Presenter
{
    public class FormDocentePresenter
    {
        private readonly IFormDocenteView _View;
        private readonly L_Docente _logica;

        public FormDocentePresenter(IFormDocenteView View)
        {
            _View = View;
            _logica = new L_Docente();

            _View.GuardarDocenteClick += GuardarDocenteClick_Accion;
            _View.LimpiarCamposDocenteClick += LimpiarCamposDocenteClick_Accion;
        }

        private void LimpiarCamposDocenteClick_Accion(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private async void GuardarDocenteClick_Accion(object sender, EventArgs e)
        {
            try
            {
                var docente = new Entities.Docente
                {
                    IdDocente = _View.IdDocente,
                    TipoDocumento = _View.TipoDocumento,
                    NroDoc = _View.NumeroDocumento,
                    Cargo = _View.Cargo,
                    IdCargo = int.TryParse(_View.Cargo, out int idC) ? idC : (int?)null,
                    Estado = _View.Estado,
                    Nombres = _View.Nombres,
                    Apellidos = _View.Apellidos,
                    FechaNacimiento = DateTime.TryParse(_View.Fecha, out DateTime fecha) ? fecha : DateTime.MinValue,
                    IdTelefonos = _View.IdTelefonos,
                    IdCorreos = _View.IdCorreos,
                    IdUbicacion = _View.IdUbicacion,
                    IdInstrumento = int.TryParse(_View.Instrumento, out int idInst) ? idInst : (int?)null,
                    IdInstrumentoEstudia = _View.IdInstrumentoEstudia,
                    Telefono = _View.Telefono,
                    Correo = _View.Correo,
                    Direccion = _View.Ubicacion
                };

                var respuesta = _View.IdDocente > 0
                    ? await _logica.EditarDocenteAsync(docente)
                    : await _logica.AgregarDocenteAsync(docente);

                _View.MostrarMensaje(respuesta.Mensaje, respuesta.Estado);

                if (respuesta.Estado) _View.LimpiarCampos();
            }
            catch (Exception ex)
            {
                _View.MostrarMensaje($"Error interno: {ex.Message}", false);
            }
        }

        private void LimpiarCampos()
        {
            _View.TipoDocumento = string.Empty;
            _View.NumeroDocumento = string.Empty;
            _View.Nombres = string.Empty;
            _View.Apellidos = string.Empty;
            _View.Telefono = string.Empty;
            _View.Correo = string.Empty;
            _View.Ubicacion = string.Empty;
            _View.Instrumento = string.Empty;
            _View.Cargo = string.Empty;
            _View.Estado = string.Empty;
            _View.Fecha = string.Empty;
        }
    }
}