using System;
using System.Collections.Generic;
using System.Text;
using Data;
using Entities;
using MySqlConnector;

namespace Data
{
    public class D_Usuarios
    {
        private readonly D_conexionDB conexion = new();
        // Método para validar las credenciales del usuario. async y task para que sea asincrono y no bloquee el hilo principal

        public async Task<Usuarios?> ValidarCredencialesAsync(string usuario, string contraseña)
        {
            const string query = @"

               SELECT u.idusuario, u.usuario,u.identificacion, u.clave, r.nombre, u.estado
               FROM usuarios u INNER JOIN roles r ON u.idRol = r.idRol
               WHERE u.usuario = @Usuario AND u.clave = @Contraseña;

            ";
            using (MySqlConnection conexion = await this.conexion.AbrirConexion())
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Usuario", MySqlDbType.VarChar, 150).Value = usuario;
                    comando.Parameters.Add("@Contraseña", MySqlDbType.VarChar, 150).Value = contraseña;

                    using (MySqlDataReader leer = await comando.ExecuteReaderAsync())
                        if (await leer.ReadAsync())
                        {
                            return new Entities.Usuarios
                            {
                                Id = leer.GetInt32("idusuario"),
                                Usuario = leer.GetString("usuario"),
                                Identificacion = leer.GetString("identificacion"),
                                Clave = leer.GetString("clave"),
                                IdRol = leer.GetString("nombre"),
                                Estado = Convert.ToBoolean(leer["estado"]) ? "Activo" : "Inactivo"

                            };
                        }
                }
            }
            return null;
        }

        public async Task<bool> CambiarClaveAsync(string usuario, string nuevaClave)
        {
            const string query = @"
               UPDATE usuarios 
               SET clave = @NuevaClave 
               WHERE usuario = @Usuario;
            ";
            using (MySqlConnection conexion = await this.conexion.AbrirConexion())
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.Add("@Usuario", MySqlDbType.VarChar, 150).Value = usuario;
                    comando.Parameters.Add("@NuevaClave", MySqlDbType.VarChar, 150).Value = nuevaClave;

                    int filasAfectadas = await comando.ExecuteNonQueryAsync();
                    return filasAfectadas > 0;
                }
            }
        }
    }
}
