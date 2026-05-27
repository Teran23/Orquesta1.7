using System;

namespace Entities
{
    public class Docente
    {
        public int IdDocente { get; set; }
        public string TipoDocumento { get; set; } = string.Empty; // ENUM
        public string NroDoc { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int? IdCargo { get; set; }
        public string Cargo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty; // ENUM
        public int? IdUbicacion { get; set; }
        public int? IdTelefonos { get; set; }
        public int? IdCorreos { get; set; }
        public int? IdInstrumento { get; set; }
        public int? IdInstrumentoEstudia { get; set; }

        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;

        // ── Propiedades de presentación para UI ─────────────────────────
        public string CargoNombre => IdCargo switch
        {
            1 => "Director",
            2 => "Secretario/a",
            3 => "Docente",
            4 => "Obrero/a",
            5 => "Vigilante",
            _ => string.Empty
        };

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
    }
}
