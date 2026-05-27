using MySqlConnector;
using System;
class Program {
    static void Main() {
        try {
            var c = new MySqlConnection("server=127.0.0.1;Port=3306;DataBase=db_orquesta2_0;Uid=root;Pwd=3175;");
            c.Open();
            Console.WriteLine("Adding column to docentes table...");
            string sql = @"
                ALTER TABLE docentes 
                ADD COLUMN idInstrumentoEstudia INT NULL,
                ADD CONSTRAINT fk_docentes_instrumento_estudia 
                FOREIGN KEY (idInstrumentoEstudia) REFERENCES instrumento_estudia (idInstrumentoEstudia) 
                ON DELETE SET NULL ON UPDATE CASCADE;";
            using (var cmd = new MySqlCommand(sql, c)) {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Column idInstrumentoEstudia added successfully to docentes!");
            }
        } catch (Exception ex) {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
