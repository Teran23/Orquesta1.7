using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;

namespace Data
{
    public class D_conexionDB
    {
        private readonly string _cadenaConexion =
            "server= 127.0.0.1;" +
            "Port = 3306;" +
            "DataBase= db_orquesta2_0;" +
            "Uid= root;" +
            "Pwd= 10203040;"; // cambiar la contraseña por la que tengas en tu base de datos
        public async Task<MySqlConnection> AbrirConexion()
        {
            MySqlConnection conexion = new MySqlConnection(_cadenaConexion);
            await conexion.OpenAsync();
            return conexion;
        }
    }
}
