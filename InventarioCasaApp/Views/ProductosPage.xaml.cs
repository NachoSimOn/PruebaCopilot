// Views/ProductosPage.xaml.cs
using InventarioCasaApp.Models;
using InventarioCasaApp.Services;

namespace InventarioCasaApp.Views;

public partial class ProductosPage : ContentPage
{
    private readonly ProductoRepository _repo;

    public ProductosPage()
    {
        InitializeComponent();
        _repo = new ProductoRepository(App.DbPath);
        ListaProductos.SelectionChanged += OnSeleccionChanged;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ListaProductos.ItemsSource = _repo.GetAll();
    }

    private async void OnNuevoClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new ProductoEditPage());

    private async void OnInventarioClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new InventarioScanPage());

    private async void OnCaducidadClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new CaducidadPage());

    private async void OnSeleccionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Producto p)
        {
            ListaProductos.SelectedItem = null;
            await Navigation.PushAsync(new ProductoEditPage(p));
        }
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is not Producto p)
            return;

        if (await DisplayAlert("Eliminar",
                $"¿Eliminar {p.Nombre}?", "Sí", "No"))
        {
            _repo.Delete(p.ProductoId);
            ListaProductos.ItemsSource = _repo.GetAll();
        }
    }

    private async void OnCodigosClicked(object sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is Producto p)
            await Navigation.PushAsync(new CodigosProductoPage(p.ProductoId));
    }
}