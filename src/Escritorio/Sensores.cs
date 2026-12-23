namespace Escritorio;

/// <summary>
/// Lectura de los sensores de la tarjeta AMD (ADL, «PMLog»: 256 pares soportado/valor) y validación
/// de lo que entregan los controladores. Puro, con pruebas.
/// </summary>
public static class Sensores
{
    // Índices de ADL_PMLOG_SENSORS (adl_defines.h).
    public const int ActividadGrafica = 19;
    public const int TemperaturaBorde = 8;
    public const int TemperaturaMemoria = 9;
    public const int TemperaturaPuntoCaliente = 27;

    /// <summary>Una temperatura creíble en °C; los controladores dan 0 o basura cuando el sensor no responde.</summary>
    public static int? Grados(bool soportado, long valor) => soportado && valor > 0 && valor < 150 ? (int)valor : null;

    public static int? Porcentaje(bool soportado, long valor) => soportado && valor >= 0 && valor <= 100 ? (int)valor : null;

    /// <summary>Lo que importa de un PMLog: (soportado, valor) por índice.</summary>
    public static (int? Uso, int? Borde, int? PuntoCaliente, int? Memoria) LeerPmLog(IReadOnlyList<(bool Soportado, int Valor)> sensores)
    {
        (bool, int) En(int indice) => indice < sensores.Count ? sensores[indice] : (false, 0);
        var uso = En(ActividadGrafica);
        var borde = En(TemperaturaBorde);
        var punto = En(TemperaturaPuntoCaliente);
        var memoria = En(TemperaturaMemoria);
        return (Porcentaje(uso.Item1, uso.Item2), Grados(borde.Item1, borde.Item2), Grados(punto.Item1, punto.Item2), Grados(memoria.Item1, memoria.Item2));
    }
}
