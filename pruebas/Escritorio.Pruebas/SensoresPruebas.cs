using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

public class SensoresPruebas
{
    [Theory]
    [InlineData(true, 60, 60)]
    [InlineData(true, 0, null)]
    [InlineData(true, -5, null)]
    [InlineData(true, 255, null)]
    [InlineData(false, 60, null)]
    public void SoloTemperaturasCreibles(bool soportado, long valor, int? esperado) =>
        Assert.Equal(esperado, Sensores.Grados(soportado, valor));

    [Fact]
    public void LeePmLogDeAmd()
    {
        var sensores = Enumerable.Repeat((false, 0), 256).ToList();
        sensores[Sensores.ActividadGrafica] = (true, 87);
        sensores[Sensores.TemperaturaBorde] = (true, 60);
        sensores[Sensores.TemperaturaPuntoCaliente] = (true, 68);
        var (uso, borde, punto, memoria) = Sensores.LeerPmLog(sensores);
        Assert.Equal(87, uso);
        Assert.Equal(60, borde);
        Assert.Equal(68, punto);
        Assert.Null(memoria);
    }

    [Fact]
    public void PmLogCortoNoFalla()
    {
        var (uso, borde, _, _) = Sensores.LeerPmLog([]);
        Assert.Null(uso);
        Assert.Null(borde);
    }
}
