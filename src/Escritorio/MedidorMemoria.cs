using System.Diagnostics;

namespace Escritorio;

/// <summary>
/// Cada 10 s suma la memoria privada de Escritorio y de los procesos de WebView2 de sus widgets (casi toda
/// la memoria está ahí), la muestra en el ícono de la bandeja y aplica los límites de <see cref="Memoria"/>.
/// </summary>
internal sealed class MedidorMemoria : IDisposable
{
    readonly Aplicacion app;
    readonly System.Windows.Forms.Timer reloj = new() { Interval = 10_000 };
    readonly DateTime? inicioPorReinicio;
    bool yaAviso;
    bool terminando;
    bool errorRegistrado;

    /// <summary>Lo último medido, en bytes (null hasta la primera medición).</summary>
    public long? Ultima { get; private set; }

    public event Action<long>? Medido;

    public MedidorMemoria(Aplicacion app, bool reiniciadaPorMemoria)
    {
        this.app = app;
        inicioPorReinicio = reiniciadaPorMemoria ? DateTime.Now : null;
        reloj.Tick += (_, _) => Medir();
    }

    public void Iniciar()
    {
        reloj.Start();
        Medir();
    }

    void Medir()
    {
        if (terminando)
            return;
        long? total = Sumar();
        if (total is not { } bytes)
            return;
        Ultima = bytes;
        Medido?.Invoke(bytes);
        var desde = inicioPorReinicio is { } inicio ? DateTime.Now - inicio : (TimeSpan?)null;
        switch (Memoria.Decidir(bytes, yaAviso, desde))
        {
            case Memoria.Accion.Avisar:
                yaAviso = true;
                Registro.Info($"Memoria: {Memoria.Formatear(bytes)} (aviso)");
                app.Avisar($"Escritorio está usando {Memoria.Formatear(bytes)} de memoria. Si llega a {Memoria.Formatear(Memoria.Limite)} se reiniciará solo para liberarla.");
                break;
            case Memoria.Accion.Reiniciar:
                terminando = true;
                Registro.Info($"Memoria: {Memoria.Formatear(bytes)}, se pasa del límite: la app se reinicia");
                app.ReiniciarPorMemoria(bytes);
                break;
            case Memoria.Accion.Cerrar:
                terminando = true;
                Registro.Info($"Memoria: {Memoria.Formatear(bytes)} de nuevo poco después de reiniciarse: la app se cierra");
                app.CerrarPorMemoria(bytes);
                break;
        }
    }

    /// <summary>La memoria privada de este proceso y de los de WebView2 (null si aún no se puede leer).</summary>
    long? Sumar()
    {
        try
        {
            var ids = new HashSet<int> { Environment.ProcessId };
            if (app.EntornoWeb.IsCompletedSuccessfully)
                foreach (var info in app.EntornoWeb.Result.GetProcessInfos())
                    ids.Add(info.ProcessId);
            long total = 0;
            foreach (var id in ids)
            {
                try
                {
                    using var proceso = Process.GetProcessById(id);
                    total += proceso.PrivateMemorySize64;
                }
                catch (Exception error) when (error is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
                {
                    // Terminó entre la lista y la lectura.
                }
            }
            return total;
        }
        catch (Exception error)
        {
            if (!errorRegistrado)
                Registro.Error("No se pudo medir la memoria de Escritorio", error);
            errorRegistrado = true;  // cada 10 s: una vez basta
            return null;
        }
    }

    public void Dispose() => reloj.Dispose();
}
