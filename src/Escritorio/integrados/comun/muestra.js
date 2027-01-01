// Datos de ejemplo para las muestras de la configuración (?muestra=si). Nada de esto sale del usuario ni de su equipo.
// Cada entrada devuelve lo mismo que mandaría la app al pedirle ese tema (uno o varios mensajes).
window.EscritorioMuestra = (() => {
  const dibujo = svg => `data:image/svg+xml;utf8,${encodeURIComponent(`<svg xmlns="http://www.w3.org/2000/svg" ${svg}</svg>`)}`;
  const dia = n => { const d = new Date(); d.setDate(d.getDate() + n); return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`; };

  // Una carátula inventada: el sol sobre el mar.
  const caratula = dibujo(`viewBox="0 0 300 300"><defs><linearGradient id="c" x2="0" y2="1"><stop stop-color="#ffb37a"/><stop offset=".55" stop-color="#f0708a"/><stop offset="1" stop-color="#6b4aa8"/></linearGradient></defs>
    <rect width="300" height="300" fill="url(#c)"/><circle cx="196" cy="128" r="46" fill="#ffe7c2"/>
    <path d="M0 176q50-22 100 0t100 0t100 0v124H0z" fill="#7a4fb0" opacity=".75"/><path d="M0 214q50-22 100 0t100 0t100 0v86H0z" fill="#4b3a8f" opacity=".85"/><path d="M0 252q50-20 100 0t100 0t100 0v48H0z" fill="#2c2a66"/>`);

  const icono = (color, trazo) => dibujo(`viewBox="8 8 32 32" fill="${color}" fill-opacity=".28" stroke="${color}" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">${trazo}`);
  const PROGRAMAS = [
    ['Navegador', '#3f7be0', '<circle cx="24" cy="24" r="12"/><path d="M12 24h24M24 12c7 7 7 17 0 24-7-7-7-17 0-24"/>', { activa: true, ventanas: 2 }],
    ['Correo', '#1f9f8f', '<rect x="12" y="15" width="24" height="18" rx="3"/><path d="m13 17 11 9 11-9"/>', {}],
    ['Archivos', '#e0a030', '<path d="M11 33V15h9l3 4h14v14z"/>', {}],
    ['Música', '#d8527a', '<path d="M20 32V15l14-3v17"/><circle cx="16.5" cy="32" r="3.5"/><circle cx="30.5" cy="29" r="3.5"/>', {}],
    ['Editor', '#6b5ce0', '<path d="m18 17-7 7 7 7M30 17l7 7-7 7"/>', { ventanas: 3 }],
    ['Dibujo', '#d86a3a', '<path d="m14 34 3-9 14-14 6 6-14 14z"/>', { abierta: false }],
    ['Chat', '#4a9f50', '<path d="M12 14h24v17H23l-7 6v-6h-4z"/>', {}],
    ['Juegos', '#5a6780', '<rect x="10" y="16" width="28" height="17" rx="8"/><path d="M17 22v5M14.5 24.5h5M30 24h.1M33 27h.1"/>', { abierta: false }],
  ];

  return {
    baterias: () => ({
      equipo: { nombre: 'Este equipo', nivel: 82, cargando: true },
      dispositivos: [{ nombre: 'Audífonos', nivel: 64 }, { nombre: 'Mouse', nivel: 38 }, { nombre: 'Teclado', nivel: 15 }],
    }),
    // Un minuto de medidas, para que las gráficas salgan llenas.
    rendimiento: () => Array.from({ length: 60 }, (_, i) => {
      const onda = (base, alto, ritmo) => Math.round(base + alto * Math.sin(i / ritmo) + alto * .5 * Math.sin(i / (ritmo * .37)));
      const gb = 1073741824;
      return {
        cpu: onda(34, 16, 6),
        ram: { usada: (11.2 + Math.sin(i / 14)) * gb, total: 32 * gb },
        gpu: { nombre: 'Tarjeta de video', uso: onda(58, 15, 9), temperatura: 61, puntoCaliente: 74, vram: { usada: 5.4 * gb, total: 12 * gb } },
      };
    }),
    notas: () => ({
      archivo: '',
      texto: Escritorio.opcion('diseno', '') === 'pendientes'
        ? '[x] Regar las plantas\nComprar pan y café\nLlamar al taller\n[x] Enviar las fotos\nReservar la cancha'
        : 'Ideas para el fin de semana\n\nProbar la receta de limón.\nPintar la repisa de verde.\nCaminar hasta el mirador\nsi no llueve.',
    }),
    carpeta: () => ({
      todas: true,
      items: PROGRAMAS.map(([nombre, color, trazo, extra], i) => ({ programa: `ejemplo-${i}`, nombre, abierta: true, activa: false, ventanas: 1, icono: icono(color, trazo), ...extra })),
      disponibles: [],
    }),
    calendario: () => ({
      eventos: [
        { id: 'a', titulo: 'Reunión de equipo', fecha: dia(0), hora: '10:00', aviso: 10 },
        { id: 'b', titulo: 'Almuerzo con Ana', fecha: dia(0), hora: '13:30' },
        { id: 'c', titulo: 'Gimnasio', fecha: dia(-14), hora: '19:00', repetir: 'semanal' },
        { id: 'd', titulo: 'Cumpleaños de Leo', fecha: dia(1), repetir: 'anual' },
        { id: 'e', titulo: 'Entrega del informe', fecha: dia(3), hora: '17:00' },
        { id: 'f', titulo: 'Viaje a la costa', fecha: dia(8) },
        { id: 'g', titulo: 'Clase de inglés', fecha: dia(-9), hora: '18:30', repetir: 'semanal' },
      ],
      tareas: [
        { id: 't1', texto: 'Comprar los pasajes', hecha: false, fecha: dia(0) },
        { id: 't2', texto: 'Revisar el presupuesto', hecha: false, fecha: dia(2) },
      ],
    }),
    portapapeles: () => {
      const hace = minutos => new Date(Date.now() - minutos * 60000).toISOString();
      return {
        activa: 'a', maxPalabras: 2000, maxPorHoja: 50,
        hojas: [
          {
            id: 'a', nombre: 'General', elementos: [
              { id: '1', texto: 'Nos vemos el viernes a las ocho en la entrada del teatro.', fecha: hace(0) },
              { id: '2', texto: 'git commit -m "Primer diseño"', fecha: hace(6) },
              { id: '3', texto: 'Avenida del Parque 120, piso 3', fecha: hace(22) },
              { id: '4', texto: 'Lista: harina, huevos, limones, azúcar, mantequilla', fecha: hace(95) },
              { id: '5', texto: '#86e6ff', fecha: hace(180) },
            ],
          },
          { id: 'b', nombre: 'Trabajo', elementos: [{ id: '6', texto: 'Informe', fecha: hace(300) }] },
        ],
      };
    },
    reproductor: () => ({
      estado: 'reproduciendo', titulo: 'Luz de tarde', artista: 'Las Olas', album: 'Costa norte', fuente: 'Música',
      caratula, caratulaNueva: true, posicion: 83, duracion: 214, actualizado: Date.now(), sesiones: [],
      controles: { alternar: true, siguiente: true, anterior: true, ir: true },
    }),
    mezclador: () => ({ general: { nivel: .6, silencio: false, pico: .4 }, programas: [] }),
  };
})();
