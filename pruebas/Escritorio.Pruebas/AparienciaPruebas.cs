using System.Text.Json;
using System.Text.RegularExpressions;
using Escritorio;
using Xunit;

namespace Escritorio.Pruebas;

public class AparienciaPruebas
{
    [Theory]
    [InlineData("acrilico", "acrilico")]
    [InlineData("Acrílico", "acrilico")]
    [InlineData(" desenfoque ", "desenfoque")]
    [InlineData("mica", "ninguno")]
    [InlineData(null, "ninguno")]
    [InlineData("", "ninguno")]
    public void ElEfectoDesconocidoQuedaEnNinguno(string? pedido, string esperado) =>
        Assert.Equal(esperado, Apariencia.Efecto(pedido));

    [Theory]
    [InlineData(1.5, 1)]
    [InlineData(0.05, 0.2)]
    [InlineData(0.8, 0.8)]
    [InlineData(0, 0)]      // sin fondo
    [InlineData(-1, 0)]
    [InlineData(double.NaN, 1)]
    public void LaOpacidadSeLimita(double pedida, double esperada) =>
        Assert.Equal(esperada, Apariencia.Opacidad(pedida));

    [Theory]
    [InlineData(0, 100)]
    [InlineData(10, 50)]
    [InlineData(500, 200)]
    [InlineData(125, 125)]
    public void ElZoomSeLimita(int pedido, int esperado) =>
        Assert.Equal(esperado, Apariencia.Zoom(pedido));

    [Fact]
    public void SinEfectoNiTransparenciaLaVentanaEsOpaca()
    {
        Assert.Equal(1, Apariencia.FondoDePagina("ninguno", 1));
        Assert.Null(Apariencia.EfectoDeVentana("ninguno", 1));
    }

    [Fact]
    public void ConEfectoElFondoDejaPasarLoDeAtrasAunqueLaOpacidadSeaCompleta()
    {
        Assert.Equal(0.6, Apariencia.FondoDePagina("acrilico", 1));
        Assert.Equal("acrilico", Apariencia.EfectoDeVentana("acrilico", 1));
        Assert.Equal(0.3, Apariencia.FondoDePagina("desenfoque", 0.5));
    }

    [Fact]
    public void SinEfectoLaOpacidadBajaTambienEsTraslucida()
    {
        Assert.Equal(0.7, Apariencia.FondoDePagina("ninguno", 0.7));
        Assert.Equal("transparente", Apariencia.EfectoDeVentana("ninguno", 0.7));
    }

    [Theory]
    [InlineData("ninguno")]
    [InlineData("acrilico")]
    [InlineData("desenfoque")]
    public void SinFondoNuncaLlevaEfecto(string efecto)
    {
        // Con acrílico se vería el rectángulo desenfocado detrás del texto.
        Assert.Equal(0, Apariencia.FondoDePagina(efecto, 0));
        Assert.Equal("transparente", Apariencia.EfectoDeVentana(efecto, 0));
    }

    [Theory]
    [InlineData(100, 280, 280)]
    [InlineData(125, 280, 350)]
    [InlineData(125, 0, 0)]       // alto 0 = todo el alto: sigue siendo 0
    [InlineData(0, 280, 280)]     // sin valor: como viene
    [InlineData(999, 100, 200)]
    [InlineData(10, 100, 70)]
    public void ElTamanoGeneralEscalaLasMedidas(int tamano, int medida, int esperada) =>
        Assert.Equal(esperada, Apariencia.ConTamano(medida, tamano));

    [Theory]
    [InlineData(-5, Geometria.Margen)]
    [InlineData(0, 0)]
    [InlineData(20, 20)]
    [InlineData(500, 60)]
    public void LaSeparacionSeLimita(int pedida, int esperada) => Assert.Equal(esperada, Apariencia.Separacion(pedida));

