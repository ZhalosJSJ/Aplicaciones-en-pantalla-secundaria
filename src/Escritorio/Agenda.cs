using System.Text.Json;

namespace Escritorio;

/// <summary>
/// El widget de calendario y tareas: guarda calendario.json (uno para todos los widgets de calendario) y
/// muestra en la bandeja los avisos de los eventos, aunque el widget no esté en pantalla.
/// </summary>
internal sealed class Agenda
{
    /// <summary>Tras una suspensión, no se avisa de lo que pasó hace rato: solo lo de los últimos 2 minutos.</summary>
    static readonly TimeSpan AtrasoMaximo = TimeSpan.FromMinutes(2);

    readonly Aplicacion app;
    DatosCalendario datos;
    DateTime ultimaRevision = DateTime.Now;

    public Agenda(Aplicacion app)
    {
        this.app = app;
        datos = Cargar();
    }

    static DatosCalendario Cargar()
    {
        try
        {
            return Calendario.Normalizar(Json.Leer(Rutas.Calendario, () => new DatosCalendario()));
        }
        catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException)
        {
            Registro.Error("No se pudo leer calendario.json; se empieza vacío (el archivo no se toca hasta guardar)", error);
            return new DatosCalendario();
        }
    }

    string Mensaje() => JsonSerializer.Serialize(new { tipo = "calendario", eventos = datos.Eventos, tareas = datos.Tareas }, Json.Opciones);

    public void Pedir(VentanaWidget ventana) => ventana.Enviar(Mensaje());

    /// <summary>El widget mandó todo el calendario: se valida, se guarda y se reparte a los demás widgets de calendario.</summary>
    public void Guardar(VentanaWidget origen, JsonElement recibido)
    {
        try
        {
            datos = Calendario.Normalizar(JsonSerializer.Deserialize<DatosCalendario>(recibido.GetRawText(), Json.Opciones));
            Json.Escribir(Rutas.Calendario, datos);
        }
        catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Registro.Error("No se pudo guardar el calendario", error);
            app.Avisar("No se pudo guardar el calendario. El detalle quedó en el registro.");
            return;
        }
        var json = Mensaje();
        foreach (var ventana in app.WidgetsDe("calendario"))
            if (ventana != origen)
                ventana.Enviar(json);
    }

    /// <summary>Cada 15 s: los avisos que tocan desde la revisión anterior, en un globo de la bandeja.</summary>
    public void RevisarAvisos()
    {
        var ahora = DateTime.Now;
        var desde = ultimaRevision < ahora - AtrasoMaximo ? ahora - AtrasoMaximo : ultimaRevision;
        ultimaRevision = ahora;
        var avisos = Calendario.AvisosEntre(datos, desde, ahora);
        if (avisos.Count == 0)
            return;
        var texto = string.Join("\n", avisos.Take(4).Select(a => Calendario.TextoAviso(a, ahora)));
        if (avisos.Count > 4)
            texto += $"\n… y {avisos.Count - 4} más";
        Registro.Info($"Calendario: {avisos.Count} aviso(s)");
        app.AvisarConAccion(texto, () => app.TraerIntegrado("calendario"));
    }
}
