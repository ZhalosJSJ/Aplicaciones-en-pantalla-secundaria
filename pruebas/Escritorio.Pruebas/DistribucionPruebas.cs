using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

/// <summary>Cómo se acomodan los widgets en columnas y filas, y el imán al moverlos.</summary>
public class DistribucionPruebas
{
    static readonly Rect Trabajo = new(1920, 0, 1920, 1032);  // segunda pantalla Full HD, sin la barra de tareas
    const int M = 12;

    // Los ocho widgets de fábrica, con su tamaño.
    static readonly Geometria.Apilable[] Todos =
    [
        new("reloj", 280, 120), new("baterias", 300, 240), new("reproductor", 340, 200), new("rendimiento", 300, 150),
        new("notas", 320, 260), new("carpeta", 340, 260), new("calendario", 340, 420), new("portapapeles", 320, 380),
    ];

    static void NadaSeMontaNiSeSale(IEnumerable<Rect> rects)
    {
        var lista = rects.ToList();
        foreach (var r in lista)
        {
            Assert.Equal(r, Geometria.Dentro(r, Trabajo));
            Assert.DoesNotContain(lista, o => o != r && o.X < r.Derecha && r.X < o.Derecha && o.Y < r.Abajo && r.Y < o.Abajo);
        }
    }

    [Theory]
    [InlineData(null, "derecha", true)]
    [InlineData("derecha", "arriba", true)]
    [InlineData("derecha", "derecha", false)]
    [InlineData("derecha", null, false)]  // en su lugar: lo movido a mano sigue contando
    [InlineData(null, null, false)]
    public void AlCambiarLaFormaDeAcomodarSeEmpiezaDeNuevo(string? antes, string? ahora, bool deNuevo)
    {
        static Config Con(string? apilar) => new() { Escritorios = { ["trabajo"] = new Escritorio { Apilar = apilar } } };
        Assert.Equal(deNuevo, Con(ahora).AcomodaDeNuevo("trabajo", Con(antes)));
        Assert.Equal(ahora is not null, Con(ahora).AcomodaDeNuevo("trabajo", new Config()));  // recién creado
        Assert.False(Con(ahora).AcomodaDeNuevo(null, Con(antes)));  // modo libre
        Assert.False(Con(ahora).AcomodaDeNuevo("otro", Con(antes)));
    }

    [Theory]
    [InlineData("derecha")]
    [InlineData("izquierda")]
    [InlineData("arriba")]
    [InlineData("abajo")]
    public void LosOchoWidgetsCabenSinMontarse(string lado)
    {
        foreach (var parejos in new[] { false, true })
        {
            var pila = Geometria.Apilar(Trabajo, Todos, lado, M, parejos);
            Assert.Equal(8, pila.Posiciones.Count);
            NadaSeMontaNiSeSale(pila.Posiciones.Values);
            // Las demás ventanas tienen su lugar, y no pisan ningún widget.
            var libre = Geometria.ZonaLibre(Trabajo, pila.Franja, lado, M);
            NadaSeMontaNiSeSale(pila.Posiciones.Values.Append(libre));
        }
    }

    [Fact]
    public void LoQueNoCabeEnLaColumnaSigueEnOtraHaciaAdentro()
    {
        var pila = Geometria.Apilar(Trabajo, [new("a", 300, 600), new("b", 340, 600), new("c", 200, 300)], "derecha", M);
        Assert.Equal(new Rect(Trabajo.Derecha - M - 300, M, 300, 600), pila.Posiciones["a"]);
        int segunda = Trabajo.Derecha - M - 300 - M;  // borde derecho de la segunda columna
        Assert.Equal(new Rect(segunda - 340, M, 340, 600), pila.Posiciones["b"]);
        Assert.Equal(new Rect(segunda - 200, M + 600 + M, 200, 300), pila.Posiciones["c"]);
        Assert.Equal(new Rect(segunda - 340, 0, 300 + M + 340, Trabajo.Alto), pila.Franja);
    }

