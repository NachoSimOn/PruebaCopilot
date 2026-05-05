using Microsoft.Data.Sqlite;
using InventarioCasaApp.Models;

namespace InventarioCasaApp.Services;

public class CaducidadService
{
    private readonly string _dbPath;

    public CaducidadService(string dbPath)
    {
        _dbPath = dbPath;
    }

    public List<Producto> ObtenerProximosACaducar(int dias)
    {
        var resultado = new List<Producto>();

        var fechaLimite = DateTime.Today
            .AddDays(dias)
            .ToString("yyyy-MM-dd");

        using var con = new SqliteConnection($"Data Source={_dbPath}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT
                ProductoId,
                Nombre,
                Descripcion,
                Perecedero,
                FechaCaducidad,
                Cantidad
            FROM Productos
            WHERE Perecedero = 1
              AND FechaCaducidad IS NOT NULL
              AND FechaCaducidad <= @fechaLimite
            ORDER BY FechaCaducidad
        """;

        cmd.Parameters.AddWithValue("@fechaLimite", fechaLimite);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            resultado.Add(new Producto
            {
                ProductoId = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Perecedero = reader.GetInt32(3) == 1,
                FechaCaducidad = DateTime.Parse(reader.GetString(4)),
                Cantidad = reader.GetInt32(5)
            });
        }

        return resultado;
    }

    public List<Producto> ObtenerCaducados()
    {
        var resultado = new List<Producto>();
        var hoy = DateTime.Today.ToString("yyyy-MM-dd");

        using var con = new SqliteConnection($"Data Source={_dbPath}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT
                ProductoId,
                Nombre,
                Descripcion,
                Perecedero,
                FechaCaducidad,
                Cantidad
            FROM Productos
            WHERE Perecedero = 1
              AND FechaCaducidad IS NOT NULL
              AND FechaCaducidad < @hoy
            ORDER BY FechaCaducidad
        """;

        cmd.Parameters.AddWithValue("@hoy", hoy);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            resultado.Add(new Producto
            {
                ProductoId = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Perecedero = true,
                FechaCaducidad = DateTime.Parse(reader.GetString(4)),
                Cantidad = reader.GetInt32(5)
            });
        }

        return resultado;
    }
}