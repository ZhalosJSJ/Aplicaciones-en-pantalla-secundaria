using System.Globalization;

namespace Escritorio;

/// <summary>Los colores de un tono, en oscuro o en claro. Los mismos de comun/estilo.css (una prueba los compara).</summary>
public sealed record Paleta(string Fondo, string Panel, string Borde, string Pista, string Tinta, string Tenue, string Acento);

/// <summary>Cómo se ve un widget, con todo resuelto: lo suyo, lo del escritorio en que está o lo general.</summary>
public sealed record Aspecto
{
    public string Tema { get; init; } = "oscuro";
    public string Tono { get; init; } = Apariencia.Tonos[0];
    public string Letra { get; init; } = Apariencia.Letras[0];

    /// <summary>«#rrggbb», «windows» (lo resuelve la app) o null: el del tono.</summary>
    public string? Acento { get; init; }

    public string Efecto { get; init; } = Apariencia.Efectos[0];

    /// <summary>La del fondo: 1 = tapa todo, 0 = sin fondo (el contenido queda directo sobre el escritorio).</summary>
    public double Opacidad { get; init; } = 1;

    /// <summary>Tamaño del contenido en porcentaje, con el tamaño general ya incluido.</summary>
    public int Zoom { get; init; } = 100;

    public string Esquinas { get; init; } = Apariencia.FormasDeEsquina[0];
    public string? Diseno { get; init; }
    public string? Titulo { get; init; }
}

/// <summary>Cómo se ve un widget: colores, letra, efecto de la ventana, opacidad del fondo y tamaño. Lógica pura.</summary>
public static class Apariencia
{
    public static readonly string[] Efectos = ["ninguno", "acrilico", "desenfoque"];

    /// <summary>Familias de colores del fondo, en oscuro y en claro. El primero es el de siempre.</summary>
    public static readonly string[] Tonos = ["azul", "grafito", "puro", "bosque", "ciruela", "cacao"];

    /// <summary>Letras de los widgets: Figtree, Nunito, Source Serif y Sofia Sans van dentro del .exe; las otras son de Windows.</summary>
    public static readonly string[] Letras = ["figtree", "redonda", "serif", "estrecha", "mono", "windows"];

    public static readonly string[] FormasDeEsquina = ["redondeadas", "suaves", "rectas"];

    /// <summary>Los diseños de cada widget incluido («opciones»: diseno). El primero es el de siempre.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> Disenos = new Dictionary<string, string[]>
    {
        ["reproductor"] = ["tarjeta", "lateral", "cartel", "foto", "vinilo", "minimo", "portada", "neon", "casete", "cristal", "columna", "terminal", "ondas"],
        ["reloj"] = ["clasico", "apilado", "linea", "arco", "hoja", "digital", "analogico", "texto"],
        ["baterias"] = ["lista", "mosaico", "columnas", "pilas", "anillos", "compacto"],
        ["rendimiento"] = ["barras", "mosaico", "medidores", "columnas", "anillos", "grafica", "compacto"],
        ["notas"] = ["simple", "pendientes", "papel", "adhesiva", "cuaderno"],
        ["carpeta"] = ["cuadricula", "iconos", "mosaico", "lista", "dock"],
        ["calendario"] = ["mes", "mini", "linea", "agenda", "semana", "hoy"],
        ["portapapeles"] = ["lista", "tira", "compacto", "tarjetas", "codigo"],
    };

    /// <summary>El diseño pedido si existe para ese widget; si no, el primero (o null si el widget no tiene diseños).</summary>
    public static string? Diseno(string? integrado, string? pedido) =>
        integrado is not null && Disenos.TryGetValue(integrado, out var lista) ? Elegir(pedido, lista) : null;

    public static string Efecto(string? efecto) => Elegir(efecto, Efectos);
    public static string Tono(string? tono) => Elegir(tono, Tonos);
    public static string Letra(string? letra) => Elegir(letra, Letras);
    public static string Esquinas(string? esquinas) => Elegir(esquinas, FormasDeEsquina);

    /// <summary>Lo pedido si está en la lista (sin distinguir mayúsculas ni «acrílico» de «acrilico»); si no, lo primero.</summary>
    static string Elegir(string? pedido, string[] lista)
    {
        var limpio = (pedido ?? "").Trim().ToLowerInvariant().Replace('í', 'i');
        return lista.FirstOrDefault(x => x == limpio) ?? lista[0];
    }

    // --- Colores ---