    [Fact]
    public void ALaIzquierdaLaSegundaColumnaVaALaDerechaDeLaPrimera()
    {
        var pila = Geometria.Apilar(Trabajo, [new("a", 300, 600), new("b", 340, 600)], "izquierda", M);
        Assert.Equal(Trabajo.X + M, pila.Posiciones["a"].X);
        Assert.Equal(Trabajo.X + M + 300 + M, pila.Posiciones["b"].X);
    }

    [Fact]
    public void LoQueYaCabiaEnUnaColumnaQuedaIgual()
    {
        // Justo el alto disponible: no pasa a una segunda columna por un píxel.
        int libre = Trabajo.Alto - 2 * M;
        var pila = Geometria.Apilar(Trabajo, [new("a", 300, 500), new("b", 300, libre - 500 - M)], "derecha", M);
        Assert.Equal(pila.Posiciones["a"].X, pila.Posiciones["b"].X);
        Assert.Equal(Trabajo.Abajo - M, pila.Posiciones["b"].Abajo);
    }

    [Fact]
    public void ParejosTienenElMismoAnchoEnLaColumna()
    {
        var pila = Geometria.Apilar(Trabajo, [new("reloj", 280, 120), new("reproductor", 340, 200), new("rendimiento", 300, 150)], "derecha", M, parejos: true);
        Assert.All(pila.Posiciones.Values, r => Assert.Equal((Trabajo.Derecha - M - 340, 340), (r.X, r.Ancho)));
        Assert.Equal([120, 200, 150], pila.Posiciones.Values.Select(r => r.Alto));  // el alto no cambia
    }

    [Theory]
    [InlineData("arriba", M)]
    [InlineData("abajo", 1032 - M - 240)]
    public void EnFilaVanCentradosYParejosTienenElMismoAlto(string lado, int y)
    {
        var pila = Geometria.Apilar(Trabajo, [new("reloj", 280, 120), new("baterias", 300, 240)], lado, M, parejos: true);
        int inicio = Trabajo.X + (1920 - 280 - M - 300) / 2;
        Assert.Equal(new Rect(inicio, y, 280, 240), pila.Posiciones["reloj"]);
        Assert.Equal(new Rect(inicio + 280 + M, y, 300, 240), pila.Posiciones["baterias"]);
    }

    [Fact]
    public void EnFilaAbajoSinEmparejarSeApoyanEnElBorde()
    {
        var pila = Geometria.Apilar(Trabajo, [new("reloj", 280, 120), new("baterias", 300, 240)], "abajo", M);
        Assert.All(pila.Posiciones.Values, r => Assert.Equal(Trabajo.Abajo - M, r.Abajo));
        Assert.Equal(120, pila.Posiciones["reloj"].Alto);
    }

    [Fact]
    public void EnFilaElDeAltoCeroTomaElDeSuFila()
    {
        var pila = Geometria.Apilar(Trabajo, [new("web", 480, 0), new("baterias", 300, 240)], "arriba", M);
        Assert.Equal(240, pila.Posiciones["web"].Alto);
        // Si todos son de alto 0, un tercio de la pantalla.
        Assert.Equal((Trabajo.Alto - 2 * M) / 3, Geometria.Apilar(Trabajo, [new("web", 480, 0)], "arriba", M).Posiciones["web"].Alto);
    }

    [Fact]
    public void SiNoCabenNiEnTodaLaPantallaNingunoSeSale()
    {
        var muchos = Enumerable.Range(0, 30).Select(i => new Geometria.Apilable($"w{i}", 500, 500)).ToList();
        foreach (var lado in Geometria.LadosDePila)
        {
            var pila = Geometria.Apilar(Trabajo, muchos, lado, M);
            Assert.Equal(30, pila.Posiciones.Count);
            Assert.All(pila.Posiciones.Values, r => Assert.Equal(r, Geometria.Dentro(r, Trabajo)));
            Assert.True(Geometria.ZonaLibre(Trabajo, pila.Franja, lado, M) is { Ancho: >= 100, Alto: >= 100 });
        }
    }

