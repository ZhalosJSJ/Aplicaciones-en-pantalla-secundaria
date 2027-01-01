namespace Escritorio;

/// <summary>Reemplazo de un archivo que puede seguir en uso. Sin dependencias de Windows (con pruebas).</summary>
public static class Archivos
{
    /// <summary>
    /// Copia <paramref name="origen"/> sobre <paramref name="destino"/>. Si sigue bloqueado tras varios intentos
    /// (recién cerrado, o lo revisa el antivirus), lo aparta con otro nombre: Windows deja renombrar un .exe en uso
    /// aunque no deje escribirlo. True si hubo que apartarlo.
    /// Un .exe en ejecución da UnauthorizedAccessException y no IOException: hay que atender las dos.
    /// </summary>
    public static bool Reemplazar(string origen, string destino, int intentos = 10, int espera = 300)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
        for (int intento = 1; ; intento++)
        {
            try
            {
                File.Copy(origen, destino, overwrite: true);
                return false;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                if (intento >= intentos)
                    break;
                Thread.Sleep(espera);
            }
        }
        string apartado = Path.ChangeExtension(destino, $".viejo-{Environment.ProcessId}");
        File.Move(destino, apartado, overwrite: true);
        try
        {
            File.Copy(origen, destino);
        }
        catch
        {
            // Que no quede sin programa: vuelve el que estaba.
            File.Move(apartado, destino, overwrite: true);
            throw;
        }
        return true;
    }
}
