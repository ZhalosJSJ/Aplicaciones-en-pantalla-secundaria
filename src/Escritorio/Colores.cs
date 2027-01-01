using System.Runtime.InteropServices;
using Microsoft.Win32;
using Windows.UI.ViewManagement;

namespace Escritorio;

/// <summary>Los colores que el usuario eligió en Windows (Personalización → Colores) y ayudas para mezclarlos.</summary>
internal static class Colores
{
    // Hay que conservarlo: si se recolecta, deja de avisar.
    static readonly UISettings? ajustes = Crear();

    /// <summary>Cambió el color de acento o el modo claro u oscuro. Llega en un hilo cualquiera.</summary>
    public static event Action? Cambiaron;

    static UISettings? Crear()
    {
        try
        {
            var nuevo = new UISettings();
            nuevo.ColorValuesChanged += (_, _) => Cambiaron?.Invoke();
            return nuevo;
        }
        catch (Exception error) when (error is COMException or TypeLoadException or InvalidOperationException)
        {
            Registro.Info($"Windows no entrega sus colores: {error.Message}");
            return null;
        }
    }

    /// <summary>Si ese tema («claro», «oscuro» o «auto») se ve claro ahora.</summary>
    public static bool EsClaro(string tema) => tema == "claro"
        || (tema == "auto" && Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) is 1);

    /// <summary>
    /// El acento de Windows en «#rrggbb», o null si no se puede leer. Como en las apps de Windows, sobre un
    /// fondo oscuro va una variante más clara y sobre uno claro, una más oscura: así se lee.
    /// </summary>
    public static string? AcentoDeWindows(bool claro)
    {
        try
        {
            if (ajustes?.GetColorValue(claro ? UIColorType.AccentDark1 : UIColorType.AccentLight2) is { } color)
                return $"#{color.R:x2}{color.G:x2}{color.B:x2}";
        }
        catch (Exception error) when (error is COMException or ArgumentException)
        {
            Registro.Info($"No se pudo leer el color de acento de Windows: {error.Message}");
        }
        return null;
    }

    /// <summary>De <paramref name="a"/> (0) a <paramref name="b"/> (1).</summary>
    public static Color Mezclar(Color a, Color b, double cuanto) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * cuanto),
        (int)(a.G + (b.G - a.G) * cuanto),
        (int)(a.B + (b.B - a.B) * cuanto));
}
