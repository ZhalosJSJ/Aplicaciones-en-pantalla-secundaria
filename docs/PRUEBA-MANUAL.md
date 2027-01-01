# Prueba manual en Windows

Guion para probar `Escritorio.exe` en un equipo real. Cada punto dice qué hacer y qué debería pasar. Anote lo que no coincida.

Al terminar (o cuando algo falle), ejecute `pruebas\diagnostico.ps1` (clic derecho → **Ejecutar con PowerShell**) y envíe el archivo que genera: `%LOCALAPPDATA%\Escritorio\diagnostico.txt`. Trae las pantallas, las ventanas de la app, la configuración, el registro de errores y los datos de batería que Windows publica. Revíselo antes de enviarlo: incluye nombres de sus aparatos Bluetooth y rutas de su equipo.

## 1. Primer arranque

1. Descargue **Escritorio** desde Actions → Artifacts, descomprima y abra `Escritorio.exe`. Si sale «Windows protegió su PC»: **Más información → Ejecutar de todas formas**.
2. Debe aparecer un ícono (rombo celeste) en la bandeja, junto al reloj.
3. En la **segunda pantalla** deben verse: el reloj arriba a la izquierda, las baterías abajo a la izquierda, y el reproductor y el rendimiento.
4. Si solo tiene una pantalla conectada, todo va a la principal.

Qué mirar: ¿aparecieron en la pantalla correcta? ¿Tienen el tamaño esperado (reloj ≈ 280×120 a escala 100 %)? ¿Las esquinas son redondeadas?

## 2. Comportamiento de widget fijo

1. Los widgets **no** deben aparecer en la barra de tareas ni al pulsar **Alt+Tab**.
2. Abra cualquier ventana (Explorador) encima de un widget: la ventana debe taparlo.
3. Haga clic en un widget y después en otra ventana: el widget debe volver **detrás** de las demás.
4. Pulse **Win+D**: los widgets se ocultan (limitación conocida). Vuelva a pulsar Win+D: reaparecen.

## 3. Arrastrar y recordar

1. Pase el mouse por el borde superior del reloj: debe iluminarse una franja delgada.
2. Arrástrelo desde ahí a otro lugar.
3. Bandeja → **Salir**, y vuelva a abrir `Escritorio.exe`: el reloj debe estar donde lo dejó.
4. Bandeja → **Bloquear posición**: la franja desaparece. Vuelva a pulsarlo: reaparece.
5. Configuración → Avanzado → **Restablecer**: el reloj vuelve arriba a la izquierda.

## 4. Baterías

1. Con audífonos, mouse o control Bluetooth conectados, el widget debe listarlos con su porcentaje. Si es portátil, también «Este equipo».
2. Haga clic en el widget: se actualiza al momento (cambia la hora de la esquina).
3. Anote qué aparatos muestran porcentaje, cuáles dicen **sin dato** y cuáles no aparecen. Compare con Configuración → Bluetooth y dispositivos.

## 5. Widget de un programa local

1. Si actualiza desde una versión anterior con un widget propio (una página en `localhost`), debe seguir en su lugar, con su programa de inicio y sus atajos.
2. Cierre ese programa: el widget muestra «Iniciando…» y vuelve a levantarlo solo, con la consola minimizada.
3. Si usa micrófono, lo pide la primera vez y funciona al mantener **Espacio**.

## 6. Escritorios

1. Bandeja → **Escritorios → Trabajo**: los widgets deben quedar **en columna a la derecha** (reloj, rendimiento, reproductor y baterías), sin pisarse. Globo: «Escritorio «Trabajo»: N ventanas acomodadas».
2. Abra Discord (si lo usa): debe irse a la **izquierda**, ocupando todo el espacio que dejan los widgets, sin tapar la columna.
3. **Escritorios → Solo widgets**: misma columna, pero Discord ya no se mueve al abrirse.
4. **Escritorios → Libre**: cada widget vuelve a su lado (reloj arriba a la izquierda, etc.).
5. En **Trabajo**, arrastre el reloj fuera de la columna: los demás deben cerrar el hueco. Configuración → Avanzado → **Restablecer** lo devuelve a la columna.
6. Abra `cmd` y ejecute `Escritorio.exe --escritorio widgets` (con la ruta completa del .exe): debe cambiar de escritorio sin abrir una segunda copia.

## 7. Organizar ventanas