    [Fact]
    public void LaZonaLibreArribaYAbajo()
    {
        Assert.Equal(new Rect(Trabajo.X, M + 240 + M, 1920, 1032 - 240 - 2 * M), Geometria.ZonaLibre(Trabajo, new Rect(Trabajo.X, M, 1920, 240), "arriba", M));
        Assert.Equal(new Rect(Trabajo.X, 0, 1920, 1032 - 240 - 2 * M), Geometria.ZonaLibre(Trabajo, new Rect(Trabajo.X, 1032 - M - 240, 1920, 240), "abajo", M));
    }

    [Fact]
    public void SinSeparacionQuedanPegados()
    {
        var pila = Geometria.Apilar(Trabajo, [new("a", 300, 200), new("b", 300, 200)], "derecha", 0);
        Assert.Equal(new Rect(Trabajo.Derecha - 300, 0, 300, 200), pila.Posiciones["a"]);
        Assert.Equal(200, pila.Posiciones["b"].Y);
    }

    // --- Imán ---

    static readonly Rect Vecino = new(2500, 300, 300, 240);

    static Rect Mover(int x, int y, params Rect[] otros) => Geometria.Iman(new Rect(x, y, 280, 120), Trabajo, otros, M, 10);

    [Fact]
    public void LejosDeTodoNoSePega() => Assert.Equal(new Rect(2200, 600, 280, 120), Mover(2200, 600));

    [Theory]
    [InlineData(1920 + 7, 1920 + M)]                // entre el borde y el margen: al que esté más cerca
    [InlineData(1920 + 4, 1920)]
    [InlineData(1920 + 21, 1920 + M)]
    [InlineData(3840 - 280 - 20, 3840 - 280 - M)]   // borde derecho
    [InlineData(1920 + 820 + 7, 1920 + 820)]        // centrado en la pantalla
    public void SePegaALaPantalla(int x, int esperado) => Assert.Equal(esperado, Mover(x, 600).X);

    [Fact]
    public void SePegaAlLadoDeOtroWidgetConElMargen()
    {
        Assert.Equal(Vecino.Derecha + M, Mover(Vecino.Derecha + 18, 350, Vecino).X);
        Assert.Equal(Vecino.X - M - 280, Mover(Vecino.X - 280 - 4, 350, Vecino).X);
        Assert.Equal(Vecino.Abajo + M, Mover(2510, Vecino.Abajo + 6, Vecino).Y);
        Assert.Equal(Vecino.Y - M - 120, Mover(2510, Vecino.Y - 120 - 19, Vecino).Y);
    }

    [Fact]
    public void SeAlineaConLosBordesDeOtroAunqueEsteLejos()
    {
        var r = Mover(Vecino.X + 8, 800, Vecino);
        Assert.Equal((Vecino.X, 800), (r.X, r.Y));
        Assert.Equal(Vecino.Derecha - 280, Mover(Vecino.Derecha - 280 - 7, 800, Vecino).X);
        // Al lado y a la misma altura: los dos ejes a la vez.
        Assert.Equal(new Rect(Vecino.Derecha + M, Vecino.Y, 280, 120), Mover(Vecino.Derecha + 15, Vecino.Y - 6, Vecino));
    }

    [Fact]
    public void AlLadoSoloCuentaSiEstanFrenteAFrente()
    {
        // Muy por debajo del vecino, su costado con margen no atrae.
        Assert.Equal(Vecino.Derecha + M + 3, Mover(Vecino.Derecha + M + 3, 800, Vecino).X);
    }

    [Fact]
    public void ElImanNuncaCambiaElTamano() => Assert.All(
        Enumerable.Range(0, 200).Select(i => Mover(1900 + i * 11, i * 6, Vecino)), r => Assert.Equal((280, 120), (r.Ancho, r.Alto)));
}
