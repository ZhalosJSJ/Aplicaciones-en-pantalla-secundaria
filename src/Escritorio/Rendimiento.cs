using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.Json;

namespace Escritorio;

/// <summary>
/// CPU, memoria y tarjeta de video cada segundo, para el widget «rendimiento». La GPU (uso, VRAM y temperaturas)
/// se lee con la biblioteca del controlador: nvml.dll (NVIDIA) o atiadlxx.dll (AMD); sin ninguna, el widget
/// muestra solo CPU y memoria. La temperatura del procesador no se lee: en los Ryzen y en la mayoría de los Intel
/// de escritorio solo la da un controlador de núcleo (con administrador), y la «zona térmica» de ACPI no es la del procesador.
/// </summary>
internal sealed class Rendimiento : IDisposable
{
    readonly Aplicacion app;
    System.Threading.Timer? reloj;
    long ultimoOcioso, ultimoTotal;
    bool nvmlListo, nvmlNoDisponible;
    IntPtr gpu;
    string? nombreGpu;

    public Rendimiento(Aplicacion app) => this.app = app;

    /// <summary>Solo se mide mientras haya un widget de rendimiento abierto.</summary>
    public void Activar(bool activo)
    {
        if (activo && reloj is null)
            reloj = new System.Threading.Timer(_ => Medir(), null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
        else if (!activo)
            Dispose();
    }

    public void Dispose()
    {
        reloj?.Dispose();
        reloj = null;
        if (nvmlListo)
        {
            try
            {
                nvmlShutdown();
            }
            catch (Exception)
            {
            }
            nvmlListo = false;
        }
        lock (midiendo)
        {
            if (adl != IntPtr.Zero)
            {
                try
                {
                    ADL2_Main_Control_Destroy(adl);
                }
                catch (Exception)
                {
                }
                adl = IntPtr.Zero;
            }
        }
    }

    public void Pedir() => Medir();

    // El reloj (hilo del grupo) y Pedir (hilo de la interfaz) pueden coincidir; las bibliotecas de video no admiten dos a la vez.
    readonly object midiendo = new();

    void Medir()
    {
        lock (midiendo)
        {
            try
            {
                var json = JsonSerializer.Serialize(new { tipo = "rendimiento", cpu = Cpu(), ram = Ram(), gpu = Gpu() });
                app.EnUI(() => app.EnviarA("rendimiento", json));
            }
            catch (Exception error)
            {
                Registro.Error("No se pudo medir el rendimiento", error);
            }
        }
    }

    /// <summary>Porcentaje de uso del procesador desde la medición anterior (la primera vez no hay dato).</summary>
    double? Cpu()
    {
        if (!GetSystemTimes(out var ocioso, out var nucleo, out var usuario))
            return null;
        long o = Largo(ocioso);
        long total = Largo(nucleo) + Largo(usuario);  // el tiempo de núcleo incluye el ocioso
        double? uso = null;
        if (ultimoTotal != 0 && total > ultimoTotal)
            uso = Math.Round(Math.Clamp(100.0 * (1 - (double)(o - ultimoOcioso) / (total - ultimoTotal)), 0, 100));
        ultimoOcioso = o;
        ultimoTotal = total;
        return uso;
    }

    static long Largo(FILETIME tiempo) => ((long)tiempo.dwHighDateTime << 32) | (uint)tiempo.dwLowDateTime;

    static object? Ram()
    {
        var estado = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        if (!GlobalMemoryStatusEx(ref estado))
            return null;
        return new { usada = estado.ullTotalPhys - estado.ullAvailPhys, total = estado.ullTotalPhys };
    }

    object? Gpu() => Nvidia() ?? Amd();

    object? Nvidia()
    {
        if (nvmlNoDisponible)
            return null;
        try
        {
            if (!nvmlListo)
            {
                if (nvmlInit_v2() != 0 || nvmlDeviceGetHandleByIndex_v2(0, out gpu) != 0)
                {
                    nvmlNoDisponible = true;
                    return null;
                }
                var nombre = new StringBuilder(96);
                nombreGpu = nvmlDeviceGetName(gpu, nombre, (uint)nombre.Capacity) == 0 ? nombre.ToString() : "GPU";
                nvmlListo = true;
            }
            nvmlDeviceGetUtilizationRates(gpu, out var uso);
            nvmlDeviceGetMemoryInfo(gpu, out var memoria);
            nvmlDeviceGetTemperature(gpu, 0, out uint temperatura);
            return new { nombre = nombreGpu, uso = uso.gpu, vram = new { usada = memoria.used, total = memoria.total }, temperatura };
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            // Sin controlador NVIDIA (o con otra tarjeta): no se vuelve a intentar.
            nvmlNoDisponible = true;
            return null;
        }
    }

    /// <summary>
    /// Tarjetas AMD: la biblioteca del controlador (atiadlxx.dll, viene con Adrenalin) da uso y temperaturas
    /// (borde, punto caliente, memoria) sin permisos de administrador. Cada salida de video es un «adaptador»
    /// de la misma tarjeta: se usa el primero activo que responda.
    /// </summary>
    object? Amd()
    {
        if (amdNoDisponible)
            return null;
        try
        {
            if (adl == IntPtr.Zero && !IniciarAdl())
            {
                // Sin tarjeta AMD (o el controlador no da sensores): no se vuelve a intentar.
                if (adl != IntPtr.Zero)
                    ADL2_Main_Control_Destroy(adl);
                adl = IntPtr.Zero;
                amdNoDisponible = true;
                return null;
            }
            var sensores = LeerPmLog(adaptadorAmd);
            if (sensores is null)
                return null;
            var (uso, borde, punto, memoria) = Sensores.LeerPmLog(sensores);
            object? vram = null;
            if (ADL2_Adapter_DedicatedVRAMUsage_Get(adl, adaptadorAmd, out int usadaMb) == 0 && vramTotalAmd > 0)
                vram = new { usada = (ulong)usadaMb * 1048576, total = vramTotalAmd };
            return new { nombre = nombreGpu, uso = uso ?? 0, vram, temperatura = borde, puntoCaliente = punto, temperaturaMemoria = memoria };
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            amdNoDisponible = true;
            return null;
        }
    }

    bool IniciarAdl()
    {
        if (ADL2_Main_Control_Create(reservar, 1, out adl) != 0 || adl == IntPtr.Zero)
            return false;
        if (ADL2_Adapter_NumberOfAdapters_Get(adl, out int cantidad) != 0)
            return false;
        for (int i = 0; i < cantidad; i++)
        {
            if (ADL2_Adapter_Active_Get(adl, i, out int activo) != 0 || activo == 0 || LeerPmLog(i) is null)
                continue;
            adaptadorAmd = i;
            nombreGpu = NombreDeTarjeta("AMD") ?? "AMD Radeon";
            var info = Marshal.AllocHGlobal(512);
            try
            {
                if (ADL2_Adapter_MemoryInfo2_Get(adl, i, info) == 0)
                    vramTotalAmd = (ulong)Math.Max(0, Marshal.ReadInt64(info));
            }
            finally
            {
                Marshal.FreeHGlobal(info);
            }
            return true;
        }
        return false;
    }

    /// <summary>Los 256 pares (soportado, valor) de ADLPMLogDataOutput, o null si el controlador no responde.</summary>
    List<(bool, int)>? LeerPmLog(int adaptador)
    {
        const int Sensores = 256, Tamano = 4 + Sensores * 8;
        var memoria = Marshal.AllocHGlobal(Tamano);
        try
        {
            Marshal.WriteInt32(memoria, Tamano);
            if (ADL2_New_QueryPMLogData_Get(adl, adaptador, memoria) != 0)
                return null;
            var lista = new List<(bool, int)>(Sensores);
            for (int i = 0; i < Sensores; i++)
                lista.Add((Marshal.ReadInt32(memoria, 4 + i * 8) != 0, Marshal.ReadInt32(memoria, 8 + i * 8)));
            return lista;
        }
        finally
        {
            Marshal.FreeHGlobal(memoria);
        }
    }

    /// <summary>El nombre de la tarjeta de video según Windows («AMD Radeon RX 7600»).</summary>
    static string? NombreDeTarjeta(string marca)
    {
        var dispositivo = new DISPLAY_DEVICE { cb = Marshal.SizeOf<DISPLAY_DEVICE>() };
        for (uint i = 0; EnumDisplayDevicesW(null, i, ref dispositivo, 0); i++, dispositivo.cb = Marshal.SizeOf<DISPLAY_DEVICE>())
            if (dispositivo.DeviceString.Contains(marca, StringComparison.OrdinalIgnoreCase))
                return dispositivo.DeviceString.Trim();
        return null;
    }

    // ADL pide un «malloc» propio; el delegado debe vivir mientras la biblioteca lo use.
    static readonly AdlReservar reservar = tamano => Marshal.AllocHGlobal(tamano);
    IntPtr adl;
    int adaptadorAmd;
    ulong vramTotalAmd;
    bool amdNoDisponible;

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    delegate IntPtr AdlReservar(int tamano);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DISPLAY_DEVICE
    {
        public int cb;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public int StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevicesW(string? dispositivo, uint indice, ref DISPLAY_DEVICE datos, uint banderas);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Main_Control_Create(AdlReservar reservar, int soloConectados, out IntPtr contexto);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Main_Control_Destroy(IntPtr contexto);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Adapter_NumberOfAdapters_Get(IntPtr contexto, out int cantidad);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Adapter_Active_Get(IntPtr contexto, int adaptador, out int activo);
    [DllImport("atiadlxx.dll")] static extern int ADL2_New_QueryPMLogData_Get(IntPtr contexto, int adaptador, IntPtr salida);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Adapter_DedicatedVRAMUsage_Get(IntPtr contexto, int adaptador, out int megabytes);
    [DllImport("atiadlxx.dll")] static extern int ADL2_Adapter_MemoryInfo2_Get(IntPtr contexto, int adaptador, IntPtr informacion);

    [StructLayout(LayoutKind.Sequential)]
    struct MEMORYSTATUSEX
    {
        public uint dwLength, dwMemoryLoad;
        public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct NvmlUtilizacion
    {
        public uint gpu, memoria;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct NvmlMemoria
    {
        public ulong total, libre, used;
    }

    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX estado);
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out FILETIME ocioso, out FILETIME nucleo, out FILETIME usuario);

    [DllImport("nvml.dll")] static extern int nvmlInit_v2();
    [DllImport("nvml.dll")] static extern int nvmlShutdown();
    [DllImport("nvml.dll")] static extern int nvmlDeviceGetHandleByIndex_v2(uint indice, out IntPtr dispositivo);
    [DllImport("nvml.dll", CharSet = CharSet.Ansi)] static extern int nvmlDeviceGetName(IntPtr dispositivo, StringBuilder nombre, uint largo);
    [DllImport("nvml.dll")] static extern int nvmlDeviceGetUtilizationRates(IntPtr dispositivo, out NvmlUtilizacion uso);
    [DllImport("nvml.dll")] static extern int nvmlDeviceGetMemoryInfo(IntPtr dispositivo, out NvmlMemoria memoria);
    [DllImport("nvml.dll")] static extern int nvmlDeviceGetTemperature(IntPtr dispositivo, int sensor, out uint temperatura);
}
