using System;
using System.Threading.Tasks;
using MySqlConnector;
using Entities;

namespace Data
{
    public class D_Alumno
    {
        private readonly D_conexionDB conexion = new();

        // ══════════════════════════════════════════════════════════
        //  AGREGAR — con transacción para insertar en tablas FK
        // ══════════════════════════════════════════════════════════
        public async Task<bool> AgregarAlumnoAsync(Alumno alumno)
        {
            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlTransaction tx = await con.BeginTransactionAsync();

            try
            {
                // 1. Insertar en ubicacion
                if (!string.IsNullOrWhiteSpace(alumno.Direccion))
                {
                    const string sqlUbicacion = @"
                        INSERT INTO ubicacion (direccion) VALUES (@Direccion);
                        SELECT LAST_INSERT_ID();";
                    using var cmdUbicacion = new MySqlCommand(sqlUbicacion, con, tx);
                    cmdUbicacion.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = alumno.Direccion;
                    alumno.IdUbicacion = Convert.ToInt32(await cmdUbicacion.ExecuteScalarAsync());
                }

                // 2. Insertar en parentesco
                if (!string.IsNullOrWhiteSpace(alumno.CedulaRepresentante))
                {
                    // Verificar si ya existe con esa cédula para no violar la restricción UNIQUE
                    const string sqlGetParentesco = "SELECT idParentesco FROM parentesco WHERE cedulaRepresentante = @CedulaRep;";
                    using var cmdGet = new MySqlCommand(sqlGetParentesco, con, tx);
                    cmdGet.Parameters.Add("@CedulaRep", MySqlDbType.VarChar, 20).Value = alumno.CedulaRepresentante;
                    var existingId = await cmdGet.ExecuteScalarAsync();
                    if (existingId != null && existingId != DBNull.Value)
                    {
                        alumno.IdParentesco = Convert.ToInt32(existingId);
                        // Actualizar datos del representante por si cambiaron
                        const string sqlUpdParentesco = @"
                            UPDATE parentesco SET 
                                parentesco = @Parentesco,
                                nombresRepresentante = @NombresRep,
                                apellidosRepresentante = @ApellidosRep
                            WHERE idParentesco = @Id;";
                        using var cmdUpd = new MySqlCommand(sqlUpdParentesco, con, tx);
                        cmdUpd.Parameters.Add("@Parentesco", MySqlDbType.Enum).Value = alumno.Parentesco;
                        cmdUpd.Parameters.Add("@NombresRep", MySqlDbType.VarChar, 150).Value = alumno.NombresRepresentante;
                        cmdUpd.Parameters.Add("@ApellidosRep", MySqlDbType.VarChar, 150).Value = alumno.ApellidosRepresentante;
                        cmdUpd.Parameters.Add("@Id", MySqlDbType.Int32).Value = alumno.IdParentesco.Value;
                        await cmdUpd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlParentesco = @"
                            INSERT INTO parentesco (parentesco, cedulaRepresentante, nombresRepresentante, apellidosRepresentante)
                            VALUES (@Parentesco, @CedulaRep, @NombresRep, @ApellidosRep);
                            SELECT LAST_INSERT_ID();";
                        using var cmdParentesco = new MySqlCommand(sqlParentesco, con, tx);
                        cmdParentesco.Parameters.Add("@Parentesco",   MySqlDbType.Enum).Value         = alumno.Parentesco;
                        cmdParentesco.Parameters.Add("@CedulaRep",    MySqlDbType.VarChar, 20).Value  = alumno.CedulaRepresentante;
                        cmdParentesco.Parameters.Add("@NombresRep",   MySqlDbType.VarChar, 150).Value = alumno.NombresRepresentante;
                        cmdParentesco.Parameters.Add("@ApellidosRep", MySqlDbType.VarChar, 150).Value = alumno.ApellidosRepresentante;
                        alumno.IdParentesco = Convert.ToInt32(await cmdParentesco.ExecuteScalarAsync());
                    }
                }

                // 3. Insertar en telefonos
                if (!string.IsNullOrWhiteSpace(alumno.Telefono))
                {
                    const string sqlTelefono = @"
                        INSERT INTO telefonos (telefono) VALUES (@Telefono);
                        SELECT LAST_INSERT_ID();";
                    using var cmdTelefono = new MySqlCommand(sqlTelefono, con, tx);
                    cmdTelefono.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = alumno.Telefono;
                    alumno.IdTelefonos = Convert.ToInt32(await cmdTelefono.ExecuteScalarAsync());
                }

                // 4. Insertar en correos
                if (!string.IsNullOrWhiteSpace(alumno.Correo))
                {
                    const string sqlCorreo = @"
                        INSERT INTO correos (correo) VALUES (@Correo);
                        SELECT LAST_INSERT_ID();";
                    using var cmdCorreo = new MySqlCommand(sqlCorreo, con, tx);
                    cmdCorreo.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = alumno.Correo;
                    alumno.IdCorreos = Convert.ToInt32(await cmdCorreo.ExecuteScalarAsync());
                }

                // 4.5 Insertar en instrumento_estudia
                if (alumno.IdInstrumento.HasValue && alumno.IdInstrumento.Value > 0)
                {
                    const string sqlInst = @"
                        INSERT INTO instrumento_estudia (idInstrumento, estado)
                        VALUES (@IdInstrumento, 'Prestado');
                        SELECT LAST_INSERT_ID();";
                    using var cmdInst = new MySqlCommand(sqlInst, con, tx);
                    cmdInst.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = alumno.IdInstrumento.Value;
                    alumno.IdInstrumentoEstudia = Convert.ToInt32(await cmdInst.ExecuteScalarAsync());
                }

                // 5. Insertar el alumno principal con los IDs obtenidos
                const string sqlAlumno = @"
                    INSERT INTO alumnos
                        (cedulado, cedula, nombres, apellidos, genero, fechaNacimiento, estado,
                         idUbicacion, idParentesco, idTelefonos, idCorreos, idInstrumentoEstudia)
                    VALUES
                        (@Cedulado, @Cedula, @Nombres, @Apellidos, @Genero, @FechaNacimiento, @Estado,
                         @IdUbicacion, @IdParentesco, @IdTelefonos, @IdCorreos, @IdInstrumento);
                    SELECT LAST_INSERT_ID();";

                using var cmdAlumno = new MySqlCommand(sqlAlumno, con, tx);
                cmdAlumno.Parameters.Add("@Cedulado",        MySqlDbType.Byte).Value           = alumno.Cedulado ? 1 : 0;
                cmdAlumno.Parameters.Add("@Cedula",          MySqlDbType.VarChar, 20).Value    = alumno.Cedulado ? (object)alumno.Cedula : DBNull.Value;
                cmdAlumno.Parameters.Add("@Nombres",         MySqlDbType.VarChar, 100).Value   = alumno.Nombres;
                cmdAlumno.Parameters.Add("@Apellidos",       MySqlDbType.VarChar, 100).Value   = alumno.Apellidos;
                cmdAlumno.Parameters.Add("@Genero",          MySqlDbType.VarChar, 50).Value    = alumno.Genero;
                cmdAlumno.Parameters.Add("@FechaNacimiento", MySqlDbType.Date).Value           = alumno.FechaNacimiento;
                cmdAlumno.Parameters.Add("@Estado",          MySqlDbType.VarChar, 50).Value    = alumno.Estado;
                cmdAlumno.Parameters.Add("@IdUbicacion",     MySqlDbType.Int32).Value          =
                    (alumno.IdUbicacion.HasValue  && alumno.IdUbicacion.Value  > 0) ? (object)alumno.IdUbicacion.Value  : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdParentesco",    MySqlDbType.Int32).Value          =
                    (alumno.IdParentesco.HasValue && alumno.IdParentesco.Value > 0) ? (object)alumno.IdParentesco.Value : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdTelefonos",     MySqlDbType.Int32).Value          =
                    (alumno.IdTelefonos.HasValue  && alumno.IdTelefonos.Value  > 0) ? (object)alumno.IdTelefonos.Value  : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdCorreos",       MySqlDbType.Int32).Value          =
                    (alumno.IdCorreos.HasValue    && alumno.IdCorreos.Value    > 0) ? (object)alumno.IdCorreos.Value    : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdInstrumento",   MySqlDbType.Int32).Value          =
                    (alumno.IdInstrumentoEstudia.HasValue && alumno.IdInstrumentoEstudia.Value > 0) ? (object)alumno.IdInstrumentoEstudia.Value : DBNull.Value;

                alumno.IdAlumnos = Convert.ToInt32(await cmdAlumno.ExecuteScalarAsync());

                await tx.CommitAsync();
                return alumno.IdAlumnos > 0;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // ══════════════════════════════════════════════════════════
        //  EDITAR — con transacción para actualizar tablas FK
        // ══════════════════════════════════════════════════════════
        public async Task<bool> EditarAlumnoAsync(Alumno alumno)
        {
            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlTransaction tx = await con.BeginTransactionAsync();

            try
            {
                // 1. Actualizar o insertar ubicacion
                if (!string.IsNullOrWhiteSpace(alumno.Direccion))
                {
                    if (alumno.IdUbicacion.HasValue && alumno.IdUbicacion.Value > 0)
                    {
                        const string sqlUpdUbicacion = "UPDATE ubicacion SET direccion = @Direccion WHERE idUbicacion = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdUbicacion, con, tx);
                        cmd.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = alumno.Direccion;
                        cmd.Parameters.Add("@Id",        MySqlDbType.Int32).Value        = alumno.IdUbicacion.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsUbicacion = "INSERT INTO ubicacion (direccion) VALUES (@Direccion); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsUbicacion, con, tx);
                        cmd.Parameters.Add("@Direccion", MySqlDbType.VarChar, 255).Value = alumno.Direccion;
                        alumno.IdUbicacion = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 2. Actualizar o insertar parentesco
                if (!string.IsNullOrWhiteSpace(alumno.CedulaRepresentante))
                {
                    if (alumno.IdParentesco.HasValue && alumno.IdParentesco.Value > 0)
                    {
                        const string sqlUpdParentesco = @"
                            UPDATE parentesco SET
                                parentesco              = @Parentesco,
                                cedulaRepresentante     = @CedulaRep,
                                nombresRepresentante    = @NombresRep,
                                apellidosRepresentante = @ApellidosRep
                            WHERE idParentesco = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdParentesco, con, tx);
                        cmd.Parameters.Add("@Parentesco",   MySqlDbType.Enum).Value         = alumno.Parentesco;
                        cmd.Parameters.Add("@CedulaRep",    MySqlDbType.VarChar, 20).Value  = alumno.CedulaRepresentante;
                        cmd.Parameters.Add("@NombresRep",   MySqlDbType.VarChar, 150).Value = alumno.NombresRepresentante;
                        cmd.Parameters.Add("@ApellidosRep", MySqlDbType.VarChar, 150).Value = alumno.ApellidosRepresentante;
                        cmd.Parameters.Add("@Id",           MySqlDbType.Int32).Value        = alumno.IdParentesco.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        // Verificar si ya existe con esa cédula
                        const string sqlGetParentesco = "SELECT idParentesco FROM parentesco WHERE cedulaRepresentante = @CedulaRep;";
                        using var cmdGet = new MySqlCommand(sqlGetParentesco, con, tx);
                        cmdGet.Parameters.Add("@CedulaRep", MySqlDbType.VarChar, 20).Value = alumno.CedulaRepresentante;
                        var existingId = await cmdGet.ExecuteScalarAsync();
                        if (existingId != null && existingId != DBNull.Value)
                        {
                            alumno.IdParentesco = Convert.ToInt32(existingId);
                            // Actualizar por si acaso
                            const string sqlUpdParentesco = @"
                                UPDATE parentesco SET 
                                    parentesco = @Parentesco,
                                    nombresRepresentante = @NombresRep,
                                    apellidosRepresentante = @ApellidosRep
                                WHERE idParentesco = @Id;";
                            using var cmdUpd = new MySqlCommand(sqlUpdParentesco, con, tx);
                            cmdUpd.Parameters.Add("@Parentesco", MySqlDbType.Enum).Value = alumno.Parentesco;
                            cmdUpd.Parameters.Add("@NombresRep", MySqlDbType.VarChar, 150).Value = alumno.NombresRepresentante;
                            cmdUpd.Parameters.Add("@ApellidosRep", MySqlDbType.VarChar, 150).Value = alumno.ApellidosRepresentante;
                            cmdUpd.Parameters.Add("@Id", MySqlDbType.Int32).Value = alumno.IdParentesco.Value;
                            await cmdUpd.ExecuteNonQueryAsync();
                        }
                        else
                        {
                            const string sqlInsParentesco = @"
                                INSERT INTO parentesco (parentesco, cedulaRepresentante, nombresRepresentante, apellidosRepresentante)
                                VALUES (@Parentesco, @CedulaRep, @NombresRep, @ApellidosRep);
                                SELECT LAST_INSERT_ID();";
                            using var cmd = new MySqlCommand(sqlInsParentesco, con, tx);
                            cmd.Parameters.Add("@Parentesco",   MySqlDbType.Enum).Value         = alumno.Parentesco;
                            cmd.Parameters.Add("@CedulaRep",    MySqlDbType.VarChar, 20).Value  = alumno.CedulaRepresentante;
                            cmd.Parameters.Add("@NombresRep",   MySqlDbType.VarChar, 150).Value = alumno.NombresRepresentante;
                            cmd.Parameters.Add("@ApellidosRep", MySqlDbType.VarChar, 150).Value = alumno.ApellidosRepresentante;
                            alumno.IdParentesco = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                        }
                    }
                }

                // 3. Actualizar o insertar telefonos
                if (!string.IsNullOrWhiteSpace(alumno.Telefono))
                {
                    if (alumno.IdTelefonos.HasValue && alumno.IdTelefonos.Value > 0)
                    {
                        const string sqlUpdTelefono = "UPDATE telefonos SET telefono = @Telefono WHERE idTelefonos = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdTelefono, con, tx);
                        cmd.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = alumno.Telefono;
                        cmd.Parameters.Add("@Id",       MySqlDbType.Int32).Value       = alumno.IdTelefonos.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsTelefono = "INSERT INTO telefonos (telefono) VALUES (@Telefono); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsTelefono, con, tx);
                        cmd.Parameters.Add("@Telefono", MySqlDbType.VarChar, 50).Value = alumno.Telefono;
                        alumno.IdTelefonos = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 4. Actualizar o insertar correos
                if (!string.IsNullOrWhiteSpace(alumno.Correo))
                {
                    if (alumno.IdCorreos.HasValue && alumno.IdCorreos.Value > 0)
                    {
                        const string sqlUpdCorreo = "UPDATE correos SET correo = @Correo WHERE idCorreos = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdCorreo, con, tx);
                        cmd.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = alumno.Correo;
                        cmd.Parameters.Add("@Id",     MySqlDbType.Int32).Value       = alumno.IdCorreos.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsCorreo = "INSERT INTO correos (correo) VALUES (@Correo); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsCorreo, con, tx);
                        cmd.Parameters.Add("@Correo", MySqlDbType.VarChar, 50).Value = alumno.Correo;
                        alumno.IdCorreos = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 4.5 Actualizar o insertar en instrumento_estudia
                if (alumno.IdInstrumento.HasValue && alumno.IdInstrumento.Value > 0)
                {
                    if (alumno.IdInstrumentoEstudia.HasValue && alumno.IdInstrumentoEstudia.Value > 0)
                    {
                        const string sqlUpdInst = "UPDATE instrumento_estudia SET idInstrumento = @IdInstrumento WHERE idInstrumentoEstudia = @Id;";
                        using var cmd = new MySqlCommand(sqlUpdInst, con, tx);
                        cmd.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = alumno.IdInstrumento.Value;
                        cmd.Parameters.Add("@Id",            MySqlDbType.Int32).Value = alumno.IdInstrumentoEstudia.Value;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        const string sqlInsInst = "INSERT INTO instrumento_estudia (idInstrumento, estado) VALUES (@IdInstrumento, 'Prestado'); SELECT LAST_INSERT_ID();";
                        using var cmd = new MySqlCommand(sqlInsInst, con, tx);
                        cmd.Parameters.Add("@IdInstrumento", MySqlDbType.Int32).Value = alumno.IdInstrumento.Value;
                        alumno.IdInstrumentoEstudia = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }

                // 5. Actualizar el alumno principal
                const string sqlAlumno = @"
                    UPDATE alumnos SET
                        cedulado        = @Cedulado,
                        cedula          = @Cedula,
                        nombres         = @Nombres,
                        apellidos       = @Apellidos,
                        genero          = @Genero,
                        fechaNacimiento = @FechaNacimiento,
                        estado          = @Estado,
                        idUbicacion     = @IdUbicacion,
                        idParentesco    = @IdParentesco,
                        idTelefonos     = @IdTelefonos,
                        idCorreos       = @IdCorreos,
                        idInstrumentoEstudia = @IdInstrumento
                    WHERE idAlumnos = @IdAlumnos;";

                using var cmdAlumno = new MySqlCommand(sqlAlumno, con, tx);
                cmdAlumno.Parameters.Add("@Cedulado",        MySqlDbType.Byte).Value           = alumno.Cedulado ? 1 : 0;
                cmdAlumno.Parameters.Add("@Cedula",          MySqlDbType.VarChar, 20).Value    = alumno.Cedulado ? (object)alumno.Cedula : DBNull.Value;
                cmdAlumno.Parameters.Add("@Nombres",         MySqlDbType.VarChar, 100).Value   = alumno.Nombres;
                cmdAlumno.Parameters.Add("@Apellidos",       MySqlDbType.VarChar, 100).Value   = alumno.Apellidos;
                cmdAlumno.Parameters.Add("@Genero",          MySqlDbType.VarChar, 50).Value    = alumno.Genero;
                cmdAlumno.Parameters.Add("@FechaNacimiento", MySqlDbType.Date).Value           = alumno.FechaNacimiento;
                cmdAlumno.Parameters.Add("@Estado",          MySqlDbType.VarChar, 50).Value    = alumno.Estado;
                cmdAlumno.Parameters.Add("@IdUbicacion",     MySqlDbType.Int32).Value          =
                    (alumno.IdUbicacion.HasValue  && alumno.IdUbicacion.Value  > 0) ? (object)alumno.IdUbicacion.Value  : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdParentesco",    MySqlDbType.Int32).Value          =
                    (alumno.IdParentesco.HasValue && alumno.IdParentesco.Value > 0) ? (object)alumno.IdParentesco.Value : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdTelefonos",     MySqlDbType.Int32).Value          =
                    (alumno.IdTelefonos.HasValue  && alumno.IdTelefonos.Value  > 0) ? (object)alumno.IdTelefonos.Value  : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdCorreos",       MySqlDbType.Int32).Value          =
                    (alumno.IdCorreos.HasValue    && alumno.IdCorreos.Value    > 0) ? (object)alumno.IdCorreos.Value    : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdInstrumento",   MySqlDbType.Int32).Value          =
                    (alumno.IdInstrumentoEstudia.HasValue && alumno.IdInstrumentoEstudia.Value > 0) ? (object)alumno.IdInstrumentoEstudia.Value : DBNull.Value;
                cmdAlumno.Parameters.Add("@IdAlumnos",       MySqlDbType.Int32).Value          = alumno.IdAlumnos;

                int filas = await cmdAlumno.ExecuteNonQueryAsync();

                await tx.CommitAsync();
                return filas > 0;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // ══════════════════════════════════════════════════════════
        //  OBTENER ACTIVOS
        // ══════════════════════════════════════════════════════════
        public async Task<System.Collections.Generic.List<Alumno>> ObtenerAlumnosActivosAsync()
        {
            var lista = new System.Collections.Generic.List<Alumno>();
            const string query = @"
                SELECT 
                    a.idAlumnos, a.cedulado, a.cedula, a.nombres, a.apellidos, a.genero, a.fechaNacimiento, a.estado,
                    a.idUbicacion, a.idParentesco, a.idTelefonos, a.idCorreos, a.idInstrumentoEstudia,
                    u.direccion,
                    p.parentesco, p.cedulaRepresentante, p.nombresRepresentante, p.apellidosRepresentante,
                    t.telefono,
                    c.correo,
                    ie.idInstrumento
                FROM alumnos a
                LEFT JOIN ubicacion u ON a.idUbicacion = u.idUbicacion
                LEFT JOIN parentesco p ON a.idParentesco = p.idParentesco
                LEFT JOIN telefonos t ON a.idTelefonos = t.idTelefonos
                LEFT JOIN correos c ON a.idCorreos = c.idCorreos
                LEFT JOIN instrumento_estudia ie ON a.idInstrumentoEstudia = ie.idInstrumentoEstudia
                WHERE a.estado = 'Activo';";

            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlCommand comando = new MySqlCommand(query, con);
            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Alumno
                {
                    IdAlumnos       = reader.GetInt32("idAlumnos"),
                    Cedulado        = reader.GetByte("cedulado") == 1,
                    Cedula          = reader.IsDBNull(reader.GetOrdinal("cedula"))          ? "" : reader.GetString("cedula"),
                    Nombres         = reader.IsDBNull(reader.GetOrdinal("nombres"))         ? "" : reader.GetString("nombres"),
                    Apellidos       = reader.IsDBNull(reader.GetOrdinal("apellidos"))       ? "" : reader.GetString("apellidos"),
                    Genero          = reader.IsDBNull(reader.GetOrdinal("genero"))          ? "" : reader.GetString("genero"),
                    FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("fechaNacimiento")) ? DateTime.MinValue : reader.GetDateTime("fechaNacimiento"),
                    Estado          = reader.IsDBNull(reader.GetOrdinal("estado"))          ? "" : reader.GetString("estado"),
                    IdUbicacion     = reader.IsDBNull(reader.GetOrdinal("idUbicacion"))     ? (int?)null : reader.GetInt32("idUbicacion"),
                    IdParentesco    = reader.IsDBNull(reader.GetOrdinal("idParentesco"))    ? (int?)null : reader.GetInt32("idParentesco"),
                    IdTelefonos     = reader.IsDBNull(reader.GetOrdinal("idTelefonos"))     ? (int?)null : reader.GetInt32("idTelefonos"),
                    IdCorreos       = reader.IsDBNull(reader.GetOrdinal("idCorreos"))       ? (int?)null : reader.GetInt32("idCorreos"),
                    IdInstrumentoEstudia = reader.IsDBNull(reader.GetOrdinal("idInstrumentoEstudia")) ? (int?)null : reader.GetInt32("idInstrumentoEstudia"),
                    IdInstrumento   = reader.IsDBNull(reader.GetOrdinal("idInstrumento")) ? (int?)null : reader.GetInt32("idInstrumento"),

                    // Cargar datos de tablas FK
                    Direccion              = reader.IsDBNull(reader.GetOrdinal("direccion")) ? "" : reader.GetString("direccion"),
                    Parentesco             = reader.IsDBNull(reader.GetOrdinal("parentesco")) ? "" : reader.GetString("parentesco"),
                    CedulaRepresentante    = reader.IsDBNull(reader.GetOrdinal("cedulaRepresentante")) ? "" : reader.GetString("cedulaRepresentante"),
                    NombresRepresentante   = reader.IsDBNull(reader.GetOrdinal("nombresRepresentante")) ? "" : reader.GetString("nombresRepresentante"),
                    ApellidosRepresentante = reader.IsDBNull(reader.GetOrdinal("apellidosRepresentante")) ? "" : reader.GetString("apellidosRepresentante"),
                    Telefono               = reader.IsDBNull(reader.GetOrdinal("telefono")) ? "" : reader.GetString("telefono"),
                    Correo                 = reader.IsDBNull(reader.GetOrdinal("correo")) ? "" : reader.GetString("correo")
                });
            }
            return lista;
        }

        // ══════════════════════════════════════════════════════════
        //  ELIMINAR (borrado lógico)
        // ══════════════════════════════════════════════════════════
        public async Task<bool> EliminarAlumnoAsync(string cedula)
        {
            const string query = "UPDATE alumnos SET estado = 'Inactivo' WHERE cedula = @Cedula;";

            using MySqlConnection con = await conexion.AbrirConexion();
            using MySqlCommand comando = new MySqlCommand(query, con);
            comando.Parameters.Add("@Cedula", MySqlDbType.VarChar, 20).Value = cedula;
            int filasAfectadas = await comando.ExecuteNonQueryAsync();
            return filasAfectadas > 0;
        }
    }
}
