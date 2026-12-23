using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

public class MemoriaPruebas
{
    const long MB = 1024L * 1024;

    [Fact]
    public void PorDebajoDelAvisoNoHaceNada() =>
        Assert.Equal(Memoria.Accion.Nada, Memoria.Decidir(800 * MB, false, null));

    [Fact]
    public void AvisaUnaSolaVez()
    {
        Assert.Equal(Memoria.Accion.Avisar, Memoria.Decidir(Memoria.Aviso, false, null));
        Assert.Equal(Memoria.Accion.Nada, Memoria.Decidir(Memoria.Aviso + 10 * MB, true, null));
    }

    [Fact]
    public void AlLlegarAlLimiteSeReinicia() =>
        Assert.Equal(Memoria.Accion.Reiniciar, Memoria.Decidir(Memoria.Limite, true, null));

    [Fact]
    public void SiVuelveAPasarseRecienReiniciadaSeCierra() =>
        Assert.Equal(Memoria.Accion.Cerrar, Memoria.Decidir(Memoria.Limite, false, TimeSpan.FromMinutes(3)));

    [Fact]
    public void ReiniciadaHaceRatoSeVuelveAReiniciar() =>
        Assert.Equal(Memoria.Accion.Reiniciar, Memoria.Decidir(Memoria.Limite, false, TimeSpan.FromHours(2)));

    [Theory]
    [InlineData(310 * MB, "310 MB")]
    [InlineData(1536 * MB, "1,5 GB")]
    [InlineData(2048 * MB, "2,0 GB")]
    public void FormateaEnMbOGb(long bytes, string esperado) =>
        Assert.Equal(esperado, Memoria.Formatear(bytes));

    [Fact]
    public void TextoDeLaBandeja()
    {
        Assert.Equal("Escritorio", Memoria.TextoBandeja(null, 3));
        Assert.Equal("Escritorio: 310 MB de memoria (1 widget)", Memoria.TextoBandeja(310 * MB, 1));
        Assert.Equal("Escritorio: 310 MB de memoria (4 widgets)", Memoria.TextoBandeja(310 * MB, 4));
    }
}
