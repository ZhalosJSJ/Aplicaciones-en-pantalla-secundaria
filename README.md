# Escritorio

[![Compilar](https://github.com/ZhalosJSJ/Aplicaciones-en-pantalla-secundaria/actions/workflows/compilar.yml/badge.svg?branch=main)](https://github.com/ZhalosJSJ/Aplicaciones-en-pantalla-secundaria/actions/workflows/compilar.yml)

Widgets para Windows 11 que viven en su segunda pantalla, junto con un organizador de ventanas. Todo se agrupa en «escritorios» entre los que se cambia con un clic, una tecla, un horario o al abrir un programa.

![Widgets de Escritorio: reloj, rendimiento, baterías, reproductor, portapapeles, carpeta de aplicaciones, calendario y notas](docs/imagenes/widgets.png)

*Los widgets reales de la app, con datos de ejemplo.*

## Qué trae

- **Reproductor**: lo que suene en cualquier programa, con trece diseños y un mezclador de volumen por aplicación.
- **Aplicaciones**: una carpeta como las del celular, con los programas abiertos o los que usted elija.
- **Calendario y tareas**: propio de la app, sin cuentas, con eventos que se repiten y avisos.
- **Portapapeles**: guarda en hojas los textos que copia. Omite lo que los gestores de contraseñas marcan como privado.
- **Baterías** de los aparatos Bluetooth, **rendimiento** del equipo, **reloj** y **notas**.
- **Escritorios**: qué widgets se ven, dónde va cada ventana, y sus propios colores y fondo.
- **Apariencia**: 55 diseños entre todos los widgets, tema claro u oscuro, seis tonos, seis letras, vidrio o sin fondo. Se eligen viéndolos.
- **Widgets propios**: cualquier página HTML o dirección web.

![Seis combinaciones de tono, letra, tema y diseños: azul, grafito claro, sin fondo, ciruela con vidrio, cacao claro y bosque](docs/imagenes/aspectos.jpg)

*Los mismos widgets con otros tonos, letras y diseños.*

## Instalar

1. Descargue `Escritorio-<versión>.exe` de la [última versión](https://github.com/ZhalosJSJ/Aplicaciones-en-pantalla-secundaria/releases/latest).
2. Ábralo. Windows puede mostrar «Windows protegió su PC», porque el archivo no está firmado: **Más información → Ejecutar de todas formas**.
3. Clic derecho en el ícono de la bandeja → **Instalar en este equipo**.

Es un solo archivo: no hace falta instalar .NET ni nada más, ni ser administrador. Después busca las versiones nuevas y avisa.

## Privacidad

La configuración y los datos quedan en `%LOCALAPPDATA%\Escritorio`, en su equipo. El historial del portapapeles se guarda ahí sin cifrar, y solo si activa ese widget. La app solo sale a Internet para dos cosas, y ambas se apagan en la configuración:

- consultar en GitHub si hay una versión nueva;
- buscar en iTunes la carátula de lo que suena en el navegador, enviando el título y el artista.

Los widgets web que usted agregue se conectan a la dirección que les ponga.

## Documentación

- [Manual](docs/MANUAL.md): uso, `config.json`, widgets propios y limitaciones.
- [Cambios](CAMBIOS.md) de cada versión.
- [Prueba manual](docs/PRUEBA-MANUAL.md): guion para revisar una versión en Windows.

## Desarrollar

Requiere el SDK de .NET 10. Compila en Windows, Linux o macOS, y solo se ejecuta en Windows.

```
dotnet test Escritorio.slnx
dotnet publish src/Escritorio -c Release -o publicado
```

## Licencia

[MIT](LICENSE): puede usar, modificar y distribuir el código si conserva el aviso de autoría. Las letras incluidas (Figtree, Nunito, Source Serif 4 y Sofia Sans Condensed) tienen su propia licencia, la [SIL Open Font License](src/Escritorio/integrados/comun/fuente/LICENCIA-OFL.txt).
