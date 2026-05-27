using MySqlConnector;
using System;
class Program {
    static void Main() {
        var c = new MySqlConnection("server=127.0.0.1;Port=3306;DataBase=db_orquesta;Uid=root;Pwd=10203040;");
        c.Open();
        var cmd = new MySqlCommand("DESCRIBE estudiantes", c);
        var r = cmd.ExecuteReader();
        while(r.Read()) Console.WriteLine(r[0] + " - " + r[1]);
    }
}
