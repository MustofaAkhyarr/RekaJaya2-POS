using System.Data.SQLite;
using OptikRekajaya.Database;
using OptikRekajaya.Models;

namespace OptikRekajaya.Services
{
    public class UserService
    {
        public User? Login(string username, string password)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IdUser, Username, Password, Role FROM Users WHERE Username=@u AND Password=@p";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new User { IdUser = r.GetInt32(0), Username = r.GetString(1), Password = r.GetString(2), Role = r.GetString(3) };
            return null;
        }
    }
}
