using System;
using System.Threading.Tasks;
using Data;
using Entities;

namespace Logic
{
    public class L_Alumno
    {
        private readonly D_Alumno data = new();

        public async Task<Solicitud> AgregarAlumnoAsync(Alumno alumno)
        {
            try
            {
                // Validación básica de campos requeridos
                if (string.IsNullOrWhiteSpace(alumno.Nombres) || 
                    string.IsNullOrWhiteSpace(alumno.Apellidos))
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "Nombres y Apellidos son obligatorios.",
                        Datos = null
                    };
                }

                if (alumno.Cedulado && string.IsNullOrWhiteSpace(alumno.Cedula))
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "La Cédula es obligatoria si el alumno es cedulado.",
                        Datos = null
                    };
                }

                if (!alumno.Cedulado)
                {
                    if (string.IsNullOrWhiteSpace(alumno.CedulaRepresentante) ||
                        string.IsNullOrWhiteSpace(alumno.NombresRepresentante) ||
                        string.IsNullOrWhiteSpace(alumno.ApellidosRepresentante))
                    {
                        return new Solicitud
                        {
                            Estado = false,
                            Mensaje = "Los datos del representante (Cédula, Nombres y Apellidos) son obligatorios para alumnos no cedulados.",
                            Datos = null
                        };
                    }
                }

                if (alumno.Genero != "Masculino" && alumno.Genero != "Femenino")
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "El campo de género debe ser estrictamente 'M' o 'F'.",
                        Datos = null
                    };
                }

                // Convertir para que coincida con el ENUM de la base de datos
                alumno.Genero = alumno.Genero == "M" ? "Masculino" : "Femenino";

                bool resultado = await data.AgregarAlumnoAsync(alumno);

                if (resultado)
                {
                    return new Solicitud
                    {
                        Estado = true,
                        Mensaje = "Alumno agregado exitosamente.",
                        Datos = null
                    };
                }
                else
                {
                    return new Solicitud
                    {
                        Estado = false,
                        Mensaje = "No se pudo agregar el alumno a la base de datos.",
                        Datos = null
                    };
                }
            }
            catch (Exception ex)
            {
                return new Solicitud
                {
                    Estado = false,
                    Mensaje = $"Error al agregar alumno: {ex.Message}",
                    Datos = null
                };
            }
        }

        public async Task<System.Collections.Generic.List<Alumno>> ObtenerAlumnosActivosAsync()
        {
            return await data.ObtenerAlumnosActivosAsync();
        }

        public async Task<Solicitud> EditarAlumnoAsync(Alumno alumno)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(alumno.Nombres) || 
                    string.IsNullOrWhiteSpace(alumno.Apellidos))
                {
                    return new Solicitud { Estado = false, Mensaje = "Nombres y Apellidos son obligatorios." };
                }

                if (alumno.Cedulado && string.IsNullOrWhiteSpace(alumno.Cedula))
                {
                    return new Solicitud { Estado = false, Mensaje = "La Cédula es obligatoria si el alumno es cedulado." };
                }

                if (!alumno.Cedulado)
                {
                    if (string.IsNullOrWhiteSpace(alumno.CedulaRepresentante) ||
                        string.IsNullOrWhiteSpace(alumno.NombresRepresentante) ||
                        string.IsNullOrWhiteSpace(alumno.ApellidosRepresentante))
                    {
                        return new Solicitud { Estado = false, Mensaje = "Los datos del representante (Cédula, Nombres y Apellidos) son obligatorios para alumnos no cedulados." };
                    }
                }

                if (alumno.Genero != "Masculino" && alumno.Genero != "Femenino")
                {
                    if (alumno.Genero == "M") alumno.Genero = "Masculino";
                    else if (alumno.Genero == "F") alumno.Genero = "Femenino";
                    else return new Solicitud { Estado = false, Mensaje = "El campo de género debe ser estrictamente 'M' o 'F'." };
                }

                bool resultado = await data.EditarAlumnoAsync(alumno);

                return new Solicitud
                {
                    Estado = resultado,
                    Mensaje = resultado ? "Alumno editado exitosamente." : "No se pudo editar el alumno."
                };
            }
            catch (Exception ex)
            {
                return new Solicitud { Estado = false, Mensaje = $"Error al editar alumno: {ex.Message}" };
            }
        }

        public async Task<bool> EliminarAlumnoAsync(string cedula)
        {
            try
            {
                return await data.EliminarAlumnoAsync(cedula);
            }
            catch
            {
                return false;
            }
        }
    }
}
