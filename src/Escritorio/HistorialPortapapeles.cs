using System.Runtime.InteropServices;
using System.Text.Json;

namespace Escritorio;

/// <summary>
/// El widget de portapapeles: mientras haya uno activo en la configuración (en cualquier escritorio), guarda
/// cada texto que se copia en la hoja activa (portapapeles.json). Respeta a los gestores de contraseñas:
/// lo que marcan para que no quede en el historial de Windows tampoco se guarda aquí.
/// </summary>
internal sealed class HistorialPortapapeles
{
    readonly Aplicacion app;
    readonly Action<bool> escuchar;
    DatosPortapapeles? datos;
    bool activo;

    // Formatos con los que un programa pide que lo copiado no se guarde en historiales.
    static readonly uint FormatoExcluir = RegisterClipboardFormatW("ExcludeClipboardContentFromMonitorProcessing");
    static readonly uint FormatoIgnorar = RegisterClipboardFormatW("Clipboard Viewer Ignore");
    static readonly uint FormatoHistorial = RegisterClipboardFormatW("CanIncludeInClipboardHistory");

    public HistorialPortapapeles(Aplicacion app, Action<bool> escuchar)
    {
        this.app = app;
        this.escuchar = escuchar;
    }

    DatosPortapapeles Datos => datos ??= Cargar();

    static DatosPortapapeles Cargar()
    {
        try
        {
            return Portapapeles.Normalizar(Json.Leer(Rutas.Portapapeles, () => new DatosPortapapeles()));
        }
        catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException)
        {
            Registro.Error("No se pudo leer portapapeles.json; se empieza vacío", error);
            return Portapapeles.Normalizar(null);
        }
    }

    public void Activar(bool activar)
    {
        if (activar == activo)
            return;
        activo = activar;
        escuchar(activar);
    }

    /// <summary>Windows avisó que el portapapeles cambió (en el hilo de la interfaz).</summary>
    public async void AlCambiar()
    {
        if (!activo || Excluido())
            return;
        // Las terminales copian solas al seleccionar o con doble clic: no se guarda, salvo que se pida.
        if (!GuardarTerminales && Portapapeles.EsTerminal(QuienCopio()))
            return;
        string? texto = null;
        // Quien copió puede tenerlo abierto todavía: unos reintentos cortos.
        for (int intento = 0; intento < 4 && texto is null; intento++)
        {
            try
            {
                texto = Clipboard.ContainsText() ? Clipboard.GetText() : "";
            }
            catch (ExternalException)
            {
                await Task.Delay(80);
            }
        }
        if (string.IsNullOrEmpty(texto) || !Portapapeles.Agregar(Datos, texto, DateTime.Now))
            return;
        Guardar();
        Repartir();
    }

    /// <summary>«Guardar lo que se copia en terminales» (opción terminales=si de algún widget de portapapeles).</summary>
    bool GuardarTerminales => app.Config.Widgets.Values.Any(w =>
        w.Activo && w.Integrado == "portapapeles" && w.Opciones?.GetValueOrDefault("terminales") == "si");

    /// <summary>El nombre del proceso dueño de lo copiado, o null si no se sabe.</summary>
    static string? QuienCopio()
    {
        var dueno = GetClipboardOwner();
        if (dueno == IntPtr.Zero || GetWindowThreadProcessId(dueno, out uint pid) == 0 || pid == 0)
            return null;
        try
        {
            using var proceso = System.Diagnostics.Process.GetProcessById((int)pid);
            return proceso.ProcessName;
        }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException)
        {
            return null;  // ya terminó
        }
    }

    static bool Excluido()
    {
        if (IsClipboardFormatAvailable(FormatoExcluir) || IsClipboardFormatAvailable(FormatoIgnorar))
            return true;
        // DWORD 0 = no guardar en historiales (lo ponen, por ejemplo, los gestores de contraseñas).
        if (!IsClipboardFormatAvailable(FormatoHistorial) || !OpenClipboard(IntPtr.Zero))
            return false;
        try
        {
            var memoria = GetClipboardData(FormatoHistorial);
            if (memoria == IntPtr.Zero || GlobalSize(memoria) < 4)
                return false;
            var puntero = GlobalLock(memoria);
            if (puntero == IntPtr.Zero)
                return false;
            try
            {
                return Marshal.ReadInt32(puntero) == 0;
            }
            finally
            {
                GlobalUnlock(memoria);
            }
        }
        finally
        {
            CloseClipboard();
        }
    }

    string Mensaje() => JsonSerializer.Serialize(new
    {
        tipo = "portapapeles",
        hojas = Datos.Hojas,
        activa = Datos.Activa,
        maxPalabras = Portapapeles.MaxPalabras,
        maxPorHoja = Portapapeles.MaxPorHoja,
    }, Json.Opciones);

    public void Pedir(VentanaWidget ventana) => ventana.Enviar(Mensaje());

    void Repartir()
    {
        var json = Mensaje();
        foreach (var ventana in app.WidgetsDe("portapapeles"))
            ventana.Enviar(json);
    }

    void Guardar()
    {
        try
        {
            Json.Escribir(Rutas.Portapapeles, Datos);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Registro.Error("No se pudo guardar el historial del portapapeles", error);
        }
    }

    /// <summary>{portapapeles:{accion, hoja, id, nombre}} desde el widget.</summary>
    public void Accion(JsonElement orden)
    {
        string? Texto(string clave) => orden.TryGetProperty(clave, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        var hoja = Texto("hoja");
        bool cambio;
        switch (Texto("accion"))
        {
            case "copiar":
                if (Portapapeles.Buscar(Datos, hoja, Texto("id")) is { } recorte)
                {
                    try
                    {
                        Clipboard.SetText(recorte.Texto);  // el aviso de Windows lo sube al primer lugar
                    }
                    catch (ExternalException error)
                    {
                        Registro.Error("No se pudo copiar al portapapeles", error);
                        app.Avisar("No se pudo copiar: otro programa está usando el portapapeles.");
                    }
                }
                return;
            case "borrar": cambio = Portapapeles.BorrarRecorte(Datos, hoja, Texto("id")); break;
            case "vaciar": cambio = Portapapeles.Vaciar(Datos, hoja); break;
            case "nueva": cambio = Portapapeles.CrearHoja(Datos, Texto("nombre")) is not null; break;
            case "borrarHoja": cambio = Portapapeles.BorrarHoja(Datos, hoja); break;
            case "renombrar": cambio = Portapapeles.Renombrar(Datos, hoja, Texto("nombre")); break;
            case "elegir": cambio = Portapapeles.Elegir(Datos, hoja); break;
            default: return;
        }
        if (!cambio)
            return;
        Guardar();
        Repartir();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterClipboardFormatW(string nombre);
    [DllImport("user32.dll")] static extern bool IsClipboardFormatAvailable(uint formato);
    [DllImport("user32.dll")] static extern bool OpenClipboard(IntPtr dueno);
    [DllImport("user32.dll")] static extern bool CloseClipboard();
    [DllImport("user32.dll")] static extern IntPtr GetClipboardOwner();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr ventana, out uint proceso);
    [DllImport("user32.dll")] static extern IntPtr GetClipboardData(uint formato);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr memoria);
    [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr memoria);
    [DllImport("kernel32.dll")] static extern UIntPtr GlobalSize(IntPtr memoria);
}
