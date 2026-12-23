# Manual de Escritorio

App nativa para Windows 11 que pone **widgets** en su escritorio, **en la segunda pantalla por defecto**, y **acomoda las ventanas de otros programas** donde usted quiera. Todo se agrupa en **escritorios**: distribuciones con nombre entre las que cambia con un clic. Incluye el **Gran Sabio**, un **reloj**, las **baterías** de sus aparatos Bluetooth y un **reproductor** con el volumen de cada programa.

Es un solo archivo, `Escritorio.exe`. No necesita instalar Python, .NET ni nada más: trae todo adentro y usa WebView2, que ya viene con Windows 11.

## Obtener el .exe

En GitHub, **Releases** tiene cada versión publicada con su `Escritorio-<versión>.exe`. Las compilaciones de cada cambio están en **Actions** → la ejecución de **Compilar** → **Artifacts** (un .zip con el .exe adentro).

Una vez instalada, la app **busca versiones nuevas sola** una vez al día (y con Configuración → General → **Buscar ahora**): si hay una, avisa con un globo; al hacerle clic la descarga y la instala. Se desactiva en Configuración → General.

La primera vez, Windows puede mostrar «Windows protegió su PC», porque el .exe no está firmado: **Más información → Ejecutar de todas formas**.

## Instalar

1. Abra `Escritorio.exe`. Aparece un ícono en la bandeja, junto al reloj.
2. Clic derecho en el ícono → **Instalar en este equipo**. Se copia a `%LOCALAPPDATA%\Programs\Escritorio`, aparece en el menú Inicio y en **Configuración → Aplicaciones** (desde ahí se desinstala). No pide permisos de administrador.
3. Si quiere que arranque solo: Configuración → General → **Iniciar con Windows**. La primera vez la app ofrece crear un **acceso directo en el escritorio** de Windows; también se crea desde Configuración → General.

**Actualizar:** abra el `Escritorio.exe` nuevo, nada más. Él cierra la copia que esté abierta, reemplaza la instalada, borra lo que sobre de la versión anterior y se vuelve a abrir desde la instalación (avisa con un globo). Si abre por error un `.exe` más viejo que el instalado, no lo degrada: abre el instalado. Para probar una compilación sin tocar la instalada: `Escritorio.exe --sin-actualizar`.

## El menú de la bandeja

Tiene solo lo de todos los días. Lo demás está en **Configuración**.

| Opción | Qué hace |
|---|---|
| Escritorios | Cambia de escritorio (ver abajo), o vuelve al modo libre. |
| Widgets | Todos los widgets, con una marca en los que se ven: clic para mostrar u ocultar. **Agregar o cambiar…** abre esa página de la configuración. |
| Ventanas | Acomoda las ventanas de otros programas, recuerda dónde está una, o abre las reglas (ver abajo). |
| Ocultar widgets | Los esconde todos hasta que los vuelva a mostrar. Lo mismo hace un triple clic en una parte vacía del fondo del escritorio (se apaga en Configuración → General o con `"ocultarConTripleClic": false`). |
| Bloquear posición | Oculta la franja de arrastre para no moverlos sin querer. |
| Pausar horario | Deja de cambiar de escritorio por horario hasta que lo reanude. Aparece si algún escritorio tiene horario. |
| Instalar en este equipo | Aparece solo si todavía no está instalada. |
| Configuración… | Todo lo configurable. |
| Salir | Cierra todo. |

Para mover un widget, arrástrelo desde la franja delgada de su borde superior. Los widgets no aparecen en la barra de tareas ni en Alt+Tab, y vuelven detrás de las demás ventanas cuando deja de usarlos. Si conecta o desconecta una pantalla, se reacomodan solos.

## Escritorios

Un escritorio es una distribución con nombre: qué widgets se ven, cómo se acomodan, y dónde van las ventanas de otros programas. Se cambia desde la bandeja → **Escritorios**. La configuración por defecto trae tres, que se pueden cambiar o quitar:

- **Trabajo**: los widgets apilados en una columna a la derecha (reloj, rendimiento, reproductor, baterías y el Gran Sabio ocupando el resto), y Discord a la izquierda llenando todo el espacio que dejan.
- **General**: todos los widgets, cada uno donde usted lo dejó, sin reglas de ventanas.
- **Juegos**: tema oscuro con acento rojo, y reloj, rendimiento, reproductor y baterías en una columna a la derecha.