1. Abra el Bloc de notas, póngalo donde quiera en la segunda pantalla.
2. Bandeja → **Ventanas → Recordar dónde está… → notepad — …** (en un escritorio pregunta: elija **En todos los escritorios**).
3. Cierre el Bloc de notas y vuelva a abrirlo: debe aparecer en ese mismo lugar.
4. **Organizar ventanas → Olvidar regla → Siempre: notepad.exe**. Al abrirlo de nuevo, ya no se mueve.
5. Pruebe lo mismo con una app de la Tienda (Calculadora): la regla debe incluir su título.

## 8. Pantallas

1. Configuración → General → Pantalla de los widgets → **Pantalla 1** → Guardar: los widgets deben pasar a esa pantalla.
2. Si sus pantallas tienen escalas distintas (100 % y 125 %, por ejemplo): al cambiar de pantalla el tamaño de los widgets debe verse proporcional, no diminuto ni gigante.
3. Desconecte la segunda pantalla (o apáguela desde Configuración): los widgets deben pasar a la principal. Al reconectarla, vuelven.

## 9. Instalación

1. Bandeja → **Instalar en este equipo**. La app se cierra y vuelve a abrirse sola (desde `%LOCALAPPDATA%\Programs\Escritorio`). El menú ya no muestra «Instalar en este equipo».
2. Debe existir **Escritorio** en el menú Inicio y en **Configuración → Aplicaciones → Aplicaciones instaladas**.
3. **Iniciar con Windows**: márquelo, cierre sesión y vuelva a entrar: la app debe arrancar sola.
4. **Actualizar:** con la app instalada y abierta, abra un `Escritorio.exe` nuevo (otra compilación) desde Descargas. La app abierta debe cerrarse, y en unos segundos volver a abrirse con el globo «Escritorio se actualizó a la versión …». En `%LOCALAPPDATA%\Programs\Escritorio` debe quedar solo el `.exe` nuevo, y Configuración → Aplicaciones mostrar la versión nueva.
5. Abra de nuevo el mismo `.exe` de Descargas: no debe pasar nada raro (si la app está abierta, sigue; si no, se abre la instalada).
6. Abra un `.exe` más viejo: debe avisar que ya hay una versión más nueva y abrir la instalada.
7. Para desinstalar: bandeja → Salir, y después Configuración → Aplicaciones → Escritorio → Desinstalar. Debe quitar el acceso del menú Inicio y la carpeta de programa; la configuración queda en `%LOCALAPPDATA%\Escritorio`.

## 10. Reproductor y volúmenes

1. Sin nada sonando, el widget dice «Nada en reproducción» con los botones apagados.
2. Reproduzca algo en Spotify: deben aparecer título, artista, álbum, carátula y la barra avanzando. Pausa, siguiente y anterior deben funcionar; clic en la barra salta a ese punto.
3. Reproduzca un video de YouTube en el navegador con Spotify en pausa: debe aparecer un selector con las dos apps; elija cada una.
4. Pulse ◐ varias veces: pasa por los trece diseños y vuelve al primero (en «vinilo» el disco gira; en «neón» se mueve el ecualizador). Cierre y abra la app: conserva el último.
5. Pulse 🔊: lista «General» y los programas con sonido, con ícono y medidor moviéndose. Baje el volumen de Chrome o Discord: debe cambiar solo ese programa (compárelo con el mezclador de Windows). Pruebe silenciar y volver a activar. Esc o ✕ cierra el panel.
   - **Memoria**: deje el panel abierto con música sonando una hora o más. En el Administrador de tareas (Rendimiento → Memoria), «Bloque paginado» y «Bloque no paginado» deben quedar estables (menos de 1–2 GB) y Escritorio debe usar poca CPU. Cambie la salida de sonido (por ejemplo, a auriculares Bluetooth) con el panel abierto: la lista debe seguir funcionando.
6. En `config.json`, ponga `"opciones": { "diseno": "portada" }` al reproductor, con `"ancho": 300, "alto": 300`, y **Recargar**: debe abrir con ese diseño.

## 11. Configuración, menú Widgets y migración

