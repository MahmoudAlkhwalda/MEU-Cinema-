using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    // A small helper so every form does not repeat the same connection code.
    internal static class Db
    {
        // No password here: LocalDB uses your Windows account (Integrated Security).
        public static string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=MEUCinemaSimpleDB;Integrated Security=True;TrustServerCertificate=True";

        // The first time the program runs, create the database from Database\MEUCinemaSimpleDB.sql.
        public static void CreateDatabaseIfMissing()
        {
            string masterConnection = ConnectionString.Replace("Database=MEUCinemaSimpleDB", "Database=master");
            using (SqlConnection con = new SqlConnection(masterConnection))
            {
                con.Open();
                SqlCommand check = new SqlCommand("SELECT DB_ID('MEUCinemaSimpleDB')", con);
                if (check.ExecuteScalar() != DBNull.Value)
                {
                    return;   // the database already exists
                }

                string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Database", "MEUCinemaSimpleDB.sql"));

                // "GO" is not SQL. It only splits the script into parts, so we run each part alone.
                string[] parts = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
                foreach (string part in parts)
                {
                    if (part.Trim() != "")
                    {
                        new SqlCommand(part, con).ExecuteNonQuery();
                    }
                }
            }
        }

        // SELECT -> returns the rows as a DataTable (used for DataGridView and ComboBox).
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(parameters);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // INSERT / UPDATE / DELETE -> returns how many rows were changed.
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // A query that returns one value, for example COUNT(*) or SUM(...).
        public static object GetValue(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