    [Theory]
    [InlineData("#FF4D6D", "#ff4d6d")]
    [InlineData("#f46", "#ff4466")]
    [InlineData("Windows", "windows")]
    [InlineData("rojo", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void ElAcentoEsUnColorOElDeWindows(string? pedido, string? esperado) => Assert.Equal(esperado, Apariencia.Acento(pedido));

    [Theory]
    [InlineData("reloj", "Analogico", "analogico")]
    [InlineData("reloj", "no-existe", "clasico")]
    [InlineData("reloj", null, "clasico")]
    [InlineData("reproductor", "ondas", "ondas")]
    [InlineData("ajustes", "lo-que-sea", null)]
    [InlineData(null, "x", null)]
    public void ElDisenoDesconocidoQuedaEnElPrimero(string? integrado, string? pedido, string? esperado) =>
        Assert.Equal(esperado, Apariencia.Diseno(integrado, pedido));

    [Fact]
    public void CadaWidgetIncluidoConPaginaPropiaTieneDisenos()
    {
        foreach (var widget in Config.PorDefecto().Widgets.Values.Where(w => w.Integrado is not null))
            Assert.True(Apariencia.Disenos.ContainsKey(widget.Integrado!), $"Falta la lista de diseños de «{widget.Integrado}»");
        Assert.All(Apariencia.Disenos.Values, lista => Assert.Equal(lista.Length, lista.Distinct().Count()));
    }

    [Fact]
    public void ElNumeroVaConPuntoDecimal() => Assert.Equal("0.85", Apariencia.Numero(0.85));

    [Fact]
    public void UnaConfiguracionAnteriorTraeLosValoresPorDefecto()
    {
        var config = JsonSerializer.Deserialize<Config>("""{"widgets":{"reloj":{"integrado":"reloj"}}}""")!;
        Assert.Equal("ninguno", config.Efecto);
        Assert.Equal(1, config.Widgets["reloj"].Opacidad);
        Assert.Equal(100, config.Widgets["reloj"].Zoom);
        Assert.Equal(("azul", "figtree", "redondeadas"), (config.Tono, config.Letra, config.Esquinas));
        Assert.Equal((100, Geometria.Margen, true), (config.Tamano, config.Separacion, config.Iman));
        // Todo lo que no dice queda como se veía antes.
        Assert.Equal(new Aspecto { Diseno = "clasico" }, config.AspectoDe(config.Widgets["reloj"], null));
    }

    [Fact]
    public void ElAspectoUsaLoDelEscritorioYSiNoLoGeneral()
    {
        var config = new Config { Tema = "claro", Tono = "grafito", Acento = "windows", Letra = "serif", Esquinas = "Rectas", Efecto = "acrilico", Tamano = 120 };
        var reloj = new AjustesWidget { Integrado = "reloj", Titulo = "Hora", Zoom = 150, Opacidad = 0, Opciones = new() { ["diseno"] = "apilado" } };

        var general = config.AspectoDe(reloj, null);
        Assert.Equal(("claro", "grafito", "windows", "serif", "rectas", "acrilico"), (general.Tema, general.Tono, general.Acento, general.Letra, general.Esquinas, general.Efecto));
        Assert.Equal((0, 180, "apilado", "Hora"), (general.Opacidad, general.Zoom, general.Diseno, general.Titulo));

        var juegos = config.AspectoDe(reloj, new Escritorio { Tema = "oscuro", Tono = "puro", Acento = "#ff4d6d" });
        Assert.Equal(("oscuro", "puro", "#ff4d6d", "serif"), (juegos.Tema, juegos.Tono, juegos.Acento, juegos.Letra));

        // El tema puesto en las opciones del widget manda.
        reloj.Opciones["tema"] = "auto";
        Assert.Equal("auto", config.AspectoDe(reloj, null).Tema);

        // La ventana de configuración lleva los colores, pero ni la letra ni el tamaño: siempre se tiene que poder leer.
        var ajustes = config.AspectoDe(new AjustesWidget { Integrado = "ajustes" }, null);
        Assert.Equal(("claro", "grafito", "figtree", 100), (ajustes.Tema, ajustes.Tono, ajustes.Letra, ajustes.Zoom));
    }

    // --- Las páginas y la app tienen que decir lo mismo ---

    static string Pagina(string ruta) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "integrados", ruta));

    [Fact]
    public void LasPaginasTienenLosDisenosQueOfreceLaApp()
    {
        foreach (var (integrado, disenos) in Apariencia.Disenos)
        {
            var lista = Regex.Match(Pagina($"{integrado}/index.html"), @"(?:Escritorio\.diseno\(|DISENOS = )\[([^\]]+)\]");
            Assert.True(lista.Success, $"No se encontró la lista de diseños en la página de «{integrado}»");
            Assert.Equal(disenos, lista.Groups[1].Value.Split(',').Select(d => d.Trim(' ', '\'')));
        }
    }