1. Si venía de una versión anterior: al abrir la nueva, en **Libre** deben aparecer el reproductor y el rendimiento sin tocar nada (la configuración se completa sola; `registro.log` lo anota).
2. Bandeja → **Widgets**: lista con marca en los visibles. Desmarque el reloj: desaparece. Vuelva a marcarlo: vuelve. En el escritorio «Trabajo», marque el reproductor: debe entrar en la columna.
3. Bandeja → **Configuración…**: se abre una ventana normal (con marco, en la barra de tareas) en la pantalla donde está el mouse. Cambie el lado del reloj y pulse **Guardar cambios**: el reloj se mueve al momento. Pruebe cada sección.
4. En **Atajos**, ponga `Ctrl+Alt+P` en «Reproducir o pausar» y guarde: con Spotify sonando, la combinación debe pausar. Ponga un atajo a un escritorio y pruébelo.
5. En **Escritorios**, cree «juego» con `activarCon` = `notepad.exe` (para probar) y pantalla principal. Abra el Bloc de notas: debe cambiar a «juego»; ciérrelo: debe volver al escritorio anterior.
6. **Atenuar**: con música sonando, elija un widget en Configuración → Sonido, haga clic en él y mantenga Espacio: la música baja; al soltar, vuelve. Compruebe en el mezclador de Windows que el volumen de Spotify cambia y se restaura.
7. **Rendimiento**: el widget muestra CPU, RAM y, con tarjeta NVIDIA, GPU con VRAM y temperatura. Compare con el Administrador de tareas.

## 12. Tema, notas, fondos, atajo «activar» y actualizaciones

1. Configuración → Apariencia → Tema «Claro» → Guardar: todos los widgets incluidos deben pasar a fondo claro (el reproductor, en sus diseños «tarjeta» y «mínimo»). Vuelva a «Oscuro».
2. Bandeja → Widgets → marque **Notas**: aparece un bloc. Escriba algo; al segundo dice «Guardado». Salir y abrir: el texto sigue. En Configuración → Widgets → Notas ponga un archivo en OneDrive y guarde: el archivo debe crearse ahí.
3. En un escritorio ponga «Fondos de pantalla» con una imagen para la pantalla 2 y actívelo: debe cambiar solo esa pantalla. Cambie a Libre: vuelve el fondo original.
4. Atajos → «Traer un widget al frente» → Notas = `Ctrl+Alt+N`. Con otra app al frente, pulse la combinación: Notas sube y puede escribir.
5. Reloj: en Configuración → Widgets → Reloj active «Segundos» y «12 horas» y guarde.
6. Configuración → General → **Buscar ahora**: si no hay Releases publicadas, debe decir «Ya tiene la última versión» (o avisar que no pudo consultar GitHub si no hay conexión). Cuando exista una Release más nueva, debe ofrecer instalarla y reiniciarse sola.

## 13. Acceso directo y navegadores

1. Borre `Escritorio.lnk` del escritorio de Windows (si existe) y en `%LOCALAPPDATA%\Escritorio\estado.json` quite `"accesoDirectoPreguntado"`. Abra la app: debe preguntar si crear el acceso directo; diga que sí y compruebe que abre la app.
2. Con Brave cerrado del todo, Configuración → Sonido → **Activar** junto a Brave: debe decir «Listo…» y el estado pasar a «Controles multimedia activos». Abra Brave, reproduzca un video de YouTube: debe aparecer en el reproductor (y en los controles multimedia de Windows al tocar el volumen).
3. Con Brave abierto, pulse Activar: debe pedir cerrarlo, sin tocar nada.
4. Carátula en el navegador: reproduzca una canción conocida en YouTube (Brave). Debe verse la carátula del álbum (no el logo de Brave) en unos segundos; cambie de canción y debe cambiar. Con un video que no es música, no debe aparecer una carátula ajena (sin imagen o la miniatura del video). En `registro.log` queda «Miniatura del navegador: AxB, transparencia=…, logo=…»: si sigue saliendo el logo, mande esa línea.
5. En Configuración → Sonido, desmarque «Buscar en Internet la carátula…», guarde y repita: ya no debe consultar nada (y Spotify sigue mostrando su carátula).

## 14. Carpeta de aplicaciones

1. Configuración → Widgets → Agregar → Widget incluido → **Aplicaciones** → Guardar: aparece una cuadrícula con los programas abiertos (Discord, el navegador, el explorador…), cada uno con su ícono y un punto verde. No deben aparecer la barra de tareas, el escritorio ni «Escritorio».
2. Clic en un ícono de una aplicación minimizada: se restaura y queda al frente. Con un navegador de dos ventanas: el ícono muestra «2» y clics seguidos alternan entre ellas.
3. Abra y cierre un programa: aparece y desaparece en unos 2 segundos. El ícono de la ventana activa lleva un borde.
4. ✎ → «Las que yo elija» → **+**: lista lo abierto; agregue dos. Cierre una de ellas: queda atenuada; clic: la abre. **—** la quita. Cierre y abra Escritorio: se conserva.
5. Agregue una segunda carpeta (Aplicaciones otra vez) con otra selección: cada una conserva la suya.

