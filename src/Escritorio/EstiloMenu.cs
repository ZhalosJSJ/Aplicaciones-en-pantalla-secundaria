using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Microsoft.Win32;

namespace Escritorio;

/// <summary>
/// El aspecto del menú de la bandeja: los colores de los widgets, letra más grande, aire entre
/// opciones y esquinas redondeadas, en lugar del menú gris de WinForms.
/// </summary>
internal sealed class EstiloMenu : ToolStripProfessionalRenderer
{
    readonly Color fondo;
    readonly Color encima;
    readonly Color linea;
    readonly Color tinta;
    readonly Color tenue;
    readonly Color acento;

    static readonly Font Letra = CrearLetra();

    EstiloMenu(bool claro, Color? propio)
    {
        fondo = ColorTranslator.FromHtml(claro ? "#ffffff" : "#111b2e");
        encima = ColorTranslator.FromHtml(claro ? "#e8eef6" : "#1f2d48");
        linea = ColorTranslator.FromHtml(claro ? "#e3e9f2" : "#22304a");
        tinta = ColorTranslator.FromHtml(claro ? "#16233a" : "#d9e8ff");
        tenue = ColorTranslator.FromHtml(claro ? "#8a97ab" : "#5f7597");
        acento = propio ?? ColorTranslator.FromHtml(claro ? "#0b7fa8" : "#86e6ff");
        RoundedEdges = false;
    }

    /// <summary>Viste el menú ya construido (y sus submenús) con el tema y el acento actuales.</summary>
    public static void Aplicar(ContextMenuStrip menu, string tema, string? acento)
    {
        var estilo = new EstiloMenu(EsClaro(tema), acento is null ? null : ColorTranslator.FromHtml(acento));
        menu.Renderer = estilo;
        menu.Font = Letra;
        menu.BackColor = estilo.fondo;
        Espaciar(menu, menu.LogicalToDeviceUnits(5));
    }

    static void Espaciar(ToolStripDropDown menu, int aire)
    {
        // El menú principal se reutiliza en cada apertura: se quita antes de poner, para no acumular avisos.
        menu.Opened -= Redondear;
        menu.Opened += Redondear;
        foreach (ToolStripItem item in menu.Items)
        {
            if (item is not ToolStripMenuItem opcion)
                continue;
            opcion.Padding = new Padding(0, aire, 0, aire);
            if (opcion.HasDropDownItems)
                Espaciar(opcion.DropDown, aire);
        }
    }

    static void Redondear(object? sender, EventArgs e)
    {
        if (sender is ToolStripDropDown { IsHandleCreated: true } menu)
            Win32.RedondearEsquinas(menu.Handle);
    }

    static bool EsClaro(string tema) => tema == "claro"
        || (tema == "auto" && Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) is 1);

    static Font CrearLetra()
    {
        // La letra de Windows 11; si faltara, GDI+ la cambia por otra y se nota en el nombre.
        var letra = new Font("Segoe UI Variable Text", 10f);
        if (letra.Name.StartsWith("Segoe UI Variable", StringComparison.OrdinalIgnoreCase))
            return letra;
        letra.Dispose();
        return new Font("Segoe UI", 10f);
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        using var pincel = new SolidBrush(fondo);
        e.Graphics.FillRectangle(pincel, e.AffectedBounds);
    }

    // El borde y la sombra los pone Windows al redondear la ventana.
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Enabled || !(e.Item.Selected || e.Item.Pressed))
            return;
        int margen = e.Item.Height / 9;
        var zona = new Rectangle(margen, 1, e.Item.Width - 2 * margen, e.Item.Height - 2);
        int diametro = Math.Max(4, e.Item.Height / 3);
        using var forma = new GraphicsPath();
        forma.AddArc(zona.X, zona.Y, diametro, diametro, 180, 90);
        forma.AddArc(zona.Right - diametro, zona.Y, diametro, diametro, 270, 90);
        forma.AddArc(zona.Right - diametro, zona.Bottom - diametro, diametro, diametro, 0, 90);
        forma.AddArc(zona.X, zona.Bottom - diametro, diametro, diametro, 90, 90);
        forma.CloseFigure();
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pincel = new SolidBrush(encima);
        e.Graphics.FillPath(pincel, forma);
        e.Graphics.SmoothingMode = SmoothingMode.Default;
    }

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        var zona = e.ImageRectangle;
        float lado = Math.Min(zona.Width, zona.Height);
        float x = zona.X + (zona.Width - lado) / 2f, y = zona.Y + (zona.Height - lado) / 2f;
        using var lapiz = new Pen(acento, Math.Max(1.6f, lado / 8f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.DrawLines(lapiz, [new PointF(x + lado * .2f, y + lado * .53f), new PointF(x + lado * .42f, y + lado * .74f), new PointF(x + lado * .8f, y + lado * .3f)]);
        e.Graphics.SmoothingMode = SmoothingMode.Default;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        // La clase base pinta gris lo deshabilitado sin mirar TextColor: aquí se pinta directo.
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, e.TextRectangle, e.Item.Enabled ? tinta : tenue, e.TextFormat);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = e.Item?.Enabled == false ? linea : tenue;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        int margen = e.Item.Height * 2, y = e.Item.Height / 2;
        using var lapiz = new Pen(linea);
        e.Graphics.DrawLine(lapiz, margen, y, e.Item.Width - margen, y);
    }
}
