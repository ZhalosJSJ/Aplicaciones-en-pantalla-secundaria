using System.Globalization;

namespace Escritorio;

/// <summary>
/// Lo que usa Escritorio en memoria (la app más los procesos de WebView2 de sus widgets) y qué hacer al
/// pasar los límites: avisar una vez y, al llegar al máximo, cerrarse y volver a abrirse para liberarla.
/// Puro, con pruebas.
/// </summary>
public static class Memoria
{
    const long Mega = 1024L * 1024;

    /// <summary>Al pasar este uso se avisa una vez por sesión.</summary>
    public const long Aviso = 1536 * Mega;

    /// <summary>Al llegar a este uso la app se cierra (y se vuelve a abrir, salvo que acabe de hacerlo).</summary>
    public const long Limite = 2048 * Mega;

    /// <summary>Si al volver a abrirse llega otra vez al límite antes de esto, se cierra del todo.</summary>
    public static readonly TimeSpan GraciaTrasReinicio = TimeSpan.FromMinutes(10);

    public enum Accion { Nada, Avisar, Reiniciar, Cerrar }

    /// <summary>
    /// Qué hacer con este uso. <paramref name="yaAviso"/>: ya se avisó en esta sesión.
    /// <paramref name="desdeReinicio"/>: cuánto lleva abierta, si se abrió por un reinicio por memoria.
    /// </summary>
    public static Accion Decidir(long bytes, bool yaAviso, TimeSpan? desdeReinicio)
    {
        if (bytes >= Limite)
            return desdeReinicio is { } t && t < GraciaTrasReinicio ? Accion.Cerrar : Accion.Reiniciar;
        if (bytes >= Aviso && !yaAviso)
            return Accion.Avisar;
        return Accion.Nada;
    }

    /// <summary>«310 MB» o «1,6 GB».</summary>
    public static string Formatear(long bytes)
    {
        // Coma decimal sin depender de la cultura del equipo (las pruebas corren también en Linux).
        if (bytes >= 1024 * Mega)
            return ((double)bytes / (1024 * Mega)).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + " GB";
        return Math.Round((double)bytes / Mega).ToString("0", CultureInfo.InvariantCulture) + " MB";
    }

    /// <summary>El texto del ícono de la bandeja (Windows corta a 127 caracteres).</summary>
    public static string TextoBandeja(long? bytes, int widgets)
    {
        if (bytes is not { } b)
            return "Escritorio";
        var texto = $"Escritorio: {Formatear(b)} de memoria ({widgets} {(widgets == 1 ? "widget" : "widgets")})";
        return texto.Length <= 127 ? texto : texto[..127];
    }
}
