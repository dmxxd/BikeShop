using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeShop;

// Подключение к базе данных SQL Server и общие запросы.
internal static class Db
{
    internal const string ConnectionString =
        "Server=.\\SQLEXPRESS;Database=bikeshop;Integrated Security=True;TrustServerCertificate=True;";

    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public static SqlParameter P(string name, object? value)
        => new(name, value ?? DBNull.Value);

    public static bool TestConnection()
    {
        try
        {
            Query("SELECT 1");
            return true;
        }
        catch
        {
            return false;
        }
    }
}
