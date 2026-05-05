using Microsoft.Data.Sqlite;

namespace InventarioCasaApp.Services;

public static class DatabaseInit
{
    public static void EnsureCreated(string dbPath)
    {
        if (File.Exists(dbPath))
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        using var con = new SqliteConnection($"Data Source={dbPath}");
        con.Open();

        var schemaPath = Path.Combine(
            AppContext.BaseDirectory,
            "schema.sql");

        if (!File.Exists(schemaPath))
            throw new FileNotFoundException(
                "No se encuentra el fichero schema.sql", schemaPath);

        var schema = File.ReadAllText(schemaPath);

        using var cmd = con.CreateCommand();
        cmd.CommandText = schema;
        cmd.ExecuteNonQuery();
    }
}