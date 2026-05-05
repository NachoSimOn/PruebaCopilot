public partial class App : Application
{
    public static string DbPath { get; private set; }

    public App()
    {
        InitializeComponent();

        DbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "inventario.db");

        DatabaseInit.EnsureCreated(DbPath);

        new NotificacionCaducidadService(DbPath)
            .ComprobarYNotificar();

        MainPage = new NavigationPage(new ProductosPage());
    }
}