using System.Data.SQLite;

namespace OptikRekajaya.Database
{
    public static class SQLiteConnectionHelper
    {
        private const string ConnectionString = "Data Source=optik_rekajaya.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }
    }
}
