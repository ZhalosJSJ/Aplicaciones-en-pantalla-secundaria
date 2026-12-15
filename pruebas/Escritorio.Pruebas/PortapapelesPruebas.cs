using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

public class PortapapelesPruebas
{
    static readonly DateTime Ahora = new(2026, 12, 14, 10, 0, 0);

    [Theory]
    [InlineData("", 0)]
    [InlineData("hola", 1)]
    [InlineData("  hola   mundo\n\tde nuevo ", 4)]
    public void CuentaPalabras(string texto, int esperadas) =>
        Assert.Equal(esperadas, Portapapeles.Palabras(texto));

    [Theory]
    [InlineData("WindowsTerminal", true)]
    [InlineData("windowsterminal.exe", true)]
    [InlineData("mintty", true)]
    [InlineData("pwsh", true)]
    [InlineData("chrome", false)]
    [InlineData("Code", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ReconoceTerminales(string? proceso, bool esperado) =>
        Assert.Equal(esperado, Portapapeles.EsTerminal(proceso));

    [Fact]
    public void LoCopiadoVaALaHojaActivaPrimero()
    {
        var datos = new DatosPortapapeles();
        Assert.True(Portapapeles.Agregar(datos, "uno", Ahora));
        Assert.True(Portapapeles.Agregar(datos, "dos", Ahora));
        var hoja = Assert.Single(datos.Hojas);
        Assert.Equal(Portapapeles.NombrePorDefecto, hoja.Nombre);
        Assert.Equal(["dos", "uno"], hoja.Elementos.Select(r => r.Texto));
    }

    [Fact]
    public void NoSeRepiteYLoYaCopiadoSube()
    {
        var datos = new DatosPortapapeles();
        Portapapeles.Agregar(datos, "uno", Ahora);
        Portapapeles.Agregar(datos, "dos", Ahora);
        var id = datos.Hojas[0].Elementos[1].Id;
        Assert.False(Portapapeles.Agregar(datos, "dos", Ahora));
        Assert.True(Portapapeles.Agregar(datos, "uno", Ahora));
        Assert.Equal(["uno", "dos"], datos.Hojas[0].Elementos.Select(r => r.Texto));
        Assert.Equal(id, datos.Hojas[0].Elementos[0].Id);
    }

    [Fact]
    public void NoGuardaVaciosNiTextosDeMasDe2000Palabras()
    {
        var datos = new DatosPortapapeles();
        Assert.False(Portapapeles.Agregar(datos, "   ", Ahora));
        Assert.False(Portapapeles.Agregar(datos, string.Join(' ', Enumerable.Repeat("p", Portapapeles.MaxPalabras + 1)), Ahora));
        Assert.True(Portapapeles.Agregar(datos, string.Join(' ', Enumerable.Repeat("p", Portapapeles.MaxPalabras)), Ahora));
    }

    [Fact]
    public void CadaHojaGuardaComoMuchoElMaximo()
    {
        var datos = new DatosPortapapeles();
        for (int i = 0; i < Portapapeles.MaxPorHoja + 5; i++)
            Portapapeles.Agregar(datos, $"t{i}", Ahora);
        Assert.Equal(Portapapeles.MaxPorHoja, datos.Hojas[0].Elementos.Count);
        Assert.Equal($"t{Portapapeles.MaxPorHoja + 4}", datos.Hojas[0].Elementos[0].Texto);
    }

    [Fact]
    public void UnaHojaNuevaPasaASerLaActivaYTieneSuPropioHistorial()
    {
        var datos = new DatosPortapapeles();
        Portapapeles.Agregar(datos, "general", Ahora);
        var trabajo = Portapapeles.CrearHoja(datos, "Trabajo")!;
        Portapapeles.Agregar(datos, "del trabajo", Ahora);
        Assert.Equal(trabajo.Id, datos.Activa);
        Assert.Equal(["del trabajo"], trabajo.Elementos.Select(r => r.Texto));
        Assert.Equal(["general"], datos.Hojas[0].Elementos.Select(r => r.Texto));
        Assert.Equal("trabajo 2", Portapapeles.CrearHoja(datos, "trabajo")!.Nombre);
    }

    [Fact]
    public void BorrarUnaHojaDescartaSuHistorial()
    {
        var datos = new DatosPortapapeles();
        Portapapeles.Agregar(datos, "general", Ahora);
        var trabajo = Portapapeles.CrearHoja(datos, "Trabajo")!;
        Portapapeles.Agregar(datos, "secreto", Ahora);
        Assert.True(Portapapeles.BorrarHoja(datos, trabajo.Id));
        Assert.DoesNotContain(datos.Hojas.SelectMany(h => h.Elementos), r => r.Texto == "secreto");
        Assert.Equal(datos.Hojas[0].Id, datos.Activa);
    }

    [Fact]
    public void BorrarLaUltimaHojaDejaUnaGeneralVacia()
    {
        var datos = new DatosPortapapeles();
        Portapapeles.Agregar(datos, "algo", Ahora);
        Assert.True(Portapapeles.BorrarHoja(datos, datos.Activa));
        var hoja = Assert.Single(datos.Hojas);
        Assert.Empty(hoja.Elementos);
        Assert.Equal(hoja.Id, datos.Activa);
    }

    [Fact]
    public void RenombrarElegirBorrarYVaciar()
    {
        var datos = new DatosPortapapeles();
        Portapapeles.Agregar(datos, "a", Ahora);
        Portapapeles.Agregar(datos, "b", Ahora);
        var general = datos.Hojas[0];
        Portapapeles.CrearHoja(datos, null);
        Assert.False(Portapapeles.Renombrar(datos, general.Id, "  "));
        Assert.True(Portapapeles.Renombrar(datos, general.Id, " Casa "));
        Assert.Equal("Casa", general.Nombre);
        Assert.True(Portapapeles.Elegir(datos, general.Id));
        Assert.False(Portapapeles.Elegir(datos, "no-existe"));
        Assert.True(Portapapeles.BorrarRecorte(datos, general.Id, general.Elementos[0].Id));
        Assert.Equal(["a"], general.Elementos.Select(r => r.Texto));
        Assert.True(Portapapeles.Vaciar(datos, general.Id));
        Assert.False(Portapapeles.Vaciar(datos, general.Id));
    }

    [Fact]
    public void NormalizarArreglaLoLeidoDelArchivo()
    {
        var datos = new DatosPortapapeles
        {
            Activa = "nada",
            Hojas =
            {
                new Hoja { Id = "a", Nombre = " ", Elementos = { new Recorte { Texto = "x" }, new Recorte { Id = "r", Texto = "" } } },
                new Hoja { Id = "a", Nombre = "Otra" },
            },
        };
        var limpio = Portapapeles.Normalizar(datos);
        Assert.Equal(2, limpio.Hojas.Count);
        Assert.NotEqual(limpio.Hojas[0].Id, limpio.Hojas[1].Id);
        Assert.Equal("Hoja", limpio.Hojas[0].Nombre);
        Assert.Single(limpio.Hojas[0].Elementos);
        Assert.Equal("a", limpio.Activa);
    }
}
