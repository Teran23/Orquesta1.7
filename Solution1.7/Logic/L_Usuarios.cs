using Data;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic
{
    public class L_Usuarios
    {
        private readonly D_Usuarios data = new();

        public async Task<Solicitud> ValidarCredencialesAsync(string usuario, string contraseña)
        {
            try
            {
                Usuarios? usuariovalidado = await data.ValidarCredencialesAsync(usuario, contraseña);

                if (usuariovalidado != null)
                {
                    if (usuariovalidado.Estado == "Activo")
                    {
                        return new Solicitud
                        {
                            Estado = true,
                            Mensaje = "credenciales validas",
                            Datos = usuariovalidado

                        };

                    }
                    else
                    {
                        return new Solicitud
                        {
                            Estado = false,
                            Mensaje = "Usuario inactivo",
                            Datos = null

                        };
                    }

                }
                else
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "Credenciales inválidas",
                        Datos = null

                    };
            }
            catch (Exception ex)
            {
                return new Solicitud
                {
                    Estado = false,
                    Mensaje = $"Error al validar: {ex.Message}",
                    Datos = null

                };
            }
        }

        public async Task<Solicitud> CambiarContraseñaAsync(string usuario, string claveActual, string nuevaClave, string confirmarClave)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(claveActual) || string.IsNullOrWhiteSpace(nuevaClave) || string.IsNullOrWhiteSpace(confirmarClave))

                    return new Solicitud { Estado = false, Mensaje = "Todos los campos son obligatorios.", Datos = null };

                if (nuevaClave != confirmarClave)

                    return new Solicitud { Estado = false, Mensaje = "La nueva contraseña y su confirmación no coinciden.", Datos = null };

                if (claveActual == nuevaClave)

                    return new Solicitud { Estado = false, Mensaje = "La nueva contraseña no puede ser igual a la actual.", Datos = null };

                // Validamos que la contraseña actual sea la correcta (reutilizando el método existente)
                Usuarios? usuarioValidado = await data.ValidarCredencialesAsync(usuario, claveActual);
                
                if (usuarioValidado == null)

                    return new Solicitud { Estado = false, Mensaje = "La contraseña actual es incorrecta.", Datos = null };

                // Cambiamos la contraseña
                bool resultado = await data.CambiarClaveAsync(usuario, nuevaClave);

                if (resultado)
                {
                    return new Solicitud { Estado = true, Mensaje = "Contraseña cambiada exitosamente.", Datos = null };
                }
                else
                {
                    return new Solicitud { Estado = false, Mensaje = "No se pudo cambiar la contraseña en la base de datos.", Datos = null };
                }
            }
            catch (Exception ex)
            {
                return new Solicitud
                {
                    Estado = false,
                    Mensaje = $"Error al cambiar contraseña: {ex.Message}",
                    Datos = null
                };
            }
        }
        public bool RestablecerContrasena(string token, string nuevaContrasena)
        {
            // Simulación: token válido = "TOKEN123"
            if (token == "TOKEN123")
            {
                // Aquí se actualizaría la contraseña del usuario (hash, etc.)
                return true;
            }
            return false;
        }

    }
}
