using Microsoft.Data.Sqlite;

namespace InventarioCasaApp.Services;

public class MovimientoRepository
{
    private readonly string _dbPath;

    public MovimientoRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    private SqliteConnection CrearConexion()
        => new($"Data Source={_dbPath}");

    public void RegistrarMovimiento(
        int productoId,
        int deltaCantidad,
        string codigoBarras)
    {
        using var con = CrearConexion();
        con.Open();

        using var tx = con.BeginTransaction();

        var cmdMov = con.CreateCommand();
        cmdMov.Transaction = tx;
        cmdMov.CommandText = """
            INSERT INTO Movimientos
            (ProductoId, Fecha, Tipo, Cantidad, CodigoBarras)
            VALUES (@p, @f, @t, @c, @cb)
        """;
        cmdMov.Parameters.AddWithValue("@p", productoId);
        cmdMov.Parameters.AddWithValue("@f", DateTime.UtcNow.ToString("o"));
        cmdMov.Parameters.AddWithValue("@t", deltaCantidad > 0 ? "IN" : "OUT");
        cmdMov.Parameters.AddWithValue("@c", deltaCantidad);
        cmdMov.Parameters.AddWithValue("@cb", codigoBarras);
        cmdMov.ExecuteNonQuery();

        var cmdUpd = con.CreateCommand();
        cmdUpd.Transaction = tx;
        cmdUpd.CommandText = """
            UPDATE Productos
            SET Cantidad = Cantidad + @c
            WHERE ProductoId = @p
        """;
        cmdUpd.Parameters.AddWithValue("@c", deltaCantidad);
        cmdUpd.Parameters.AddWithValue("@p", productoId);
        cmdUpd.ExecuteNonQuery();

        tx.Commit();
    }
}