## 15. Apariencia, ocultar y horario

1. Triple clic en una parte vacía del fondo del escritorio: los widgets se esconden. Otro triple clic los devuelve, con datos del momento.
2. Configuración → Widgets: cambie el diseño, la opacidad y el tamaño de uno; debe verse en vivo. Cierre sin guardar: vuelve a como estaba.
3. Configuración → Apariencia → Transparencia «Vidrio esmerilado»: los widgets incluidos se ven como vidrio, también sin foco.
4. Cambie entre General, Trabajo y Juegos: el tema y el acento cambian en el momento.
5. Ponga en un escritorio una franja que empiece en dos minutos: debe activarse sola. Bandeja → «Pausar horario»: la siguiente franja no cambia nada.

## 16. Menú y diseño nuevos (0.13.0)

1. Clic derecho en el ícono: menú corto, oscuro, con esquinas redondeadas. Abra los submenús, pase el mouse por las opciones y compruebe que las marcas y las flechas se ven bien, en las dos pantallas si tienen escalas distintas.
2. Tema «Claro»: el menú también pasa a claro.
3. **Widgets → Agregar o cambiar…** abre Configuración en Widgets; **Ventanas → Ver las reglas…**, en Ventanas (también si la ventana ya estaba abierta).
4. Cambie algo y pulse **Descartar**: vuelve a lo guardado, también en los widgets.
5. Avanzado → **Recargar**, **Restablecer** y abrir el registro. Widgets → **Elegir archivo…** con un widget propio.
6. La letra es Figtree en la configuración (siempre) y en los widgets (salvo que elija otra): la «g» y la «a» son simples y redondeadas.

## 17. Calendario, portapapeles y memoria

1. Sus eventos, tareas y hojas de la versión anterior siguen ahí después de instalar.
2. Cree un evento para dentro de dos minutos con aviso «A la hora»: sale el globo.
3. Copie un texto: aparece en la hoja marcada. Un clic en otro lo vuelve a copiar.
4. Pase el ratón por el ícono de la bandeja: dice la memoria y los widgets abiertos.
5. Rendimiento: la fila TEMP coincide con el programa de su tarjeta de video.

## 18. Diseños y apariencia (0.14.0)

1. Al instalar sobre la 0.13.0, los widgets siguen con su diseño, sus colores y su lugar. En los escritorios con columna (Trabajo, Juegos), ahora tienen todos el mismo ancho.
2. Configuración → Widgets → abra cada uno: se ven sus diseños dibujados, no cuadros vacíos. Pulse varios: el widget de la pantalla cambia al instante, con su tamaño. **Descartar** lo devuelve todo.
3. Configuración → Apariencia: pruebe cada tono y cada letra, en oscuro y en claro. También cambian la ventana de configuración (sus colores), su barra de título y el menú de la bandeja.
4. Color de acento → «De Windows». Cambie el color en Windows (Personalización → Colores): los widgets lo siguen solos.
5. **Todos sin fondo**: no debe quedar borde, sombra ni rectángulo alrededor de los widgets, y el texto se lee sobre su fondo de pantalla. Arrastre uno desde su borde superior: se puede agarrar igual.
6. Esquinas «suaves» y «rectas»; tamaño 130 %; separación 0 y 40: se ven al instante y los widgets en columna no se montan.
7. Arrastre un widget cerca de un borde y de otro widget: se pega y queda alineado. Con Ctrl presionado, se mueve libre. Pruébelo también pasando de una pantalla a otra, si tienen escalas distintas.
8. Configuración → Escritorios → Trabajo → «Arriba» y luego «A la izquierda»: los widgets se acomodan así, y la regla de Discord llena lo que queda.
9. Notas → «Pendientes»: agregue tres tareas seguidas con Enter y marque una. Cambie a «Simple»: se ven como texto, sin repetidas.

## Si algo falla

- Errores: `%LOCALAPPDATA%\Escritorio\registro.log`.
- Para volver a empezar de cero: Salir, borrar la carpeta `%LOCALAPPDATA%\Escritorio` y abrir de nuevo.
