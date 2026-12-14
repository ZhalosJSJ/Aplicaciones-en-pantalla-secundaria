using System.Globalization;
using System.Text.Json.Serialization;

namespace Escritorio;

/// <summary>calendario.json: los eventos y las tareas del widget de calendario. Propio de la app, sin cuentas.</summary>
public sealed class DatosCalendario
{
    [JsonPropertyName("eventos")] public List<Evento> Eventos { get; set; } = new();
    [JsonPropertyName("tareas")] public List<Tarea> Tareas { get; set; } = new();
}

public sealed class Evento
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("titulo")] public string Titulo { get; set; } = "";

    /// <summary>«2026-12-14». En un evento que se repite, el primer día.</summary>
    [JsonPropertyName("fecha")] public string Fecha { get; set; } = "";

    /// <summary>«09:30»; sin hora, dura todo el día.</summary>
    [JsonPropertyName("hora")] public string? Hora { get; set; }

    /// <summary>«diaria», «semanal», «mensual», «anual» o nada.</summary>
    [JsonPropertyName("repetir")] public string? Repetir { get; set; }

    /// <summary>Minutos antes de la hora para el aviso en la bandeja (0 = a la hora); sin valor, no avisa.</summary>
    [JsonPropertyName("aviso")] public int? Aviso { get; set; }

    [JsonPropertyName("nota")] public string? Nota { get; set; }
}

public sealed class Tarea
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("texto")] public string Texto { get; set; } = "";
    [JsonPropertyName("hecha")] public bool Hecha { get; set; }

    /// <summary>Para cuándo («2026-12-20»); opcional. Con fecha, la tarea se ve también en ese día del calendario.</summary>
    [JsonPropertyName("fecha")] public string? Fecha { get; set; }
}

/// <summary>Reglas del calendario: qué días ocurre un evento, cuándo avisa y qué datos se aceptan. Puro, con pruebas.</summary>
public static class Calendario
{
    public static readonly string[] Repeticiones = ["diaria", "semanal", "mensual", "anual"];
    public const int MaxEventos = 2000;
    public const int MaxTareas = 1000;
    public const int MaxTitulo = 200;
    public const int MaxNota = 2000;

    public static DateOnly? Fecha(string? texto) =>
        DateOnly.TryParseExact(texto?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) ? fecha : null;

    public static TimeOnly? Hora(string? texto) =>
        TimeOnly.TryParseExact(texto?.Trim(), ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora) ? hora : null;

    /// <summary>Si el evento cae ese día (con su repetición). Un mensual del 31 no aparece en meses más cortos; un anual del 29 de febrero, solo en bisiestos.</summary>
    public static bool Ocurre(Evento evento, DateOnly dia)
    {
        if (Fecha(evento.Fecha) is not { } inicio || dia < inicio)
            return false;
        return evento.Repetir switch
        {
            "diaria" => true,
            "semanal" => dia.DayOfWeek == inicio.DayOfWeek,
            "mensual" => dia.Day == inicio.Day,
            "anual" => dia.Day == inicio.Day && dia.Month == inicio.Month,
            _ => dia == inicio,
        };
    }

    /// <summary>Un aviso para mostrar: el evento y la hora a la que empieza.</summary>
    public sealed record Aviso(Evento Evento, DateTime Inicio);

    /// <summary>
    /// Los avisos cuyo momento (hora del evento menos los minutos de «aviso») cae en (desde, hasta].
    /// La app lo llama cada 15 s con el intervalo desde la revisión anterior: así ninguno se repite ni se pierde.
    /// </summary>
    public static List<Aviso> AvisosEntre(DatosCalendario datos, DateTime desde, DateTime hasta)
    {
        var avisos = new List<Aviso>();
        if (hasta <= desde)
            return avisos;
        foreach (var evento in datos.Eventos)
        {
            if (evento.Aviso is not { } minutos || minutos < 0 || Hora(evento.Hora) is not { } hora)
                continue;
            // Los días en que el inicio del evento puede dar un aviso dentro del intervalo.
            var primero = DateOnly.FromDateTime(desde.AddMinutes(minutos));
            var ultimo = DateOnly.FromDateTime(hasta.AddMinutes(minutos));
            for (var dia = primero; dia <= ultimo; dia = dia.AddDays(1))
            {
                if (!Ocurre(evento, dia))
                    continue;
                var inicio = dia.ToDateTime(hora);
                var momento = inicio.AddMinutes(-minutos);
                if (momento > desde && momento <= hasta)
                    avisos.Add(new Aviso(evento, inicio));
            }
        }
        return avisos.OrderBy(a => a.Inicio).ToList();
    }

    /// <summary>El texto del aviso: «10:00 · Reunión (en 10 min)».</summary>
    public static string TextoAviso(Aviso aviso, DateTime ahora)
    {
        var faltan = (int)Math.Round((aviso.Inicio - ahora).TotalMinutes);
        var cuando = faltan <= 0 ? "ahora" : faltan < 60 ? $"en {faltan} min" : faltan % 60 == 0 ? $"en {faltan / 60} h" : $"en {faltan / 60} h {faltan % 60} min";
        return $"{aviso.Inicio:HH:mm} · {aviso.Evento.Titulo} ({cuando})";
    }

    /// <summary>
    /// Deja los datos que manda el widget en algo que se pueda guardar: sin eventos de fecha inválida ni
    /// títulos vacíos, con textos y cantidades acotados, ids únicos y valores conocidos.
    /// </summary>
    public static DatosCalendario Normalizar(DatosCalendario? datos)
    {
        var limpio = new DatosCalendario();
        if (datos is null)
            return limpio;
        var ids = new HashSet<string>();
        string IdUnico(string? id)
        {
            var candidato = string.IsNullOrWhiteSpace(id) || id.Length > 40 ? NuevoId() : id.Trim();
            while (!ids.Add(candidato))
                candidato = NuevoId();
            return candidato;
        }
        foreach (var e in datos.Eventos ?? [])
        {
            if (e is null || Fecha(e.Fecha) is not { } fecha || string.IsNullOrWhiteSpace(e.Titulo) || limpio.Eventos.Count >= MaxEventos)
                continue;
            var hora = Hora(e.Hora);
            limpio.Eventos.Add(new Evento
            {
                Id = IdUnico(e.Id),
                Titulo = Acotar(e.Titulo, MaxTitulo),
                Fecha = fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Hora = hora?.ToString("HH:mm", CultureInfo.InvariantCulture),
                Repetir = Repeticiones.Contains(e.Repetir) ? e.Repetir : null,
                Aviso = hora is not null && e.Aviso is >= 0 and <= 7 * 24 * 60 ? e.Aviso : null,  // sin hora no hay a qué avisar
                Nota = string.IsNullOrWhiteSpace(e.Nota) ? null : Acotar(e.Nota, MaxNota),
            });
        }
        foreach (var t in datos.Tareas ?? [])
        {
            if (t is null || string.IsNullOrWhiteSpace(t.Texto) || limpio.Tareas.Count >= MaxTareas)
                continue;
            limpio.Tareas.Add(new Tarea
            {
                Id = IdUnico(t.Id),
                Texto = Acotar(t.Texto, MaxTitulo),
                Hecha = t.Hecha,
                Fecha = Fecha(t.Fecha)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            });
        }
        return limpio;
    }

    static string Acotar(string texto, int maximo)
    {
        var limpio = texto.Trim();
        return limpio.Length <= maximo ? limpio : limpio[..maximo];
    }

    public static string NuevoId() => Guid.NewGuid().ToString("N")[..10];
}
