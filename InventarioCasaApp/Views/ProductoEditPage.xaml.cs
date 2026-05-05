using InventarioCasaApp.Models;
using InventarioCasaApp.Services;

namespace InventarioCasaApp.Views;

public partial class ProductoEditPage : ContentPage
{
    private readonly ProductoRepository _repo;
    private readonly Producto _producto;

    public ProductoEditPage(Producto? producto = null)
    {
        InitializeComponent();

        _repo = new ProductoRepository(App.DbPath);
        _producto = producto ?? new Producto();

        CargarDatosEnPantalla();

        PerecederoSwitch.Toggled += OnPerecederoChanged;
    }

    private void CargarDatosEnPantalla()
    {
        NombreEntry.Text = _producto.Nombre;
        DescripcionEditor.Text = _producto.Descripcion;

        PerecederoSwitch.IsToggled = _producto.Perecedero;

        if (_producto.Perecedero)
        {
            CaducidadPanel.IsVisible = true;
            CaducidadPicker.Date =
                _producto.FechaCaducidad ?? DateTime.Today;
        }
        else
        {
            CaducidadPanel.IsVisible = false;
        }
    }

    // Activa / desactiva la fecha de caducidad
    private void OnPerecederoChanged(object sender, ToggledEventArgs e)
    {
        CaducidadPanel.IsVisible = e.Value;

        if (!e.Value)
            _producto.FechaCaducidad = null;
    }

    // Guardar producto
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlert(
                "Datos incompletos",
                "El nombre del producto es obligatorio.",
                "OK");
            return;
        }

        _producto.Nombre = NombreEntry.Text!.Trim();
        _producto.Descripcion = DescripcionEditor.Text;
        _producto.Perecedero = PerecederoSwitch.IsToggled;
        _producto.FechaCaducidad = _producto.Perecedero
            ? CaducidadPicker.Date
            : null;

        _repo.Save(_producto);

        await Navigation.PopAsync();
    }

    // Cancelar edición
    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}