**Libre (sin escritorio)** es el modo de siempre: cada widget en su `lado`, y solo las reglas generales.

Al cambiar a un escritorio se acomodan las ventanas que ya están abiertas y se abren los programas que tengan `abrir`. Al iniciar la app no se abre ni se mueve nada: solo se recuerda el último escritorio.

Así se escriben en `config.json`:

```json
"escritorios": {
  "trabajo": {
    "titulo": "Trabajo",
    "apilar": "derecha",
    "widgets": { "reloj": true, "reproductor": true, "baterias": true, "gran-sabio": true },
    "ventanas": [
      { "programa": "Discord.exe", "lado": "izquierda", "ancho": "100%", "alto": "100%", "abrir": "%APPDATA%\\Microsoft\\Windows\\Start Menu\\Programs\\Discord Inc\\Discord.lnk" }
    ]
  },
  "juego": {
    "titulo": "Juego",
    "pantalla": "principal",
    "widgets": { "baterias": { "lado": "abajo-derecha" }, "reloj": false }
  },
  "widgets": { "titulo": "General" }
}
```

| Clave | Para qué sirve |
|---|---|
| `titulo` | Cómo aparece en el menú. |
| `pantalla` | Pantalla de los widgets en este escritorio. Si falta, la general. |
| `apilar` | `"derecha"` o `"izquierda"`: los widgets van en una columna de ese lado, en el orden en que están escritos, uno debajo del otro. Los de `alto: 0` se reparten lo que sobra. Sin `apilar`, cada widget va a su `lado`. |
| `atajo` | Tecla global para cambiar a este escritorio. |
| `activarCon` | Programas que lo activan solos al abrirse; al cerrarse, se vuelve al escritorio anterior. |
| `widgets` | Cuáles se ven y en qué orden: `true`, `false`, o un objeto con `lado`, `ancho`, `alto` o `pantalla` propios. Si falta, se ven todos. |
| `tema`, `acento` | Tema (`oscuro`, `claro`, `auto`) y color (`"#ff4d6d"`) de los widgets en este escritorio. Si faltan, los generales. |
| `fondos` | Fondo de pantalla por pantalla (ver abajo). |
| `horario` | Franjas en las que se activa solo (ver «Horario»). |
| `alTerminar` | Qué hacer al acabar la franja: `"anterior"`, `"libre"` o el id de otro escritorio. Si falta, se queda. |
| `ventanas` | Reglas de ventanas propias de este escritorio. Mandan sobre las generales. |

Dentro de un escritorio con `apilar`, las ventanas se reparten **el espacio que dejan los widgets**: `"ancho": "100%"` es «todo lo que queda al lado de la columna». Y `abrir` abre el programa (o un acceso directo del menú Inicio) si no está abierto al entrar al escritorio.

Las posiciones que arrastra a mano se recuerdan por escritorio. Un widget que haya movido deja de apilarse hasta que use **Restablecer posiciones**.

**Para cambiar con una tecla:** cree un acceso directo a `Escritorio.exe --escritorio trabajo` (o `--escritorio libre`), abra sus propiedades y asígnele una tecla de método abreviado.

## Horario

Un escritorio puede activarse solo a ciertas horas (Configuración → Escritorios):

```json
"trabajo": { "horario": [ { "dias": "lun-vie", "desde": "09:00", "hasta": "18:00" } ], "alTerminar": "anterior" }
```

`dias` acepta `todos`, rangos (`lun-vie`) y listas (`sab,dom`). Si `hasta` es menor que `desde`, la franja sigue después de la medianoche. Si usted cambia de escritorio a mano, se respeta hasta la próxima franja.

## Organizar ventanas de otros programas

Para que, por ejemplo, Discord se abra siempre en la segunda pantalla:

1. Abra Discord y déjelo donde y del tamaño que lo quiere (o maximizado).
2. Bandeja → **Ventanas → Recordar dónde está… → Discord**.

Desde entonces, cada vez que se abra, va a ese lugar. Solo se acomoda al aparecer: después puede moverlo libremente. Si está en un escritorio, el menú pregunta si la regla vale **solo en ese escritorio** o **en todos**.

- **Acomodar ahora** aplica las reglas a lo que ya está abierto.
- **Ver las reglas…** abre Configuración → Ventanas, donde se cambian, se quitan o se apagan todas. Las de un escritorio están dentro de ese escritorio.

Las reglas quedan en `config.json` y se pueden escribir a mano:

```json
"organizar": {
  "activo": true,
  "reglas": [
    { "programa": "Discord.exe", "pantalla": "secundaria", "x": 0, "y": 0, "ancho": 1280, "alto": 1392 },
    { "programa": "Spotify.exe", "pantalla": "secundaria", "maximizar": true },
    { "programa": "chrome.exe", "titulo": "YouTube Music", "pantalla": 2, "lado": "abajo-derecha" }
  ]
}
```

- `x` e `y` se miden en píxeles desde la esquina del espacio disponible de esa pantalla (el área de trabajo o, en un escritorio con widgets apilados, lo que queda junto a la columna).
- `ancho` y `alto` van en píxeles (`800`) o como porcentaje de ese espacio (`"60%"`). Lo que falte conserva el tamaño actual de la ventana.
- Sin `x` e `y`, la ventana se pone en su `lado`. Si no se indica, va al centro.
- `maximizar` ocupa toda la pantalla, también sobre los widgets.
- Las apps de la Tienda de Microsoft se distinguen por `titulo`.
- Windows no deja mover ventanas de programas abiertos como administrador (por ejemplo, el Administrador de tareas).

## Baterías

El widget muestra la batería de este equipo (si es portátil) y la de los aparatos Bluetooth conectados: audífonos, mouse, teclado, controles… Se actualiza cada minuto, o al hacerle clic.

Usa el mismo dato que muestra **Configuración → Bluetooth y dispositivos**. Para aparatos Bluetooth LE que no lo publican ahí, lo lee directamente del aparato. Si uno aparece con «sin dato», el aparato no informa su batería a Windows.

## Tema y estilo de los widgets

Los widgets incluidos comparten un sistema de estilos y un **tema**: oscuro (por defecto), claro, o «como Windows» (`"tema": "oscuro" | "claro" | "auto"`, o Configuración → Apariencia). Un widget propio puede usar el mismo estilo y el tema con dos líneas en su `index.html`:

```html
<link rel="stylesheet" href="https://app.escritorio/comun/estilo.css">
<script src="https://app.escritorio/comun/puente.js"></script>
```

Eso le da las variables de color (`--fondo`, `--tinta`, `--acento`…), la tipografía y componentes como `.barra`, `.insignia` y `.boton`, y `Escritorio.opcion('nombre')` para leer sus `opciones`.

También se puede ajustar, en Configuración y con vista previa en vivo:

- **Acento**: el color de los detalles, general o por escritorio.
- **Efecto**: `"efecto": "acrilico"` (vidrio esmerilado) o `"desenfoque"`, para los widgets incluidos.
- **Opacidad y tamaño** de cada widget: `"opacidad"` de 0.2 a 1, y `"zoom"` de 50 a 200.
- **Diseño** de cada widget, con `"opciones": { "diseno": "…" }`:

| Widget | Diseños |
|---|---|
| `reloj` | `clasico`, `digital`, `analogico`, `texto` |
| `baterias` | `lista`, `anillos`, `compacto` |
| `rendimiento` | `barras`, `anillos`, `grafica`, `compacto` |
| `notas` | `simple`, `adhesiva`, `cuaderno` |
| `carpeta` | `cuadricula`, `lista`, `dock` |
| `reproductor` | diez (ver «Reproductor y volúmenes») |

El **reloj** acepta `opciones`: `formato` (`24` o `12`), `segundos` (`si`/`no`) y `fecha` (`si`/`no`).

## Notas

El widget `notas` es un bloc que se guarda solo mientras escribe. Por defecto guarda en `%LOCALAPPDATA%\Escritorio\notas.txt`; con `"opciones": { "archivo": "%OneDrive%\\Notas\\escritorio.txt" }` lo guarda donde quiera (por ejemplo, junto a la memoria del Gran Sabio). Viene apagado: actívelo desde bandeja → Widgets.

## Fondos de pantalla por escritorio

Un escritorio puede cambiar el fondo de cada pantalla al activarse, y al salir de él se restauran los originales:

```json
"juego": { "titulo": "Juego", "fondos": { "principal": "C:\\Imágenes\\juego.jpg", "secundaria": "C:\\Imágenes\\juego-2.jpg" } }
```

## Configuración sin editar archivos

Bandeja → **Configuración…** abre una ventana con las secciones a la izquierda. Los widgets, los escritorios y las reglas salen en listas: pulse uno para ver sus opciones, y **Más opciones** para lo que se usa menos.

