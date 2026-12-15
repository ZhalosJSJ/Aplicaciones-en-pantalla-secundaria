using System.Text.Json.Serialization;

namespace Escritorio;

/// <summary>portapapeles.json: las hojas del widget de portapapeles, cada una con su historial de textos copiados.</summary>
public sealed class DatosPortapapeles
{
    [JsonPropertyName("hojas")] public List<Hoja> Hojas { get; set; } = new();

    /// <summary>La hoja a la que va lo que se copia.</summary>
    [JsonPropertyName("activa")] public string? Activa { get; set; }
}

public sealed class Hoja
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("nombre")] public string Nombre { get; set; } = "";

    /// <summary>Lo copiado, el más reciente primero.</summary>
    [JsonPropertyName("elementos")] public List<Recorte> Elementos { get; set; } = new();
}

public sealed class Recorte
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("texto")] public string Texto { get; set; } = "";
    [JsonPropertyName("fecha")] public DateTime Fecha { get; set; }
}

/// <summary>
/// Reglas del portapapeles con hojas: lo copiado va a la hoja activa (sin repetirse: si ya estaba, sube),
/// con un máximo de palabras por texto y de textos por hoja; borrar una hoja descarta su historial. Puro, con pruebas.
/// </summary>
public static class Portapapeles
{
    /// <summary>Un texto con más palabras que esto no se guarda (no se recorta: pegarlo a medias confundiría).</summary>
    public const int MaxPalabras = 2000;

    /// <summary>Textos por hoja: al pasarse, se descartan los más viejos.</summary>
    public const int MaxPorHoja = 50;

    public const int MaxHojas = 20;
    public const int MaxNombre = 40;
    public const string NombrePorDefecto = "General";

    /// <summary>
    /// Programas de terminal (nombre del proceso, sin .exe). Muchos copian solos al seleccionar o con doble clic
    /// (Windows Terminal con «copiar al seleccionar», Git Bash…): por defecto, lo que copian no se guarda.
    /// </summary>
    static readonly HashSet<string> Terminales = new(StringComparer.OrdinalIgnoreCase)
    {
        "WindowsTerminal", "wt", "OpenConsole", "conhost", "cmd", "powershell", "pwsh", "mintty", "bash", "wsl",
        "alacritty", "wezterm-gui", "Tabby", "Hyper", "kitty", "ConEmu", "ConEmu64", "Cmder", "putty", "kitty_portable",
    };

    /// <summary>Si el programa que copió es una terminal. Sin nombre (no se supo quién copió): no.</summary>
    public static bool EsTerminal(string? proceso) =>
        !string.IsNullOrWhiteSpace(proceso) && Terminales.Contains(Path.GetFileNameWithoutExtension(proceso.Trim()));

    public static int Palabras(string texto)
    {
        int palabras = 0;
        bool dentro = false;
        foreach (var c in texto)
        {
            if (char.IsWhiteSpace(c))
                dentro = false;
            else if (!dentro)
            {
                dentro = true;
                palabras++;
            }
        }
        return palabras;
    }

    /// <summary>Si un texto copiado se guarda: no vacío y sin pasarse de palabras.</summary>
    public static bool SeGuarda(string? texto) =>
        !string.IsNullOrWhiteSpace(texto) && Palabras(texto) <= MaxPalabras;

    /// <summary>La hoja activa; si no hay ninguna, crea «General».</summary>
    public static Hoja Activa(DatosPortapapeles datos)
    {
        if (datos.Hojas.Count == 0)
            datos.Hojas.Add(new Hoja { Id = NuevoId(), Nombre = NombrePorDefecto });
        var activa = datos.Hojas.FirstOrDefault(h => h.Id == datos.Activa) ?? datos.Hojas[0];
        datos.Activa = activa.Id;
        return activa;
    }

    /// <summary>Guarda un texto copiado en la hoja activa. Devuelve false si no se guardó (vacío, muy largo o igual al último).</summary>
    public static bool Agregar(DatosPortapapeles datos, string? texto, DateTime ahora)
    {
        if (!SeGuarda(texto))
            return false;
        var hoja = Activa(datos);
        if (hoja.Elementos.Count > 0 && hoja.Elementos[0].Texto == texto)
            return false;
        // Si ya estaba, sube (con su id, para que el widget no lo vea como nuevo).
        var anterior = hoja.Elementos.FirstOrDefault(r => r.Texto == texto);
        if (anterior is not null)
            hoja.Elementos.Remove(anterior);
        hoja.Elementos.Insert(0, new Recorte { Id = anterior?.Id ?? NuevoId(), Texto = texto!, Fecha = ahora });
        if (hoja.Elementos.Count > MaxPorHoja)
            hoja.Elementos.RemoveRange(MaxPorHoja, hoja.Elementos.Count - MaxPorHoja);
        return true;
    }

