using System;
using System.Threading.Tasks;
using Data;
using Entities;

namespace Logic
{
    public class L_Docente
    {
        private readonly D_Docente data = new();

        public async Task<Solicitud> AgregarDocenteAsync(Docente docente)
        {
            try
            {
                // Validación básica de campos requeridos
                if (string.IsNullOrWhiteSpace(docente.NroDoc) || 
                    string.IsNullOrWhiteSpace(docente.Nombres) || 
                    string.IsNullOrWhiteSpace(docente.Apellidos))
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "Número de documento, Nombres y Apellidos son obligatorios.",
                        Datos = null
                    };
                }

                bool resultado = await data.AgregarDocenteAsync(docente);

                if (resultado)
                {
                    return new Solicitud
                    {
                        Estado = true,
                        Mensaje = "Docente agregado exitosamente.",
                        Datos = null
                    };
                }
                else
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "No se pudo agregar el docente a la base de datos.",
                        Datos = null
                    };
                }
            }
            catch (Exception ex)
            {
                return new Solicitud
                {
                    Estado = false,
                    Mensaje = $"Error al agregar docente: {ex.Message}",
                    Datos = null
                };
            }
        }

        public async Task<System.Collections.Generic.List<Docente>> ObtenerDocentesActivosAsync()
        {
            return await data.ObtenerDocentesActivosAsync();
        }

        public async Task<Solicitud> EditarDocenteAsync(Docente docente)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(docente.NroDoc) || 
                    string.IsNullOrWhiteSpace(docente.Nombres) || 
                    string.IsNullOrWhiteSpace(docente.Apellidos))
                {
                    return new Solicitud { Estado = false, Mensaje = "Número de documento, Nombres y Apellidos son obligatorios." };
                }

                bool resultado = await data.EditarDocenteAsync(docente);

                return new Solicitud
                {
                    Estado = resultado,
                    Mensaje = resultado ? "Docente editado exitosamente." : "No se pudo editar el docente."
                };
            }
            catch (Exception ex)
            {
                return new Solicitud { Estado = false, Mensaje = $"Error al editar docente: {ex.Message}" };
            }
        }

        public async Task<bool> EliminarDocenteAsync(int idDocente)
        {
            try
            {
                return await data.EliminarDocenteAsync(idDocente);
            }
            catch
            {
                return false;
            }
        }
    }
}
