using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using Logic;
using Presentation.View.Interfaces;

namespace Presentation.Presenter
{
    /// <summary>
    /// Presentador del módulo de Alumnos — patrón MVP.
    /// Actúa como intermediario entre la Vista (IAlumnosView) y la lógica de negocio (L_Alumno).
    /// </summary>
    public class AlumnosPresenter
    {
        private readonly IAlumnosView _view;
        private readonly L_Alumno    _logica;
        private List<Alumno> _todosLosAlumnos = new();

        public AlumnosPresenter(IAlumnosView view)
        {
            _view   = view;
            _logica = new L_Alumno();

            _view.AgregarAlumno    += AgregarAlumno_Accion;
            _view.EditarAlumno     += EditarAlumno_Accion;
            _view.EliminarAlumno   += EliminarAlumno_Accion;
            _view.BuscarAlumno     += BuscarAlumno_Accion;
            _view.ListarPorCatedra += ListarPorCatedra_Accion;
        }

        // ══════════════════════════════════════════════════════════
        //  AGREGAR
        // ══════════════════════════════════════════════════════════
        private async void AgregarAlumno_Accion(object? sender, EventArgs e)
        {
            try
            {
                Alumno alumno = new()
                {
                    // Datos principales
                    Cedula          = _view.CedulaAlumno,
                    Nombres         = _view.NombresAlumno,
                    Apellidos       = _view.ApellidosAlumno,
                    Genero          = _view.GeneroAlumno,
                    FechaNacimiento = DateTime.TryParse(_view.FechaNacimiento, out DateTime fNac) ? fNac : DateTime.MinValue,
                    Cedulado        = _view.IsCedulado,
                    Estado          = "Activo",

                    // Datos de tablas FK (la capa Data los insertará y asignará los IDs)
                    Direccion             = _view.DireccionAlumno,
                    Parentesco            = _view.ParentescoRepresentante,
                    CedulaRepresentante   = _view.CedulaRepresentante,
                    NombresRepresentante  = _view.NombresRepresentante,
                    ApellidosRepresentante = _view.ApellidosRepresentante,
                    Telefono              = _view.TelefonoAlumno,
                    Correo                = _view.CorreoAlumno,

                    // Instrumento: FK a fila existente; se asigna directamente el ID
                    IdInstrumento = _view.IdInstrumentoSeleccionado > 0
                        ? _view.IdInstrumentoSeleccionado
                        : (int?)null,
                };

                Solicitud resultado = await _logica.AgregarAlumnoAsync(alumno);
                _view.MostrarMensaje(resultado.Mensaje, resultado.Estado);

                if (resultado.Estado)
                {
                    _view.LimpiarCampos();
                    CargarLista();
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje($"Error interno: {ex.Message}", false);
            }
        }

        // ══════════════════════════════════════════════════════════
        //  EDITAR
        // ══════════════════════════════════════════════════════════
        private async void EditarAlumno_Accion(object? sender, EventArgs e)
        {
            var alumnoSeleccionado = _view.ObtenerAlumnoSeleccionado();
            if (alumnoSeleccionado == null)
            {
                _view.MostrarMensaje("Seleccione un alumno para editar.", false);
                return;
            }

            // Actualizar con los datos que el usuario editó en el formulario
            alumnoSeleccionado.Nombres         = _view.NombresAlumno;
            alumnoSeleccionado.Apellidos       = _view.ApellidosAlumno;
            alumnoSeleccionado.Genero          = _view.GeneroAlumno;
            alumnoSeleccionado.FechaNacimiento = DateTime.TryParse(_view.FechaNacimiento, out DateTime fNac) ? fNac : alumnoSeleccionado.FechaNacimiento;
            alumnoSeleccionado.Direccion             = _view.DireccionAlumno;
            alumnoSeleccionado.Parentesco            = _view.ParentescoRepresentante;
            alumnoSeleccionado.CedulaRepresentante   = _view.CedulaRepresentante;
            alumnoSeleccionado.NombresRepresentante  = _view.NombresRepresentante;
            alumnoSeleccionado.ApellidosRepresentante = _view.ApellidosRepresentante;
            alumnoSeleccionado.Telefono              = _view.TelefonoAlumno;
            alumnoSeleccionado.Correo                = _view.CorreoAlumno;
            alumnoSeleccionado.IdInstrumento = _view.IdInstrumentoSeleccionado > 0
                ? _view.IdInstrumentoSeleccionado
                : alumnoSeleccionado.IdInstrumento;

            var resultado = await _logica.EditarAlumnoAsync(alumnoSeleccionado);
            _view.MostrarMensaje(resultado.Mensaje, resultado.Estado);

            if (resultado.Estado)
                CargarLista();
        }

        // ══════════════════════════════════════════════════════════
        //  ELIMINAR (borrado lógico)
        // ══════════════════════════════════════════════════════════
        private async void EliminarAlumno_Accion(object? sender, EventArgs e)
        {
            var alumno = _view.ObtenerAlumnoSeleccionado();
            if (alumno == null || string.IsNullOrEmpty(alumno.Cedula))
            {
                _view.MostrarMensaje("Seleccione un alumno.", false);
                return;
            }

            if (System.Windows.Forms.MessageBox.Show(
                "¿Dar de baja a este alumno?", "Confirmar",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question)
                == System.Windows.Forms.DialogResult.Yes)
            {
                bool ok = await _logica.EliminarAlumnoAsync(alumno.Cedula);
                _view.MostrarMensaje(ok ? "Alumno dado de baja." : "Error al eliminar.", ok);
                if (ok) CargarLista();
            }
        }

        // ══════════════════════════════════════════════════════════
        //  BUSCAR / FILTRAR
        // ══════════════════════════════════════════════════════════
        private void BuscarAlumno_Accion(object? sender, EventArgs e)     => FiltrarAlumnos();
        private void ListarPorCatedra_Accion(object? sender, EventArgs e) => FiltrarAlumnos();

        private void FiltrarAlumnos()
        {
            string filtro = _view.FiltroCatedra.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                _view.CargarListaAlumnos(_todosLosAlumnos);
            }
            else
            {
                var filtrados = _todosLosAlumnos.FindAll(a =>
                    (!string.IsNullOrEmpty(a.Cedula)    && a.Cedula.ToLower().Contains(filtro))    ||
                    (!string.IsNullOrEmpty(a.Nombres)   && a.Nombres.ToLower().Contains(filtro))   ||
                    (!string.IsNullOrEmpty(a.Apellidos) && a.Apellidos.ToLower().Contains(filtro)) ||
                    (a.IdInstrumento.HasValue            && a.IdInstrumento.Value.ToString().Contains(filtro))
                );
                _view.CargarListaAlumnos(filtrados);
            }
        }

        public async void CargarLista()
        {
            _todosLosAlumnos = await _logica.ObtenerAlumnosActivosAsync();
            FiltrarAlumnos();
        }
    }
}
