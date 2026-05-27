using System;

namespace Entities
{
    public class Solicitud
    {
        public bool Estado { get; set; }
        public string Mensaje { get; set; } = string.Empty;

        public Object? Datos { get; set; }
    }
}