    static readonly Dictionary<string, (Paleta Oscura, Paleta Clara)> Paletas = new()
    {
        ["azul"] = (
            new("#0b1220", "#111b2e", "#22304a", "#1a2740", "#d9e8ff", "#8fa6c8", "#86e6ff"),
            new("#f4f7fb", "#ffffff", "#d6dfeb", "#e3e9f2", "#16233a", "#5b6b85", "#0b7aa1")),
        ["grafito"] = (
            new("#141517", "#1c1e21", "#34373c", "#282b2f", "#eceef1", "#a0a5ad", "#a9c7ff"),
            new("#f5f5f6", "#ffffff", "#dcdde0", "#e7e8ea", "#1c1e21", "#62666d", "#3a6bc7")),
        ["puro"] = (
            new("#000000", "#101113", "#2b2d31", "#1c1d20", "#f2f3f5", "#9a9ea6", "#ffffff"),
            new("#ffffff", "#f6f6f7", "#dedfe2", "#ebecee", "#111214", "#5f6369", "#111214")),
        ["bosque"] = (
            new("#0c1512", "#13201b", "#274036", "#1b2e27", "#dcefe6", "#8fb0a2", "#86e3b4"),
            new("#f3f8f5", "#ffffff", "#d2e1da", "#e1ebe6", "#15291f", "#557063", "#1b7f56")),
        ["ciruela"] = (
            new("#16101b", "#211828", "#3e2e4a", "#2d2137", "#f0e5f6", "#b29cc1", "#dcaeff"),
            new("#faf6fc", "#ffffff", "#e6d9ed", "#eee4f3", "#2a1a34", "#765f85", "#8a45b0")),
        ["cacao"] = (
            new("#15110e", "#201a16", "#3f342b", "#2d251f", "#f4e9de", "#b8a28e", "#ffc08a"),
            new("#faf6f0", "#fffefb", "#e7dbca", "#f0e7da", "#33271b", "#77654f", "#a85d14")),
    };

    public static Paleta PaletaDe(string? tono, bool claro)
    {
        var (oscura, clara) = Paletas[Tono(tono)];
        return claro ? clara : oscura;
    }

    /// <summary>En lugar de un color: el que el usuario eligió en Windows.</summary>
    public const string AcentoDeWindows = "windows";

    /// <summary>Un color «#rrggbb» (o «#rgb»), normalizado en minúsculas, o «windows»; null si no es un color.</summary>
    public static string? Acento(string? color)
    {
        var limpio = (color ?? "").Trim().ToLowerInvariant();
        if (limpio == AcentoDeWindows)
            return limpio;
        if (limpio.Length == 4 && limpio[0] == '#')
            limpio = $"#{limpio[1]}{limpio[1]}{limpio[2]}{limpio[2]}{limpio[3]}{limpio[3]}";
        return limpio.Length == 7 && limpio[0] == '#' && limpio[1..].All(Uri.IsHexDigit) ? limpio : null;
    }

    // --- Fondo de la ventana y de la página ---

    /// <summary>La menor opacidad con fondo. El 0 es aparte: sin fondo.</summary>
    public const double OpacidadMinima = 0.2;

    /// <summary>Con un efecto, el color del widget deja pasar parte de lo que hay detrás aunque la opacidad sea 100 %.</summary>
    const double TinteConEfecto = 0.6;

    public static double Opacidad(double opacidad) =>
        !double.IsFinite(opacidad) ? 1 : opacidad <= 0 ? 0 : Math.Clamp(opacidad, OpacidadMinima, 1);

    /// <summary>
    /// Cuánto tapa el color de fondo de la página (0 a 1). Menos de 1 deja ver lo que hay detrás:
    /// el escritorio desenfocado (con efecto) o tal cual (sin efecto y con opacidad baja).
    /// </summary>
    public static double FondoDePagina(string? efecto, double opacidad)
    {
        var o = Opacidad(opacidad);
        return Math.Round(Efecto(efecto) == "ninguno" ? o : o * TinteConEfecto, 3);
    }

    /// <summary>
    /// Lo que se le pide a Windows para la ventana: null (opaca), «transparente», «acrilico» o «desenfoque».
    /// Sin fondo nunca lleva efecto: se vería el rectángulo desenfocado.
    /// </summary>
    public static string? EfectoDeVentana(string? efecto, double opacidad) =>
        FondoDePagina(efecto, opacidad) switch
        {
            0 => "transparente",
            1 => null,
            _ => Efecto(efecto) == "ninguno" ? "transparente" : Efecto(efecto),
        };

    // --- Tamaños ---

    public const int ZoomMinimo = 50;
    public const int ZoomMaximo = 200;

    public static int Zoom(int zoom) => zoom <= 0 ? 100 : Math.Clamp(zoom, ZoomMinimo, ZoomMaximo);

    /// <summary>Tamaño general de los widgets, en porcentaje: agranda la ventana y el contenido a la vez.</summary>
    public static int Tamano(int tamano) => tamano <= 0 ? 100 : Math.Clamp(tamano, 70, 200);

    /// <summary>Una medida de config.json con el tamaño general aplicado (0 sigue siendo 0: «todo el alto»).</summary>
    public static int ConTamano(int medida, int tamano) => (int)Math.Round(medida * Tamano(tamano) / 100.0, MidpointRounding.AwayFromZero);

    /// <summary>La separación entre widgets, en píxeles al 100 %.</summary>
    public static int Separacion(int separacion) => separacion < 0 ? Geometria.Margen : Math.Min(separacion, 60);

    /// <summary>Un número para la dirección de la página: ?opacidad=0.85.</summary>
    public static string Numero(double valor) => valor.ToString("0.###", CultureInfo.InvariantCulture);
}
