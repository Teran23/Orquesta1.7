using System;

namespace Entities
{
    public class Alumno
    {
        // ── Datos principales del alumno ────────────────────────────
        public bool     Cedulado        { get; set; }
        public string   Cedula          { get; set; } = string.Empty;
        public string   Nombres         { get; set; } = string.Empty;
        public string   Apellidos       { get; set; } = string.Empty;
        public string   Genero          { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string   Estado          { get; set; } = string.Empty;

        public int      IdAlumnos       { get; set; }

        // ── IDs de llaves foráneas (columnas en la tabla alumnos) ───
        public int? IdUbicacion          { get; set; }
        public int? IdParentesco         { get; set; }
        public int? IdTelefonos          { get; set; }
        public int? IdCorreos            { get; set; }
        public int? IdInstrumento        { get; set; } // Representa el idInstrumento (tipo)
        public int? IdInstrumentoEstudia { get; set; } // Representa la FK a instrumento_estudia

        // ── Datos reales de la tabla ubicacion ─────────────────────
        public string Direccion { get; set; } = string.Empty;

        // ── Datos reales de la tabla parentesco ────────────────────
        public string Parentesco            { get; set; } = string.Empty; // ENUM: Padre, Madre, Representante
        public string CedulaRepresentante   { get; set; } = string.Empty;
        public string NombresRepresentante  { get; set; } = string.Empty;
        public string ApellidosRepresentante { get; set; } = string.Empty;

        // ── Datos reales de la tabla telefonos ─────────────────────
        public string Telefono { get; set; } = string.Empty;

        // ── Datos reales de la tabla correos ───────────────────────
        public string Correo { get; set; } = string.Empty;

        // ── IdInstrumento es FK a tabla instrumento (filas fijas) ──
        public string InstrumentoNombre => IdInstrumento switch
        {
            1 => "Mandolina",
            2 => "Bandola",
            3 => "Arpa",
            4 => "Cuatro",
            5 => "Maracas",
            6 => "Contrabajo",
            _ => string.Empty
        };

        // ── Propiedades de presentación para UI ─────────────────────────
        public string CeduladoTexto => Cedulado ? "Sí" : "No";
        public string CedulaMostrar => Cedulado ? Cedula : CedulaRepresentante;
    }
}