    [Fact]
    public void CadaDisenoTieneNombreEnLaConfiguracion()
    {
        var nombres = Regex.Match(Pagina("ajustes/index.html"), @"NOMBRE_DISENO = \{(.*?)\};", RegexOptions.Singleline).Groups[1].Value;
        foreach (var diseno in Apariencia.Disenos.Values.SelectMany(d => d).Distinct())
            Assert.Matches($@"\b{diseno}: '", nombres);
    }

    [Fact]
    public void LosTamanosSugeridosSonDeDisenosQueExisten()
    {
        var medidas = Regex.Match(Pagina("ajustes/index.html"), @"MEDIDAS = \{(.*?)\n    \};", RegexOptions.Singleline).Groups[1].Value;
        var widgets = Regex.Matches(medidas, @"(\w+): \{ (.*?) \},");
        Assert.NotEmpty(widgets);
        foreach (Match widget in widgets)
            foreach (Match medida in Regex.Matches(widget.Groups[2].Value, @"(\w+): \[(\d+), (\d+)\]"))
            {
                Assert.Contains(medida.Groups[1].Value, Apariencia.Disenos[widget.Groups[1].Value]);
                Assert.InRange(int.Parse(medida.Groups[2].Value), 120, 600);  // 120 × 60: el mínimo de la ventana
                Assert.InRange(int.Parse(medida.Groups[3].Value), 60, 600);
            }
    }

    [Theory]
    [InlineData("tonos", "NOMBRE_TONO")]
    [InlineData("letras", "NOMBRE_LETRA")]
    [InlineData("letras", "FAMILIA")]
    [InlineData("lugares", "NOMBRE_LUGAR")]
    public void LoQueSeEligeMirandoTieneNombreEnLaConfiguracion(string que, string lista)
    {
        var nombres = Regex.Match(Pagina("ajustes/index.html"), $@"{lista} = \{{(.*?)\}};").Groups[1].Value;
        foreach (var valor in que switch { "tonos" => Apariencia.Tonos, "letras" => Apariencia.Letras, _ => Geometria.LadosDePila })
            Assert.Matches($@"\b{valor}: '", nombres);
    }

    [Fact]
    public void LosColoresDeCadaTonoSonLosDeLaHojaDeEstilos()
    {
        var css = Pagina("comun/estilo.css");
        foreach (var tono in Apariencia.Tonos)
        {
            var bloque = Regex.Match(css, $@"\[data-tono=""{tono}""\] \{{(.*?)\}}", RegexOptions.Singleline).Groups[1].Value;
            Assert.True(bloque.Length > 0, $"Falta el tono «{tono}» en estilo.css");
            string Color(string variable, bool claro) =>
                Regex.Match(bloque, $@"--{variable}: light-dark\((#[0-9a-f]{{6}}), (#[0-9a-f]{{6}})\)").Groups[claro ? 1 : 2].Value;
            foreach (var claro in new[] { false, true })
                Assert.Equal(Apariencia.PaletaDe(tono, claro), new Paleta(Color("fondo", claro), Color("panel", claro), Color("borde", claro),
                    Color("pista", claro), Color("tinta", claro), Color("tenue", claro), Color("acento", claro)));
        }
    }

    [Fact]
    public void LosColoresDeCadaTonoSeLeen()
    {
        foreach (var tono in Apariencia.Tonos)
            foreach (var claro in new[] { false, true })
            {
                var p = Apariencia.PaletaDe(tono, claro);
                foreach (var fondo in new[] { p.Fondo, p.Panel })
                {
                    Assert.True(Contraste(p.Tinta, fondo) >= 7, $"{tono}: el texto sobre {fondo} da {Contraste(p.Tinta, fondo):0.0}");
                    Assert.True(Contraste(p.Tenue, fondo) >= 4.5, $"{tono}: el texto tenue sobre {fondo} da {Contraste(p.Tenue, fondo):0.0}");
                    Assert.True(Contraste(p.Acento, fondo) >= 4.5, $"{tono}: el acento sobre {fondo} da {Contraste(p.Acento, fondo):0.0}");
                }
            }
    }

    /// <summary>Contraste de WCAG: 4,5 alcanza para texto normal; 7, para leer cómodo.</summary>
    static double Contraste(string a, string b)
    {
        static double Luz(string color)
        {
            double Canal(int i)
            {
                double c = Convert.ToInt32(color.Substring(i, 2), 16) / 255.0;
                return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
            }
            return 0.2126 * Canal(1) + 0.7152 * Canal(3) + 0.0722 * Canal(5);
        }
        double x = Luz(a), y = Luz(b);
        return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }
}
