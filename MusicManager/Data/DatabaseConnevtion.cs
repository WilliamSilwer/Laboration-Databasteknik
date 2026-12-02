using Npgsql;

namespace MusicManager.Data
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        public DatabaseConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MusicDatabase")
            ?? throw new InvalidOperationException("Connection string 'MusicDatabase' not found.");
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<string> TestConnectionAsync()
        {
            using var connection = GetConnection();
            await connection.OpenAsync();
            using var command = new NpgsqlCommand(
                "SELECT current_database(), current_user;", connection);
            
            using var reader = await command.ExecuteReaderAsync();

            await reader.ReadAsync();
            string database = reader.GetString(0);
            string user = reader.GetString(1);

            return $"Anslutnignen fungerar ! Databas: {database}, Användare: {user}";
        }
    }
}