using System;
using System.Threading.Tasks;
using MySqlConnector;
using Entities;

namespace Data
{
    public class D_Docente
    {
        private readonly D_conexionDB conexion = new();

        public async Task<bool> AgregarDocenteAsync(Docente docente)
        {
            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlTransaction tx = await con.BeginTransactionAsync();

            try
            {
                // 1. Insertar en ubicacion
                if (!string.IsNullOrWhiteSpace(docente.Direccion))
                {
                    const string sqlUbicacion = @"
                        INSERT INTO ubicacion (direccion) VALUES (@Direccion);
                        SELECT LAST_INSERT_ID();";
                    using var cmdUbicacion = new MySqlCommand(sqlUbicacion, con, tx);
                    cmdUbicacion.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = docente.Direccion;
                    docente.IdUbicacion = Convert.ToInt32(await cmdUbicacion.ExecuteScalarAsync());
                }

                // 2. Insertar en telefonos
                if (!string.IsNullOrWhiteSpace(docente.Telefono))
                {
                    const string sqlTelefono = @"
                        INSERT INTO telefonos (telefono) VALUES (@Telefono);
                        SELECT LAST_INSERT_ID();";
                    using var cmdTelefono = new MySqlCommand(sqlTelefono, con, tx);
                    cmdTelefono.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = docente.Telefono;
                    docente.IdTelefonos = Convert.ToInt32(await cmdTelefono.ExecuteScalarAsync());
                }

                // 3. Insertar en correos
                if (!string.IsNullOrWhiteSpace(docente.Correo))
                {
                    const string sqlCorreo = @"
                        INSERT INTO correos (correo) VALUES (@Correo);
                        SELECT LAST_INSERT_ID();";
                    using var cmdCorreo = new MySqlCommand(sqlCorreo, con, tx);
                    cmdCorreo.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = docente.Correo;
                    docente.IdCorreos = Convert.ToInt32(await cmdCorreo.ExecuteScalarAsync());
                }

                // 3.5 Insertar en instrumento_estudia
                if (docente.IdInstrumento.HasValue && docente.IdInstrumento.Value > 0)
                {
                    const string sqlInst = @"
                        INSERT INTO instrumento_estudia (idInstrumento, estado)
                        VALUES (@IdInstrumento, 'Prestado');
                        SELECT LAST_INSERT_ID();";
                    using var cmdInst = new MySqlCommand(sqlInst, con, tx);
                    cmdInst.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = docente.IdInstrumento.Value;
                    docente.IdInstrumentoEstudia = Convert.ToInt32(await cmdInst.ExecuteScalarAsync());
                }

                // 4. Insertar Docente
                const string sqlDocente = @"
                    INSERT INTO docentes 
                    (tipoDocumento, NroDoc, nombres, apellidos, fechaNacimiento, idCargo, estado, idUbicacion, idTelefonos, idCorreos, idInstrumento, idInstrumentoEstudia)
                    VALUES 
                    (@TipoDocumento, @NroDoc, @Nombres, @Apellidos, @FechaNacimiento, @IdCargo, @Estado, @IdUbicacion, @IdTelefonos, @IdCorreos, @IdInstrumento, @IdInstrumentoEstudia);
                    SELECT LAST_INSERT_ID();";

                using var cmdDocente = new MySqlCommand(sqlDocente, con, tx);
                cmdDocente.Parameters.Add("@TipoDocumento", MySqlDbType.VarChar, 50).Value = docente.TipoDocumento;
                cmdDocente.Parameters.Add("@NroDoc", MySqlDbType.VarChar, 20).Value = docente.NroDoc;
                cmdDocente.Parameters.Add("@Nombres", MySqlDbType.VarChar, 100).Value = docente.Nombres;
                cmdDocente.Parameters.Add("@Apellidos", MySqlDbType.VarChar, 100).Value = docente.Apellidos;
                cmdDocente.Parameters.Add("@FechaNacimiento", MySqlDbType.Date).Value = docente.FechaNacimiento;
                cmdDocente.Parameters.Add("@IdCargo", MySqlDbType.Int32).Value = (docente.IdCargo.HasValue && docente.IdCargo.Value > 0) ? (object)docente.IdCargo.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@Estado", MySqlDbType.VarChar, 50).Value = docente.Estado;
                cmdDocente.Parameters.Add("@IdUbicacion", MySqlDbType.Int32).Value = (docente.IdUbicacion.HasValue && docente.IdUbicacion.Value > 0) ? (object)docente.IdUbicacion.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdTelefonos", MySqlDbType.Int32).Value = (docente.IdTelefonos.HasValue && docente.IdTelefonos.Value > 0) ? (object)docente.IdTelefonos.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdCorreos", MySqlDbType.Int32).Value = (docente.IdCorreos.HasValue && docente.IdCorreos.Value > 0) ? (object)docente.IdCorreos.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = (docente.IdInstrumento.HasValue && docente.IdInstrumento.Value > 0) ? (object)docente.IdInstrumento.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdInstrumentoEstudia", MySqlDbType.Int32).Value = (docente.IdInstrumentoEstudia.HasValue && docente.IdInstrumentoEstudia.Value > 0) ? (object)docente.IdInstrumentoEstudia.Value : DBNull.Value;

                docente.IdDocente = Convert.ToInt32(await cmdDocente.ExecuteScalarAsync());

                await tx.CommitAsync();
                return docente.IdDocente > 0;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<System.Collections.Generic.List<Docente>> ObtenerDocentesActivosAsync()
        {
            var lista = new System.Collections.Generic.List<Docente>();
            const string query = @"
                SELECT 
                    d.idDocente, d.tipoDocumento, d.NroDoc, d.nombres, d.apellidos, d.fechaNacimiento, d.idCargo, d.estado,
                    d.idUbicacion, d.idTelefonos, d.idCorreos, d.idInstrumento, d.idInstrumentoEstudia,
                    u.direccion,
                    t.telefono,
                    c.correo
                FROM docentes d
                LEFT JOIN ubicacion u ON d.idUbicacion = u.idUbicacion
                LEFT JOIN telefonos t ON d.idTelefonos = t.idTelefonos
                LEFT JOIN correos c ON d.idCorreos = c.idCorreos
                WHERE d.estado = 'Activo';";

            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlCommand comando = new MySqlCommand(query, con);
            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Docente
                {
                    IdDocente = reader.GetInt32("idDocente"),
                    TipoDocumento = reader.IsDBNull(reader.GetOrdinal("tipoDocumento")) ? "" : reader.GetString("tipoDocumento"),
                    NroDoc = reader.IsDBNull(reader.GetOrdinal("NroDoc")) ? "" : reader.GetString("NroDoc"),
                    Nombres = reader.IsDBNull(reader.GetOrdinal("nombres")) ? "" : reader.GetString("nombres"),
                    Apellidos = reader.IsDBNull(reader.GetOrdinal("apellidos")) ? "" : reader.GetString("apellidos"),
                    FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("fechaNacimiento")) ? DateTime.MinValue : reader.GetDateTime("fechaNacimiento"),
                    IdCargo = reader.IsDBNull(reader.GetOrdinal("idCargo")) ? (int?)null : reader.GetInt32("idCargo"),
                    Estado = reader.IsDBNull(reader.GetOrdinal("estado")) ? "" : reader.GetString("estado"),
                    IdUbicacion = reader.IsDBNull(reader.GetOrdinal("idUbicacion")) ? (int?)null : reader.GetInt32("idUbicacion"),
                    IdTelefonos = reader.IsDBNull(reader.GetOrdinal("idTelefonos")) ? (int?)null : reader.GetInt32("idTelefonos"),
                    IdCorreos = reader.IsDBNull(reader.GetOrdinal("idCorreos")) ? (int?)null : reader.GetInt32("idCorreos"),
                    IdInstrumentoEstudia = reader.IsDBNull(reader.GetOrdinal("idInstrumentoEstudia")) ? (int?)null : reader.GetInt32("idInstrumentoEstudia"),
                    IdInstrumento = reader.IsDBNull(reader.GetOrdinal("idInstrumento")) ? (int?)null : reader.GetInt32("idInstrumento"),

                    Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? "" : reader.GetString("direccion"),
                    Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? "" : reader.GetString("telefono"),
                    Correo = reader.IsDBNull(reader.GetOrdinal("correo")) ? "" : reader.GetString("correo")
                });
            }
            return lista;
        }

        public async Task<bool> EditarDocenteAsync(Docente docente)
        {
            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlTransaction tx = await con.BeginTransactionAsync();

            try
            {
                // 1. Actualizar o insertar ubicacion
                if (!string.IsNullOrWhiteSpace(docente.Direccion))
                {
                    if (docente.IdUbicacion.HasValue && docente.IdUbicacion.Value > 0)
                    {
                        const string sqlUpdUbicacion = "UPDATE ubicacion SET direccion = @Direccion WHERE idUbicacion = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdUbicacion, con, tx);
                        cmd.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = docente.Direccion;
                        cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = docente.IdUbicacion.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsUbicacion = "INSERT INTO ubicacion (direccion) VALUES (@Direccion); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsUbicacion, con, tx);
                        cmd.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = docente.Direccion;
                        docente.IdUbicacion = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 2. Actualizar o insertar telefonos
                if (!string.IsNullOrWhiteSpace(docente.Telefono))
                {
                    if (docente.IdTelefonos.HasValue && docente.IdTelefonos.Value > 0)
                    {
                        const string sqlUpdTelefono = "UPDATE telefonos SET telefono = @Telefono WHERE idTelefonos = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdTelefono, con, tx);
                        cmd.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = docente.Telefono;
                        cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = docente.IdTelefonos.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsTelefono = "INSERT INTO telefonos (telefono) VALUES (@Telefono); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsTelefono, con, tx);
                        cmd.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = docente.Telefono;
                        docente.IdTelefonos = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 3. Actualizar o insertar correos
                if (!string.IsNullOrWhiteSpace(docente.Correo))
                {
                    if (docente.IdCorreos.HasValue && docente.IdCorreos.Value > 0)
                    {
                        const string sqlUpdCorreo = "UPDATE correos SET correo = @Correo WHERE idCorreos = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdCorreo, con, tx);
                        cmd.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = docente.Correo;
                        cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = docente.IdCorreos.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsCorreo = "INSERT INTO correos (correo) VALUES (@Correo); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsCorreo, con, tx);
                        cmd.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = docente.Correo;
                        docente.IdCorreos = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 3.5 Actualizar o insertar en instrumento_estudia
                if (docente.IdInstrumento.HasValue && docente.IdInstrumento.Value > 0)
                {
                    if (docente.IdInstrumentoEstudia.HasValue && docente.IdInstrumentoEstudia.Value > 0)
                    {
                        const string sqlUpdInst = "UPDATE instrumento_estudia SET idInstrumento = @IdInstrumento WHERE idInstrumentoEstudia = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdInst, con, tx);
                        cmd.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = docente.IdInstrumento.Value;
                        cmd.Parameters.Add("@Id",            MySqlDbType.Int32).Value = docente.IdInstrumentoEstudia.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsInst = "INSERT INTO instrumento_estudia (idInstrumento, estado) VALUES (@IdInstrumento, 'Prestado'); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsInst, con, tx);
                        cmd.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = docente.IdInstrumento.Value;
                        docente.IdInstrumentoEstudia = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                const string sqlDocente = @"
                    UPDATE docentes SET 
                        tipoDocumento = @TipoDocumento, 
                        NroDoc = @NroDoc, 
                        nombres = @Nombres, 
                        apellidos = @Apellidos, 
                        fechaNacimiento = @FechaNacimiento, 
                        idCargo = @IdCargo, 
                        estado = @Estado, 
                        idUbicacion = @IdUbicacion, 
                        idTelefonos = @IdTelefonos, 
                        idCorreos = @IdCorreos, 
                        idInstrumento = @IdInstrumento,
                        idInstrumentoEstudia = @IdInstrumentoEstudia
                    WHERE idDocente = @IdDocente;";

                using var cmdDocente = new MySqlCommand(sqlDocente, con, tx);
                cmdDocente.Parameters.Add("@IdDocente", MySqlDbType.Int32).Value = docente.IdDocente;
                cmdDocente.Parameters.Add("@TipoDocumento", MySqlDbType.VarChar, 50).Value = docente.TipoDocumento;
                cmdDocente.Parameters.Add("@NroDoc", MySqlDbType.VarChar, 20).Value = docente.NroDoc;
                cmdDocente.Parameters.Add("@Nombres", MySqlDbType.VarChar, 100).Value = docente.Nombres;
                cmdDocente.Parameters.Add("@Apellidos", MySqlDbType.VarChar, 100).Value = docente.Apellidos;
                cmdDocente.Parameters.Add("@FechaNacimiento", MySqlDbType.Date).Value = docente.FechaNacimiento;
                cmdDocente.Parameters.Add("@IdCargo", MySqlDbType.Int32).Value = (docente.IdCargo.HasValue && docente.IdCargo.Value > 0) ? (object)docente.IdCargo.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@Estado", MySqlDbType.VarChar, 50).Value = docente.Estado;
                cmdDocente.Parameters.Add("@IdUbicacion", MySqlDbType.Int32).Value = (docente.IdUbicacion.HasValue && docente.IdUbicacion.Value > 0) ? (object)docente.IdUbicacion.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdTelefonos", MySqlDbType.Int32).Value = (docente.IdTelefonos.HasValue && docente.IdTelefonos.Value > 0) ? (object)docente.IdTelefonos.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdCorreos", MySqlDbType.Int32).Value = (docente.IdCorreos.HasValue && docente.IdCorreos.Value > 0) ? (object)docente.IdCorreos.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = (docente.IdInstrumento.HasValue && docente.IdInstrumento.Value > 0) ? (object)docente.IdInstrumento.Value : DBNull.Value;
                cmdDocente.Parameters.Add("@IdInstrumentoEstudia", MySqlDbType.Int32).Value = (docente.IdInstrumentoEstudia.HasValue && docente.IdInstrumentoEstudia.Value > 0) ? (object)docente.IdInstrumentoEstudia.Value : DBNull.Value;

                int filasAfectadas = await cmdDocente.ExecuteNonQueryAsync();

                await tx.CommitAsync();
                return filasAfectadas > 0;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> EliminarDocenteAsync(int idDocente)
        {
            const string query = "UPDATE docentes SET estado = 'Inactivo' WHERE idDocente = @IdDocente;";
            
            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlCommand comando = new MySqlCommand(query, con);
            comando.Parameters.Add("@IdDocente", MySqlDbType.Int32).Value = idDocente;
            int filasAfectadas = await comando.ExecuteNonQueryAsync();
            return filasAfectadas > 0;
        }
    }
}