- **General**: pantalla de los widgets, triple clic, inicio con Windows, acceso directo y actualizaciones.
- **Apariencia**: tema, color y transparencia.
- **Widgets**: cuáles se ven, su nombre, diseño y tamaño. Abajo se agregan los incluidos, un widget propio o una página web.
- **Escritorios**: qué widgets muestra cada uno y en qué orden, su tema, su atajo, cuándo se activa solo y sus reglas de ventanas.
- **Ventanas**: las reglas generales.
- **Sonido**: carátulas, navegadores y «atenuar al hablar».
- **Atajos**: las teclas globales.
- **Avanzado**: restablecer posiciones, volver a leer la configuración, y abrir `config.json`, el registro o la carpeta de widgets.

La apariencia, el diseño, la opacidad y el zoom se ven al instante. **Guardar cambios** (Ctrl+S) los deja fijos y **Descartar** vuelve a lo guardado.

Lo que no esté ahí sigue en `config.json` («Abrir config.json»). Al instalar una versión nueva, los widgets incluidos que falten se agregan solos a su configuración (una sola vez: si después quita uno, no vuelve).

## Atajos de teclado

Valen en todo Windows y se escriben como `Ctrl+Alt+P`, `Win+Shift+F5` o `Ctrl+Espacio` (las letras y números necesitan Ctrl, Alt, Shift o Win; las teclas F y las multimedia, no). En `config.json`:

```json
"atajos": { "alternar": "Ctrl+Alt+P", "siguiente": "Ctrl+Alt+Right", "anterior": "Ctrl+Alt+Left", "libre": "Ctrl+Alt+0", "configuracion": "Ctrl+Alt+C", "activar:gran-sabio": "Ctrl+Alt+G" },
"escritorios": { "trabajo": { "atajo": "Ctrl+Alt+1", … } }
```

`activar:<widget>` trae ese widget al frente con el foco: con `activar:gran-sabio` basta pulsar la combinación y mantener Espacio para hablarle desde cualquier programa.

Si otro programa ya usa una tecla, queda anotado en `registro.log` y el resto sigue funcionando.

## Escritorio automático

Un escritorio puede activarse solo cuando se abre un programa, y volver al anterior cuando ese programa se cierra. Por ejemplo, un escritorio «Juego» que deje la pantalla principal limpia:

```json
"juego": { "titulo": "Juego", "pantalla": "principal", "widgets": { "baterias": true, "rendimiento": true }, "activarCon": ["League of Legends.exe", "VALORANT-Win64-Shipping.exe"] }
```

## Atenuar al hablar

Mientras mantiene **Espacio** sobre el Gran Sabio (es decir, mientras graba), los demás programas bajan a un cuarto de su volumen y vuelven al soltar. Se ajusta en Configuración → Sonido (`"atenuar": { "activo": true, "widget": "gran-sabio", "nivel": 0.25 }`). El propio Escritorio, donde suena la voz del Gran Sabio, no se baja.

## Rendimiento

El widget `rendimiento` muestra el uso del procesador, la memoria y la tarjeta de video (NVIDIA o AMD: uso, VRAM y temperatura), cada segundo. La temperatura del procesador no aparece: Windows solo la da a programas con un controlador instalado como administrador.

## Calendario y tareas

El widget **Calendario** es propio de la app: no usa cuentas, y guarda todo en `calendario.json`. Doble clic en un día (o **+**) crea un evento, con hora, repetición, nota y aviso en la bandeja si los quiere. La pestaña **Tareas** es una lista con fecha opcional. Diseños: mes, agenda, semana y hoy.

## Portapapeles

El widget **Portapapeles** guarda los textos que copia, en hojas; un clic los vuelve a copiar. Lo nuevo va a la hoja marcada, y borrar una hoja borra su historial. No guarda lo que los gestores de contraseñas marcan como privado ni lo copiado en terminales (esto último se puede cambiar).

El historial queda **sin cifrar** en `portapapeles.json`, en su equipo. Mientras el widget esté encendido en la configuración, guarda lo copiado aunque no se vea; para detenerlo, apáguelo en Configuración → Widgets.

## Memoria

Al pasar el ratón por el ícono de la bandeja se ve cuánta memoria usa Escritorio con todos sus widgets. A 1,5 GB avisa; a 2 GB se reinicia sola para liberarla.

## Carpeta de aplicaciones

