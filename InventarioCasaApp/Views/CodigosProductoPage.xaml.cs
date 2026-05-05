using ZXing.Net.Maui;
using InventarioCasaApp.Models;
using InventarioCasaApp.Services;

namespace InventarioCasaApp.Views;

public partial class CodigosProductoPage : ContentPage
{
    private readonly int _productoId;
    private readonly ProductoCodigoRepository _repo;

    // Evita que el lector procese el mismo código varias veces seguidas
    private bool _procesando;

    public CodigosProductoPage(int productoId)
    {
        InitializeComponent();

        _productoId = productoId;
        _repo = new ProductoCodigoRepository(App.DbPath);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCodigos();
        _procesando = false;
    }

    // ===========================
    // Cargar lista de códigos
    // ===========================
    private void CargarCodigos()
    {
        ListaCodigos.ItemsSource =
            _repo.GetByProducto(_productoId);
    }

    // ===========================
    // Código detectado por cámara
    // ===========================
    private void OnBarcodeDetected(
        object sender,
        BarcodeDetectionEventArgs e)
    {
        if (_procesando)
            return;

        _procesando = true;

        var codigo = e.Results.FirstOrDefault()?.Value;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            _procesando = false;
            return;
        }

        MainThread.BeginInvokeOnMainThread(() =>
        {
            // Guardamos el código asociado al producto
            _repo.Add(_productoId, codigo);

            // Recargamos la lista
            CargarCodigos();

            // Pequeño retardo para evitar duplicados
            Device.StartTimer(
                TimeSpan.FromSeconds(1.5),
                () =>
                {
                    _procesando = false;
                    return false;
                });
        });
    }

    // ===========================
    // Eliminar código (Swipe)
    // ===========================
    private async void OnEliminarClicked(
        object sender,
        EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext
            is not ProductoCodigo codigo)
            return;

        bool confirmar = await DisplayAlert(
            "Eliminar código",
            $"¿Eliminar el código '{codigo.CodigoBarras}'?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        _repo.Delete(codigo.CodigoId);
        CargarCodigos();
    }
}