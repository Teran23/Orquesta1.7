using System;
using System.Collections.Generic;
using Entities;

namespace Presentation.View.Interfaces
{
    /// <summary>
    /// Contrato que debe implementar el formulario de Alumnos (Vista en patrón MVP).
    /// El Presentador sólo conoce esta interfaz, nunca el formulario concreto.
    /// </summary>
    public interface IAlumnosView
    {
        // ── Datos principales del alumno ─────────────────────────
        string CedulaAlumno    { get; set; }
        string NombresAlumno   { get; set; }
        string ApellidosAlumno { get; set; }
        string GeneroAlumno    { get; set; }
        string FechaNacimiento { get; }
        bool   IsCedulado      { get; }

        // ── Dirección (tabla ubicacion) ──────────────────────────
        string DireccionAlumno { get; set; }

        // ── Parentesco (tabla parentesco) ────────────────────────
        string ParentescoRepresentante  { get; set; }   // ENUM: Padre, Madre, Representante
        string CedulaRepresentante      { get; set; }
        string NombresRepresentante     { get; set; }
        string ApellidosRepresentante   { get; set; }

        // ── Teléfono (tabla telefonos) ───────────────────────────
        string TelefonoAlumno { get; set; }

        // ── Correo (tabla correos) ───────────────────────────────
        string CorreoAlumno { get; set; }

        // ── Instrumento — selección por ID (tabla instrumento fija) ─
        int IdInstrumentoSeleccionado { get; set; }

        // ── Filtro de consulta por cátedra ───────────────────────
        string FiltroCatedra { get; set; }

        // ── Métodos que la Vista debe implementar ────────────────
        void MostrarMensaje(string mensaje, bool exito);
        void CargarListaAlumnos(List<Alumno> alumnos);
        void MostrarDatosAlumno(Alumno alumno);
        void LimpiarCampos();
        Alumno? ObtenerAlumnoSeleccionado();

        // ── Eventos (acciones disparadas por el usuario) ─────────
        event EventHandler? AgregarAlumno;
        event EventHandler? EditarAlumno;
        event EventHandler? EliminarAlumno;
        event EventHandler? BuscarAlumno;
        event EventHandler? ListarPorCatedra;
    }
}