El widget **Aplicaciones** funciona como una carpeta del celular: íconos de los programas con ventana abierta, para dejarlos a mano en un escritorio. Se agrega en Configuración → Widgets → Agregar, y se puede repetir para tener varias carpetas.

- **Clic en un ícono**: trae esa aplicación al frente (si estaba minimizada, la restaura). Si tiene varias ventanas, un número lo indica y el siguiente clic pasa a la otra.
- **✎ (editar)**: elige entre **Todo lo abierto** (la carpeta sigue lo que abre y cierra) y **Las que yo elija** (solo las suyas). En ese modo, **+** agrega una aplicación de las abiertas y **—** la quita. Las elegidas que están cerradas se ven atenuadas: un clic las abre. Un punto verde marca las abiertas.
- Lo elegido se guarda en `estado.json`. El título se cambia con `"opciones": { "titulo": "Trabajo" }`.
- No aparecen las aplicaciones de la Tienda que corren dentro de ApplicationFrameHost (Calculadora, Configuración de Windows…).

## Reproductor y volúmenes

El widget muestra **lo que se esté escuchando**, venga de donde venga: Spotify, YouTube en el navegador, el Reproductor multimedia de Windows… Usa el mismo control que las teclas de reproducción del teclado, así que no hay que configurar nada por app. Trae carátula, progreso (clic en la barra para saltar), anterior/pausa/siguiente, y las teclas **Espacio**, **←** y **→** cuando el widget tiene el foco. Si varias apps suenan a la vez, aparece un selector para elegir cuál mostrar.

**Carátula de lo que suena en el navegador:** Brave y compañía mandan su propio logo cuando la página no publica carátula. Por eso, para los navegadores, la app busca la carátula del álbum en **iTunes (Apple)** con el título y el artista de la pista (nada más sale del equipo) y la muestra si coincide con la canción; si no la encuentra, no inventa nada. Se apaga en Configuración → Sonido, o con `"reproductor": { "caratulasEnLinea": false }` en `config.json`. Spotify y las demás apps usan su propia carátula, sin consultar nada.

**Si lo que suena en Brave (u otro navegador) no aparece:** el navegador tiene que publicarlo en los controles multimedia de Windows, y Brave trae esa opción («Hardware Media Key Handling») apagada. Cierre Brave del todo y, en Configuración → Sonido, pulse **Activar** junto a Brave: la app anota la opción en la configuración del navegador (deja una copia `Local State.escritorio.bak`). Es lo mismo que poner `brave://flags/#hardware-media-key-handling` en *Enabled*.

Tiene **diez diseños**; el botón ◐ del widget los va rotando y recuerda el último. En su tarjeta de la configuración se elige por cuáles pasa. También se fija en `config.json` con `"opciones": { "diseno": "vinilo" }`.

| Diseño | Cómo es | Tamaño sugerido |
|---|---|---|
| `tarjeta` | Carátula a la izquierda, datos a la derecha, barra y botones debajo. | 340 × 200 |
| `vinilo` | La carátula es un disco que gira mientras suena; tonos cálidos. | 340 × 200 |
| `minimo` | Una sola fila: carátula pequeña, título, pausa y siguiente. | 340 × 64 |
| `portada` | La carátula ocupa todo el fondo y los datos van encima. | 300 × 300 |
| `neon` | Negro con rosa y cian, fuente monoespaciada y ecualizador animado. | 340 × 200 |
| `casete` | Etiqueta de papel y carretes que giran. | 340 × 200 |
| `cristal` | La carátula difuminada detrás de una tarjeta de vidrio. | 340 × 200 |
| `columna` | La carátula grande arriba; para widgets altos. | 240 × 360 |
| `terminal` | Consola verde con líneas de barrido. | 340 × 200 |
| `ondas` | Un ecualizador detrás de todo. | 340 × 200 |

El botón 🔊 abre el **mezclador**: volumen general y un deslizador por programa (con su ícono, silencio y un medidor de nivel), igual que el mezclador de Windows. Las apps que abren varias sesiones de sonido (Chrome) aparecen una sola vez y el cambio se aplica a todas.

## El Gran Sabio

Aparece a la derecha de la pantalla de los widgets, de arriba abajo.

- La primera vez muestra **Buscar iniciar.bat…**: indique el `iniciar.bat` del Gran Sabio. Desde entonces, si está apagado, lo inicia solo (con su consola minimizada) y sin abrir su ventana de navegador.
- El permiso del micrófono se concede solo, y solo a la dirección local del Gran Sabio.
- Para hablar, haga clic en el widget y mantenga Espacio, como siempre.
- Si lo abre con su propio acceso directo (Ctrl+Alt+G) y no quiere que se abra también en el navegador, ponga `NAVEGADOR=no` en el `.env` del Gran Sabio.

