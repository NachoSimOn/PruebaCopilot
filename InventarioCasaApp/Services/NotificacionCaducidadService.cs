using InventarioCasaApp.Models;
using Plugin.LocalNotification;
using Plugin.LocalNotification.AndroidOption;

namespace InventarioCasaApp.Services;

public class NotificacionCaducidadService
{
    private readonly CaducidadService _caducidadService;

    public NotificacionCaducidadService(string dbPath)
    {
        _caducidadService = new CaducidadService(dbPath);
    }

    public void ComprobarYNotificar(int diasAviso = 3)
    {
        var productos = _caducidadService.ObtenerProximosACaducar(diasAviso);

        if (productos.Count == 0)
            return;

        string descripcion;

        if (productos.Count == 1)
        {
            var p = productos[0];
            descripcion = $"El producto '{p.Nombre}' caduca el {p.FechaCaducidad:dd/MM/yyyy}.";
        }
        else
        {
            descripcion =
                $"Hay {productos.Count} productos próximos a caducar:\n" +
                string.Join(", ", productos.Select(p => p.Nombre));
        }

        var request = new NotificationRequest
        {
            NotificationId = 1001,
            Title = "Caducidades próximas",
            Description = descripcion,
            Android = new NotificationAndroid
            {
                Priority = AndroidNotificationPriority.High,
                VisibilityType = AndroidVisibilityType.Public
            },
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(5)
            }
        };

        LocalNotificationCenter.Current.Show(request);
    }
}