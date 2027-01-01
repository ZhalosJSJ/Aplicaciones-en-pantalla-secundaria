using System.Diagnostics;
using Xunit;

namespace Escritorio.Pruebas;

public sealed class ArchivosPruebas : IDisposable
{
    readonly string carpeta = Directory.CreateTempSubdirectory("escritorio-").FullName;

    public void Dispose()
    {
        try
        {
            Directory.Delete(carpeta, recursive: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
        }
    }

    [Fact]
    public void ReemplazaUnArchivoLibre()
    {
        string origen = Path.Combine(carpeta, "nuevo"), destino = Path.Combine(carpeta, "programa", "app.exe");
        File.WriteAllText(origen, "nuevo");
        Assert.False(Archivos.Reemplazar(origen, destino));
        File.WriteAllText(destino, "viejo");
        Assert.False(Archivos.Reemplazar(origen, destino));
        Assert.Equal("nuevo", File.ReadAllText(destino));
    }

    [Fact]
    public void ReemplazaUnArchivoDeSoloLectura()
    {
        string origen = Path.Combine(carpeta, "nuevo"), destino = Path.Combine(carpeta, "app.exe");
        File.WriteAllText(origen, "nuevo");
        File.WriteAllText(destino, "viejo");
        File.SetAttributes(destino, FileAttributes.ReadOnly);
        if (OperatingSystem.IsWindows())
            Assert.Throws<UnauthorizedAccessException>(() => File.Copy(origen, destino, overwrite: true));
        Assert.False(Archivos.Reemplazar(origen, destino, intentos: 1));
        Assert.Equal("nuevo", File.ReadAllText(destino));
        Assert.False(File.GetAttributes(destino).HasFlag(FileAttributes.ReadOnly));
    }

    /// <summary>Solo en Windows, que es donde un programa abierto no se deja sobrescribir.</summary>
    [Fact]
    public void ReemplazaUnProgramaAbierto()
    {
        if (!OperatingSystem.IsWindows())
            return;
        string origen = Path.Combine(carpeta, "nuevo"), destino = Path.Combine(carpeta, "app.exe");
        File.WriteAllText(origen, "nuevo");
        File.Copy(Path.Combine(Environment.SystemDirectory, "PING.EXE"), destino);
        using var abierto = Process.Start(new ProcessStartInfo(destino, "-n 60 127.0.0.1") { UseShellExecute = false, CreateNoWindow = true })!;
        try
        {
            Assert.ThrowsAny<IOException>(() => File.Copy(origen, destino, overwrite: true));
            Assert.True(Archivos.Reemplazar(origen, destino, intentos: 2, espera: 50));
            Assert.Equal("nuevo", File.ReadAllText(destino));
            Assert.False(abierto.HasExited);
        }
        finally
        {
            abierto.Kill();
            abierto.WaitForExit();
        }
    }
}
