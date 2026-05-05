using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace InventarioCasaApp.Services;

public class GoogleDriveBackupService
{
    private const string ClientId = "TU_CLIENT_ID.apps.googleusercontent.com";
    private const string ClientSecret = "TU_CLIENT_SECRET";
    private const string ApplicationName = "Inventario Casa";
    private const string AppFolderName = "InventarioCasa";

    private static readonly string[] Scopes =
    {
        DriveService.Scope.DriveFile
    };

    private async Task<DriveService> CrearServicioAsync()
    {
        var secrets = new ClientSecrets
        {
            ClientId = ClientId,
            ClientSecret = ClientSecret
        };

        var credPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "google_drive_auth");

        var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
            secrets,
            Scopes,
            "user",
            CancellationToken.None,
            new FileDataStore(credPath, true));

        return new DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = ApplicationName
        });
    }

    private async Task<string> ObtenerOCrearCarpetaAsync(DriveService service)
    {
        var list = service.Files.List();
        list.Q = $"name = '{AppFolderName}' and mimeType = 'application/vnd.google-apps.folder' and trashed = false";
        list.Fields = "files(id)";

        var result = await list.ExecuteAsync();
        var folder = result.Files.FirstOrDefault();
        if (folder != null)
            return folder.Id;

        var metadata = new Google.Apis.Drive.v3.Data.File
        {
            Name = AppFolderName,
            MimeType = "application/vnd.google-apps.folder"
        };

        var create = service.Files.Create(metadata);
        create.Fields = "id";
        var created = await create.ExecuteAsync();
        return created.Id;
    }

    public async Task SubirArchivoAsync(string rutaArchivo)
    {
        if (!File.Exists(rutaArchivo))
            throw new FileNotFoundException(rutaArchivo);

        var service = await CrearServicioAsync();
        var folderId = await ObtenerOCrearCarpetaAsync(service);
        var fileName = Path.GetFileName(rutaArchivo);

        var search = service.Files.List();
        search.Q = $"name = '{fileName}' and '{folderId}' in parents and trashed = false";
        search.Fields = "files(id)";
        var found = await search.ExecuteAsync();
        var existing = found.Files.FirstOrDefault();

        using var stream = new FileStream(rutaArchivo, FileMode.Open, FileAccess.Read);

        if (existing != null)
        {
            var update = service.Files.Update(
                new Google.Apis.Drive.v3.Data.File(),
                existing.Id,
                stream,
                "application/octet-stream");
            await update.UploadAsync();
        }
        else
        {
            var metadata = new Google.Apis.Drive.v3.Data.File
            {
                Name = fileName,
                Parents = new[] { folderId }
            };

            var create = service.Files.Create(
                metadata,
                stream,
                "application/octet-stream");
            create.Fields = "id";
            await create.UploadAsync();
        }
    }

    public async Task DescargarArchivoAsync(string nombreArchivo, string rutaDestino)
    {
        var service = await CrearServicioAsync();
        var folderId = await ObtenerOCrearCarpetaAsync(service);

        var search = service.Files.List();
        search.Q = $"name = '{nombreArchivo}' and '{folderId}' in parents and trashed = false";
        search.Fields = "files(id)";
        var result = await search.ExecuteAsync();
        var file = result.Files.FirstOrDefault();

        if (file == null)
            throw new Exception("Archivo no encontrado en Google Drive.");

        var get = service.Files.Get(file.Id);
        using var ms = new MemoryStream();
        await get.DownloadAsync(ms);

        File.WriteAllBytes(rutaDestino, ms.ToArray());
    }
}