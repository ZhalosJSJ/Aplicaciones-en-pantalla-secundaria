using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

public class CalendarioPruebas
{
    static Evento E(string fecha, string? hora = null, string? repetir = null, int? aviso = null, string titulo = "Reunión") =>
        new() { Id = Calendario.NuevoId(), Titulo = titulo, Fecha = fecha, Hora = hora, Repetir = repetir, Aviso = aviso };

    static DateOnly D(string texto) => Calendario.Fecha(texto)!.Value;

    [Fact]
    public void UnEventoSinRepetirSoloOcurreSuDia()
    {
        var e = E("2026-12-14");
        Assert.True(Calendario.Ocurre(e, D("2026-12-14")));
        Assert.False(Calendario.Ocurre(e, D("2026-12-15")));
    }

    [Fact]
    public void LasRepeticionesEmpiezanEnSuFecha()
    {
        Assert.False(Calendario.Ocurre(E("2026-12-14", repetir: "diaria"), D("2026-12-13")));
        Assert.True(Calendario.Ocurre(E("2026-12-14", repetir: "diaria"), D("2027-03-01")));
        Assert.True(Calendario.Ocurre(E("2026-12-14", repetir: "semanal"), D("2026-12-21")));
        Assert.False(Calendario.Ocurre(E("2026-12-14", repetir: "semanal"), D("2026-12-22")));
        Assert.True(Calendario.Ocurre(E("2026-12-14", repetir: "anual"), D("2030-12-14")));
    }

    [Fact]
    public void UnMensualDel31NoApareceEnMesesCortos()
    {
        var e = E("2026-01-31", repetir: "mensual");
        Assert.True(Calendario.Ocurre(e, D("2026-03-31")));
        Assert.False(Calendario.Ocurre(e, D("2026-02-28")));
        Assert.False(Calendario.Ocurre(e, D("2026-04-30")));
    }

    [Fact]
    public void UnAnualDel29DeFebreroSoloEnBisiestos()
    {
        var e = E("2024-02-29", repetir: "anual");
        Assert.False(Calendario.Ocurre(e, D("2026-02-28")));
        Assert.True(Calendario.Ocurre(e, D("2028-02-29")));
    }

    [Fact]
    public void ElAvisoLlegaUnaVezEnSuIntervalo()
    {
        var datos = new DatosCalendario { Eventos = { E("2026-12-14", "10:00", aviso: 10) } };
        var antes = Calendario.AvisosEntre(datos, new DateTime(2026, 12, 14, 9, 49, 30), new DateTime(2026, 12, 14, 9, 49, 45));
        var justo = Calendario.AvisosEntre(datos, new DateTime(2026, 12, 14, 9, 49, 45), new DateTime(2026, 12, 14, 9, 50, 0));
        var despues = Calendario.AvisosEntre(datos, new DateTime(2026, 12, 14, 9, 50, 0), new DateTime(2026, 12, 14, 9, 50, 15));
        Assert.Empty(antes);
        Assert.Single(justo);
        Assert.Equal(new DateTime(2026, 12, 14, 10, 0, 0), justo[0].Inicio);
        Assert.Empty(despues);
    }

    [Fact]
    public void ElAvisoDeUnEventoDeMananaPuedeCaerHoy()
    {
        // A las 00:15 con aviso de 30 min: avisa a las 23:45 del día anterior.
        var datos = new DatosCalendario { Eventos = { E("2026-12-15", "00:15", aviso: 30) } };
        var avisos = Calendario.AvisosEntre(datos, new DateTime(2026, 12, 14, 23, 44, 50), new DateTime(2026, 12, 14, 23, 45, 5));
        Assert.Single(avisos);
    }

    [Fact]
    public void SinHoraOSinAvisoNoAvisa()
    {
        var datos = new DatosCalendario { Eventos = { E("2026-12-14", aviso: 0), E("2026-12-14", "10:00") } };
        Assert.Empty(Calendario.AvisosEntre(datos, new DateTime(2026, 12, 13), new DateTime(2026, 12, 15)));
    }

    [Fact]
    public void LosEventosRepetidosAvisanCadaDia()
    {
        var datos = new DatosCalendario { Eventos = { E("2026-12-01", "08:00", "diaria", 0) } };
        Assert.Equal(3, Calendario.AvisosEntre(datos, new DateTime(2026, 12, 14, 7, 0, 0), new DateTime(2026, 12, 16, 9, 0, 0)).Count);
    }

    [Theory]
    [InlineData(10, "10:00 · Reunión (en 10 min)")]
    [InlineData(0, "10:00 · Reunión (ahora)")]
    [InlineData(60, "10:00 · Reunión (en 1 h)")]
    [InlineData(90, "10:00 · Reunión (en 1 h 30 min)")]
    public void TextoDelAviso(int minutosAntes, string esperado)
    {
        var aviso = new Calendario.Aviso(E("2026-12-14", "10:00"), new DateTime(2026, 12, 14, 10, 0, 0));
        Assert.Equal(esperado, Calendario.TextoAviso(aviso, aviso.Inicio.AddMinutes(-minutosAntes)));
    }

    [Fact]
    public void NormalizarDescartaLoInvalidoYAcota()
    {
        var datos = new DatosCalendario
        {
            Eventos =
            {
                E("2026-13-40"),
                new Evento { Id = "a", Titulo = "  ", Fecha = "2026-12-14" },
                new Evento { Id = "x", Titulo = new string('t', 500), Fecha = "2026-12-14", Hora = "9:05", Repetir = "cada rato", Aviso = 10 },
                new Evento { Id = "x", Titulo = "Sin hora", Fecha = "2026-12-14", Aviso = 10 },
            },
            Tareas = { new Tarea { Id = "t", Texto = "Comprar pan", Fecha = "mañana" }, new Tarea { Texto = " " } },
        };
        var limpio = Calendario.Normalizar(datos);
        Assert.Equal(2, limpio.Eventos.Count);
        var primero = limpio.Eventos[0];
        Assert.Equal(Calendario.MaxTitulo, primero.Titulo.Length);
        Assert.Equal("09:05", primero.Hora);
        Assert.Null(primero.Repetir);
        Assert.Equal(10, primero.Aviso);
        Assert.NotEqual(primero.Id, limpio.Eventos[1].Id);  // ids repetidos se rehacen
        Assert.Null(limpio.Eventos[1].Aviso);  // sin hora no hay aviso
        Assert.Single(limpio.Tareas);
        Assert.Null(limpio.Tareas[0].Fecha);
    }
}