    /// <summary>Una hoja nueva, que pasa a ser la activa. Null si ya hay el máximo.</summary>
    public static Hoja? CrearHoja(DatosPortapapeles datos, string? nombre)
    {
        Activa(datos);
        if (datos.Hojas.Count >= MaxHojas)
            return null;
        var hoja = new Hoja { Id = NuevoId(), Nombre = NombreLibre(datos, LimpiarNombre(nombre) ?? "Hoja") };
        datos.Hojas.Add(hoja);
        datos.Activa = hoja.Id;
        return hoja;
    }

    /// <summary>Borra una hoja y todo su historial. Si era la última, queda una «General» vacía.</summary>
    public static bool BorrarHoja(DatosPortapapeles datos, string? id)
    {
        int indice = datos.Hojas.FindIndex(h => h.Id == id);
        if (indice < 0)
            return false;
        datos.Hojas.RemoveAt(indice);
        if (datos.Activa == id)
            datos.Activa = datos.Hojas.Count == 0 ? null : datos.Hojas[Math.Min(indice, datos.Hojas.Count - 1)].Id;
        Activa(datos);
        return true;
    }

    public static bool Renombrar(DatosPortapapeles datos, string? id, string? nombre)
    {
        var hoja = datos.Hojas.FirstOrDefault(h => h.Id == id);
        if (hoja is null || LimpiarNombre(nombre) is not { } limpio)
            return false;
        hoja.Nombre = limpio;
        return true;
    }

    public static bool Elegir(DatosPortapapeles datos, string? id)
    {
        if (!datos.Hojas.Any(h => h.Id == id))
            return false;
        datos.Activa = id;
        return true;
    }

    public static bool BorrarRecorte(DatosPortapapeles datos, string? hoja, string? id) =>
        datos.Hojas.FirstOrDefault(h => h.Id == hoja)?.Elementos.RemoveAll(r => r.Id == id) > 0;

    public static bool Vaciar(DatosPortapapeles datos, string? hoja)
    {
        var encontrada = datos.Hojas.FirstOrDefault(h => h.Id == hoja);
        if (encontrada is null || encontrada.Elementos.Count == 0)
            return false;
        encontrada.Elementos.Clear();
        return true;
    }

    public static Recorte? Buscar(DatosPortapapeles datos, string? hoja, string? id) =>
        datos.Hojas.FirstOrDefault(h => h.Id == hoja)?.Elementos.FirstOrDefault(r => r.Id == id);

    /// <summary>Pone en orden lo leído del archivo (editado a mano o de otra versión).</summary>
    public static DatosPortapapeles Normalizar(DatosPortapapeles? datos)
    {
        var limpio = new DatosPortapapeles { Activa = datos?.Activa };
        foreach (var hoja in datos?.Hojas ?? [])
        {
            if (hoja is null || limpio.Hojas.Count >= MaxHojas)
                continue;
            var id = string.IsNullOrWhiteSpace(hoja.Id) || limpio.Hojas.Any(h => h.Id == hoja.Id) ? NuevoId() : hoja.Id;
            limpio.Hojas.Add(new Hoja
            {
                Id = id,
                Nombre = LimpiarNombre(hoja.Nombre) ?? "Hoja",
                Elementos = (hoja.Elementos ?? []).Where(r => r is not null && SeGuarda(r.Texto))
                    .Select(r => new Recorte { Id = string.IsNullOrWhiteSpace(r.Id) ? NuevoId() : r.Id, Texto = r.Texto, Fecha = r.Fecha })
                    .Take(MaxPorHoja).ToList(),
            });
        }
        Activa(limpio);
        return limpio;
    }

    static string? LimpiarNombre(string? nombre)
    {
        var limpio = (nombre ?? "").Trim();
        if (limpio.Length == 0)
            return null;
        return limpio.Length <= MaxNombre ? limpio : limpio[..MaxNombre];
    }

    /// <summary>«Hoja», «Hoja 2», «Hoja 3»… sin repetir nombres.</summary>
    static string NombreLibre(DatosPortapapeles datos, string deseado)
    {
        if (!datos.Hojas.Any(h => h.Nombre.Equals(deseado, StringComparison.OrdinalIgnoreCase)))
            return deseado;
        for (int n = 2; ; n++)
            if (!datos.Hojas.Any(h => h.Nombre.Equals($"{deseado} {n}", StringComparison.OrdinalIgnoreCase)))
                return $"{deseado} {n}";
    }

    static string NuevoId() => Guid.NewGuid().ToString("N")[..10];
}
