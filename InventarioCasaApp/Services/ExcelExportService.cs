using ClosedXML.Excel;
using Microsoft.Data.Sqlite;

namespace InventarioCasaApp.Services;

public class ExcelExportService
{
    private readonly string _dbPath;

    public ExcelExportService(string dbPath)
    {
        _dbPath = dbPath;
    }

    public string ExportarInventario()
    {
        var rutaFichero = Path.Combine(
            FileSystem.AppDataDirectory,
            $"Inventario_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

        using var workbook = new XLWorkbook();

        ExportarProductos(workbook);
        ExportarCodigos(workbook);
        ExportarMovimientos(workbook);

        workbook.SaveAs(rutaFichero);
        return rutaFichero;
    }

    private void ExportarProductos(XLWorkbook workbook)
    {
        var ws = workbook.Worksheets.Add("Productos");

        ws.Cell(1, 1).Value = "ProductoId";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Cell(1, 3).Value = "Descripción";
        ws.Cell(1, 4).Value = "Perecedero";
        ws.Cell(1, 5).Value = "FechaCaducidad";
        ws.Cell(1, 6).Value = "Cantidad";

        using var con = new SqliteConnection($"Data Source={_dbPath}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT ProductoId, Nombre, Descripcion, Perecedero, FechaCaducidad, Cantidad
            FROM Productos
            ORDER BY Nombre
        """;

        int fila = 2;
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ws.Cell(fila, 1).Value = reader.GetInt32(0);
            ws.Cell(fila, 2).Value = reader.GetString(1);
            ws.Cell(fila, 3).Value = reader.IsDBNull(2) ? "" : reader.GetString(2);
            ws.Cell(fila, 4).Value = reader.GetInt32(3) == 1 ? "Sí" : "No";
            ws.Cell(fila, 5).Value = reader.IsDBNull(4) ? "" : reader.GetString(4);
            ws.Cell(fila, 6).Value = reader.GetInt32(5);
            fila++;
        }

        ws.Columns().AdjustToContents();
    }

    private void ExportarCodigos(XLWorkbook workbook)
    {
        var ws = workbook.Worksheets.Add("CódigosBarras");

        ws.Cell(1, 1).Value = "ProductoId";
        ws.Cell(1, 2).Value = "CodigoBarras";

        using var con = new SqliteConnection($"Data Source={_dbPath}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT ProductoId, CodigoBarras
            FROM ProductosCodigos
            ORDER BY ProductoId
        """;

        int fila = 2;
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ws.Cell(fila, 1).Value = reader.GetInt32(0);
            ws.Cell(fila, 2).Value = reader.GetString(1);
            fila++;
        }

        ws.Columns().AdjustToContents();
    }

    private void ExportarMovimientos(XLWorkbook workbook)
    {
        var ws = workbook.Worksheets.Add("Movimientos");

        ws.Cell(1, 1).Value = "Fecha";
        ws.Cell(1, 2).Value = "ProductoId";
        ws.Cell(1, 3).Value = "Tipo";
        ws.Cell(1, 4).Value = "Cantidad";
        ws.Cell(1, 5).Value = "CodigoBarras";

        using var con = new SqliteConnection($"Data Source={_dbPath}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = """
            SELECT Fecha, ProductoId, Tipo, Cantidad, CodigoBarras
            FROM Movimientos
            ORDER BY Fecha DESC
        """;

        int fila = 2;
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ws.Cell(fila, 1).Value = reader.GetString(0);
            ws.Cell(fila, 2).Value = reader.GetInt32(1);
            ws.Cell(fila, 3).Value = reader.GetString(2);
            ws.Cell(fila, 4).Value = reader.GetInt32(3);
            ws.Cell(fila, 5).Value = reader.IsDBNull(4) ? "" : reader.GetString(4);
            fila++;
        }

        ws.Columns().AdjustToContents();
    }
}