## Configuración (`config.json`)

Está en `%LOCALAPPDATA%\Escritorio\config.json` (Configuración → Avanzado). Después de editarlo, use **Recargar** en esa misma página.

```json
{
  "pantalla": "secundaria",
  "widgets": {
    "reloj": { "integrado": "reloj", "ancho": 280, "alto": 120, "lado": "arriba-izquierda" }
  }
}
```

**`pantalla`**: `"secundaria"` (la primera que no es la principal; si solo hay una, usa esa), `"principal"`, o un número: `1` es la de más a la izquierda.

Cada widget acepta:

| Clave | Para qué sirve |
|---|---|
| `integrado`, `archivo` o `url` | Qué muestra: un widget incluido (`reloj`, `baterias`, `reproductor`, `rendimiento`, `notas`, `carpeta`), un HTML de la carpeta de widgets, o una dirección. |
| `opciones` | Pares nombre-valor que la página del widget recibe en su dirección (`?diseno=vinilo`). Sirve también para widgets propios. |
| `titulo` | Su nombre. |
| `ancho`, `alto` | Tamaño en píxeles a escala 100 % (se ajusta solo a la escala de la pantalla). `alto: 0` ocupa todo el alto. |
| `lado` | Posición inicial: `derecha`, `izquierda`, `centro`, `arriba`, `abajo`, `arriba-derecha`, `arriba-izquierda`, `abajo-derecha`, `abajo-izquierda`. |
| `pantalla` | Pantalla propia de este widget. Si falta, la de los widgets. |
| `fijo` | `true` (por defecto): sin marco, fuera de la barra de tareas y al fondo. `false`: ventana normal. |
| `activo` | `false` lo desactiva sin borrarlo. |
| `iniciar` | Programa que se ejecuta si la `url` no responde. |
| `entorno` | Variables que recibe ese programa. |
| `opacidad`, `zoom` | Opacidad del fondo y tamaño del contenido (ver «Tema y estilo»). |
| `fondo` | Color mientras carga, p. ej. `"#0b1220"`. |

## Crear un widget propio

1. Configuración → Widgets → **Abrir carpeta**. Cree una carpeta, por ejemplo `notas`, con un `index.html`.
2. En `config.json` agregue: `"notas": { "archivo": "notas/index.html", "ancho": 320, "alto": 240, "lado": "abajo-derecha" }`.
3. Configuración → Avanzado → **Recargar**.

Su `localStorage` se conserva entre reinicios. Los widgets de `src/Escritorio/integrados/` sirven de ejemplo.

## Dónde guarda cada cosa

Todo queda en `%LOCALAPPDATA%\Escritorio`, nunca en el repositorio:

- `config.json`: su configuración.
- `estado.json`: posiciones de los widgets, el escritorio activo y lo elegido en cada carpeta.
- `notas.txt`: sus notas, si no eligió otro archivo.
- `registro.log`: registro de errores; mírelo si algo no funciona.
- `widgets\`: sus widgets propios.
- `webview\`: datos del navegador interno.

## Limitaciones conocidas

- **Win+D** (mostrar escritorio) también oculta los widgets.
- Los widgets viven en la pantalla elegida: si arrastra uno a otra pantalla, al reiniciar vuelve al borde de la suya.

## Para desarrollar

Requiere el SDK de .NET 10 (`global.json` fija la banda). Se puede compilar desde Windows, Linux o macOS:

```
dotnet test Escritorio.slnx                                 # lógica: pantallas, posiciones, reglas, configuración, atajos…
dotnet format Escritorio.slnx                               # formato del código (CI comprueba que no haya diferencias)
dotnet publish src/Escritorio -c Release -o publicado      # genera publicado/Escritorio.exe
```

Para publicar una versión: suba el número de `<Version>` en `src/Escritorio/Escritorio.csproj`, anote el cambio en `CAMBIOS.md` bajo un título con ese número y suba a `main` (o cree la etiqueta `vX.Y.Z`): el flujo de GitHub compila, prueba y crea la Release, con lo anotado en `CAMBIOS.md` como descripción y `Escritorio-X.Y.Z.exe`, que es la que encuentran las copias instaladas al buscar actualizaciones.
