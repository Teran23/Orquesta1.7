using System;

namespace Entities
{
    public class InstrumentoEstudia
    {
        public int IdInstrumentoEstudia { get; set; }
        public int IdInstrumento { get; set; }
        
        // Datos provenientes del JOIN con tabla 'instrumento'
        public string? NombreInstrumento { get; set; }
        public string? DescripcionInstrumento { get; set; }

        public string? Marca { get; set; }
        public string? SerialInstrumento { get; set; }
        
        // Enum en BD: 'Disponible','Prestado','En reparación','Dado de baja'
        public string? Estado { get; set; }

        // Campo adicional para mostrar a quién está prestado si es necesario en la UI
        public string? PrestadoAMusico { get; set; }
    }
}
