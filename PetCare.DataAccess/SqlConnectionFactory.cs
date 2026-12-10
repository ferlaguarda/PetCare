using Microsoft.Data.SqlClient;

namespace PetCare.DataAccess;

internal static class SqlConnectionFactory
{
    private const string DefaultConnectionString =
        @"Data Source=.\SQLEXPRESS;Initial Catalog=PetCare;Integrated Security=True;TrustServerCertificate=True";

    public static SqlConnection Create()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "conexion.txt");
        var connectionString = File.Exists(configPath)
            ? File.ReadAllText(configPath).Trim()
            : DefaultConnectionString;

        return new SqlConnection(string.IsNullOrWhiteSpace(connectionString)
            ? DefaultConnectionString
            : connectionString);
    }
}