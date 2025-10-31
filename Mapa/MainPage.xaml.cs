using System.Reflection;

namespace Mapa;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        LoadLocalHtml();
    }

    private void LoadLocalHtml()
    {
        string localPath;

#if ANDROID
        // En Android, los assets se copian dentro del directorio de la app
        localPath = Path.Combine(FileSystem.Current.AppDataDirectory, "wwwroot", "Mapa.html");
#elif WINDOWS
        // En Windows, se cargan desde el mismo directorio de la app compilada
        localPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "Mapa.html");
#else
        // En otras plataformas, usa la misma lógica de base directory
        localPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "Mapa.html");
#endif

        if (File.Exists(localPath))
        {
            mapWebView.Source = new UrlWebViewSource { Url = $"file://{localPath}" };
            Console.WriteLine($"✅ Cargado correctamente: {localPath}");
        }
        else
        {
            Console.WriteLine($"❌ No se encontró el archivo HTML: {localPath}");
        }
    }
}
