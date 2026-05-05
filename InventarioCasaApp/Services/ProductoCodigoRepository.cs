using Microsoft.Data.Sqlite;
using InventarioCasaApp.Models;

namespace InventarioCasaApp.Services;

public class ProductoCodigoRepository
{
    private readonly string _dbPath;

    public ProductoCodigoRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    private SqliteConnection CrearConexion()
        => new($"Data Source={_dbPath}");

    public List<ProductoCodigo> GetByProducto(int productoId)
    {
        var lista = new List<ProductoCodigo>();

        using var con = CrearConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT
                CodigoId,
                ProductoId,
                CodigoBarras
            FROM ProductosCodigos
            WHERE ProductoId = @productoId
            ORDER BY CodigoId
        """;
        cmd.Parameters.AddWithValue("@productoId", productoId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new ProductoCodigo
            {
                CodigoId = reader.GetInt32(0),
                ProductoId = reader.GetInt32(1),
                CodigoBarras = reader.GetString(2)
            });
        }

        return lista;
    }

    public void Add(int productoId, string codigoBarras)
    {
        using var con = CrearConexion();
        con.Open();

        var check = con.CreateCommand();
        check.CommandText = """
            SELECT COUNT(*)
            FROM ProductosCodigos
            WHERE ProductoId = @p
              AND CodigoBarras = @c
        """;
        check.Parameters.AddWithValue("@p", productoId);
        check.Parameters.AddWithValue("@c", codigoBarras);

        var existe = (long)check.ExecuteScalar()! > 0;
        if (existe)
            return;

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            INSERT INTO ProductosCodigos
            (ProductoId, CodigoBarras)
            VALUES (@p, @c)
        """;
        cmd.Parameters.AddWithValue("@p", productoId);
        cmd.Parameters.AddWithValue("@c", codigoBarras);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int codigoId)
    {
        using var con = CrearConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            DELETE FROM ProductosCodigos
            WHERE CodigoId = @id
        """;
        cmd.Parameters.AddWithValue("@id", codigoId);

        cmd.ExecuteNonQuery();
    }

    public Producto? BuscarProductoPorCodigo(string codigoBarras)
    {
        using var con = CrearConexion();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT
                p.ProductoId,
                p.Nombre,
                p.Descripcion,
                p.Perecedero,
                p.FechaCaducidad,
                p.Cantidad
            FROM Productos p
            INNER JOIN ProductosCodigos c
                ON p.ProductoId = c.ProductoId
            WHERE c.CodigoBarras = @codigo
        """;
        cmd.Parameters.AddWithValue("@codigo", codigoBarras);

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
}