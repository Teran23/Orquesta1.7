using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using MySqlConnector;

namespace Data
{
    public class D_Instrumentos : D_conexionDB
    {
        public async Task<List<InstrumentoEstudia>> ObtenerInstrumentosAsync()
        {
            List<InstrumentoEstudia> lista = new();
            try
            {
                using (MySqlConnection conn = await AbrirConexion())
                {
                    // Se usa un INNER JOIN para traer el nombre del instrumento (sin mostrar el ID directamente a la vista)
                    // También se podría hacer un LEFT JOIN con la tabla de préstamos (si existe) o con alumno si tiene idInstrumento
                    // pero para mantenerlo acorde a los requerimientos:
                    string query = @"
                        SELECT 
                            i.idInstrumentoEstudia, 
                            i.idInstrumento, 
                            c.nombre AS NombreInstrumento, 
                            c.descripcion AS DescripcionInstrumento,
                            i.marca, 
                            i.serialInstrumento, 
                            i.estado,
                            CASE 
                                WHEN a.idAlumnos IS NOT NULL THEN CONCAT(a.nombres, ' ', a.apellidos)
                                WHEN d.idDocente IS NOT NULL THEN CONCAT(d.nombres, ' ', d.apellidos)
                                ELSE ''
                            END AS PrestadoAMusico
                        FROM instrumento_estudia i
                        INNER JOIN instrumentos c ON i.idInstrumento = c.idInstrumento
                        LEFT JOIN alumnos a ON i.idInstrumentoEstudia = a.idInstrumentoEstudia
                        LEFT JOIN docentes d ON i.idInstrumentoEstudia = d.idInstrumentoEstudia
                        WHERE i.estado != 'Dado de baja'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lista.Add(new InstrumentoEstudia
                                {
                                    IdInstrumentoEstudia = reader.GetInt32("idInstrumentoEstudia"),
                                    IdInstrumento = reader.GetInt32("idInstrumento"),
                                    NombreInstrumento = reader.IsDBNull(reader.GetOrdinal("NombreInstrumento")) ? "" : reader.GetString("NombreInstrumento"),
                                    DescripcionInstrumento = reader.IsDBNull(reader.GetOrdinal("DescripcionInstrumento")) ? "" : reader.GetString("DescripcionInstrumento"),
                                    Marca = reader.IsDBNull(reader.GetOrdinal("marca")) ? "" : reader.GetString("marca"),
                                    SerialInstrumento = reader.IsDBNull(reader.GetOrdinal("serialInstrumento")) ? "" : reader.GetString("serialInstrumento"),
                                    Estado = reader.IsDBNull(reader.GetOrdinal("estado")) ? "" : reader.GetString("estado"),
                                    PrestadoAMusico = reader.IsDBNull(reader.GetOrdinal("PrestadoAMusico")) ? "" : reader.GetString("PrestadoAMusico")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los instrumentos: " + ex.Message);
            }
            return lista;
        }

        public async Task<bool> AgregarInstrumentoAsync(InstrumentoEstudia instrumento)
        {
            try
            {
                using (MySqlConnection conn = await AbrirConexion())
                {
                    using (MySqlTransaction trans = await conn.BeginTransactionAsync())
                    {
                        try
                        {
                            string query = @"
                                INSERT INTO instrumento_estudia (idInstrumento, marca, serialInstrumento, estado) 
                                VALUES (@idInstrumento, @marca, @serial, @estado)";

                            using (MySqlCommand cmd = new MySqlCommand(query, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@idInstrumento", instrumento.IdInstrumento);
                                cmd.Parameters.AddWithValue("@marca", instrumento.Marca);
                                cmd.Parameters.AddWithValue("@serial", instrumento.SerialInstrumento);
                                cmd.Parameters.AddWithValue("@estado", instrumento.Estado ?? "Disponible");
                                
                                await cmd.ExecuteNonQueryAsync();
                            }
                            await trans.CommitAsync();
                            return true;
                        }
                        catch
                        {
                            await trans.RollbackAsync();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar el instrumento: " + ex.Message);
            }
        }

        public async Task<bool> EditarInstrumentoAsync(InstrumentoEstudia instrumento)
        {
            try
            {
                using (MySqlConnection conn = await AbrirConexion())
                {
                    using (MySqlTransaction trans = await conn.BeginTransactionAsync())
                    {
                        try
                        {
                            string query = @"
                                UPDATE instrumento_estudia 
                                SET idInstrumento = @idInstrumento, 
                                    marca = @marca, 
                                    serialInstrumento = @serial, 
                                    estado = @estado 
                                WHERE idInstrumentoEstudia = @idInstrumentoEstudia";

                            using (MySqlCommand cmd = new MySqlCommand(query, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@idInstrumento", instrumento.IdInstrumento);
                                cmd.Parameters.AddWithValue("@marca", instrumento.Marca);
                                cmd.Parameters.AddWithValue("@serial", instrumento.SerialInstrumento);
                                cmd.Parameters.AddWithValue("@estado", instrumento.Estado);
                                cmd.Parameters.AddWithValue("@idInstrumentoEstudia", instrumento.IdInstrumentoEstudia);
                                
                                await cmd.ExecuteNonQueryAsync();
                            }
                            await trans.CommitAsync();
                            return true;
                        }
                        catch
                        {
                            await trans.RollbackAsync();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar el instrumento: " + ex.Message);
            }
        }

        // Borrado lógico
        public async Task<bool> EliminarInstrumentoAsync(int idInstrumentoEstudia)
        {
            try
            {
                using (MySqlConnection conn = await AbrirConexion())
                {
                    using (MySqlTransaction trans = await conn.BeginTransactionAsync())
                    {
                        try
                        {
                            string query = "UPDATE instrumento_estudia SET estado = 'Dado de baja' WHERE idInstrumentoEstudia = @id";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", idInstrumentoEstudia);
                                await cmd.ExecuteNonQueryAsync();
                            }
                            await trans.CommitAsync();
                            return true;
                        }
                        catch
                        {
                            await trans.RollbackAsync();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al dar de baja el instrumento: " + ex.Message);
            }
        }

        public async Task<bool> ExisteSerialParaOtraMarcaAsync(string serial, string marca, int idInstrumentoEstudiaExcluir = 0)
        {
            try
            {
                using (MySqlConnection conn = await AbrirConexion())
                {
                    string query = @"
                        SELECT COUNT(*) 
                        FROM instrumento_estudia 
                        WHERE serialInstrumento = @serial 
                          AND marca != @marca 
                          AND idInstrumentoEstudia != @excluirId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@serial", serial);
                        cmd.Parameters.AddWithValue("@marca", marca);
                        cmd.Parameters.AddWithValue("@excluirId", idInstrumentoEstudiaExcluir);

                        var result = await cmd.ExecuteScalarAsync();
                        return Convert.ToInt32(result) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar el serial: " + ex.Message);
            }
        }


    }
}
