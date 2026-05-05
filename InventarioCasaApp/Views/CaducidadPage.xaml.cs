using InventarioCasaApp.Models;
using InventarioCasaApp.Services;

namespace InventarioCasaApp.Views;

public partial class CaducidadPage : ContentPage
{
    private readonly CaducidadService _service;

    public CaducidadPage()
    {
        InitializeComponent();

        _service = new CaducidadService(App.DbPath);

        DiasPicker.SelectedIndex = 1; // 7 días por defecto
        CargarDatos(7);
    }

    private void OnDiasChanged(object sender, EventArgs e)
    {
        int dias = DiasPicker.SelectedIndex switch
        {
            0 => 3,
            1 => 7,
            2 => 14,
            _ => 7
        };

        CargarDatos(dias);
    }

    private void CargarDatos(int dias)
    {
        var productos = _service.ObtenerProximosACaducar(dias);

        // Añadimos propiedad calculada para la vista
        var datosVista = productos.Select(p => new CaducidadItem
        {
            ProductoId = p.ProductoId,
            Nombre = p.Nombre,
            FechaCaducidad = p.FechaCaducidad,
            Cantidad = p.Cantidad,
            EsCaducado = p.FechaCaducidad < DateTime.Today
        }).ToList();

        ListaCaducidades.ItemsSource = datosVista;
    }

    /// <summary>
    /// ViewModel simple solo para esta vista
    /// </summary>
    private class CaducidadItem
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public DateTime? FechaCaducidad { get; set; }
        public int Cantidad { get; set; }
        public bool EsCaducado { get; set; }
    }
}
