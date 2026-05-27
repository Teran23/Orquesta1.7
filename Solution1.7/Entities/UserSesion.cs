using System;

namespace Entities
{
    public class UserSesion
    {
        public static string Usuario { get; set; } = string.Empty;
        public static string Identificacion { get; set; } = string.Empty;
        public static string Clave { get; set; } = string.Empty;
        public static string IdRol { get; set; } = string.Empty;

        public static void login(Usuarios usuario)
        {

            if (usuario == null) return;

            Usuario = usuario.Usuario;
            Identificacion = usuario.Identificacion;
            IdRol = usuario.IdRol;
        }
        public static void logout()
        {

            Usuario = string.Empty;
            Identificacion = string.Empty;
            IdRol = string.Empty;
        }
    }
}
