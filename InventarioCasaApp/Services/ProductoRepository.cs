using Microsoft.Data.Sqlite;
using InventarioCasaApp.Models;

namespace InventarioCasaApp.Services;

public class ProductoRepository
{
    private readonly string _dbPath;

    public ProductoRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    private SqliteConnection CrearConexion()
        => new($"Data Source={_dbPath}");

    public List<Producto> GetAll()
    {
        var lista = new List<Producto>();

        using var con = CrearConexion();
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
            ORDER BY Nombre
        """;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Producto
            {
                ProductoId = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Perecedero = reader.GetInt32(3) == 1,
                FechaCaducidad = reader.IsDBNull(4)
                    ? null
                    : DateTime.Parse(reader.GetString(4)),
                Cantidad = reader.GetInt32(5)
            });
        }

        return lista;
    }

    public Producto? GetById(int productoId)
    {
        using var con = CrearConexion();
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
            WHERE ProductoId = @id
        """;
        cmd.Parameters.AddWithValue("@id", productoId);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new Producto
        {
            ProductoId = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
            Perecedero = reader.GetInt32(3) == 1,
            FechaCaducidad = reader.IsDBNull(4)
                ? null
                : DateTime.Parse(reader.GetString(4)),
            Cantidad = reader.GetInt32(5)
        };
    }

    public void Save(Producto producto)
    {
        using var con = CrearConexion();
        con.Open();

        var cmd = con.CreateCommand();

        if (producto.ProductoId == 0)
        {
            cmd.CommandText = """
                INSERT INTO Productos
                (Nombre, Descripcion, Perecedero, FechaCaducidad, Cantidad)
                VALUES (@n, @d, @p, @f, 0)
            """;
        }
        else
        {
            cmd.CommandText = """
                UPDATE Productos
                SET
                    Nombre = @n,
                    Descripcion = @d,
                    Perecedero = @p,
                    FechaCaducidad = @f
                WHERE ProductoId = @id
            """;
            cmd.Parameters.AddWithValue("@id", producto.ProductoId);
        }

        cmd.Parameters.AddWithValue("@n", producto.Nombre);
        cmd.Parameters.AddWithValue("@d",
            (object?)producto.Descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@p", producto.Perecedero ? 1 : 0);
        cmd.Parameters.AddWithValue("@f",
            producto.FechaCaducidad != null
                ? producto.FechaCaducidad.Value.ToString("yyyy-MM-dd")
                : DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int productoId)
    {
        using var con = CrearConexion();
        con.Open();

        var cmdCodigos = con.CreateCommand();
        cmdCodigos.CommandText =
            "DELETE FROM ProductosCodigos WHERE ProductoId = @id";
        cmdCodigos.Parameters.AddWithValue("@id", productoId);
        cmdCodigos.ExecuteNonQuery();

        var cmdMovs = con.CreateCommand();
        cmdMovs.CommandText =
            "DELETE FROM Movimientos WHERE ProductoId = @id";
        cmdMovs.Parameters.AddWithValue("@id", productoId);
        cmdMovs.ExecuteNonQuery();

        var cmd = con.CreateCommand();
        cmd.CommandText =
            "DELETE FROM Productos WHERE ProductoId = @id";
        cmd.Parameters.AddWithValue("@id", productoId);
        cmd.ExecuteNonQuery();
    }
}