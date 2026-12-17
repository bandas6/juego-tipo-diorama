// Ajustes: accesibilidad del lanzamiento, sonido, hora del patio y lo que es simulado.
import { estado, guardar, borrarTodo } from '../estado.js';
import { h, Encabezado, Interruptor, Deslizador, Segmentado, Boton, avisar } from '../ui.js';
import { sonar, vibrar } from '../sonido.js';

export function montar(el, { ir, volver }) {
  el.classList.add('en-noche');
  const a = estado.ajustes;
  const cambia = (k) => v => { a[k] = v; guardar(); };
  el.append(
    Encabezado({ titulo: 'Ajustes', alVolver: () => volver() }),
    h('div', { class: 'crece capa desliza lista-ajustes' },
      h('h2', { class: 'titulo-seccion' }, 'Lanzamiento'),
      Interruptor({ id: 'a-asistido', titulo: 'Modo asistido', desc: 'Guía larga, marca dónde cae y menos temblor del pulso', valor: a.asistido, ico: 'mira', alCambiar: cambia('asistido') }),
      Deslizador({ id: 'a-sens', titulo: 'Sensibilidad del jalón', min: 50, max: 150, paso: 10, valor: a.sensibilidad, unidad: '%', ico: 'vibrar', alCambiar: cambia('sensibilidad') }),
      h('p', { class: 'sub' }, 'Más sensibilidad: menos recorrido del dedo para la misma fuerza.'),
      h('h2', { class: 'titulo-seccion' }, 'Sonido y avisos'),
      Interruptor({ id: 'a-sonido', titulo: 'Sonido', valor: a.sonido, ico: 'sonido', alCambiar: v => { a.sonido = v; guardar(); if (v) sonar('punto'); } }),
      Interruptor({ id: 'a-vibra', titulo: 'Vibración', desc: 'Al pegarle a la greda y con las mechas', valor: a.vibracion, ico: 'vibrar', alCambiar: v => { a.vibracion = v; guardar(); if (v) vibrar(40); } }),
      Interruptor({ id: 'a-avisos', titulo: 'Avisos visuales', desc: 'Muestra en texto los sonidos del juego (¡PUM!, ¡TOC!)', valor: a.avisos, ico: 'ojo', alCambiar: cambia('avisos') }),
      h('h2', { class: 'titulo-seccion' }, 'Hora del patio'),
      Segmentado({ etiqueta: 'Hora del patio', valor: a.hora, opciones: [{ valor: 'noche', texto: 'Noche' }, { valor: 'tarde', texto: 'Atardecer' }],
        alCambiar: v => { a.hora = v; guardar(); document.documentElement.dataset.hora = v; } }),
      h('h2', { class: 'titulo-seccion' }, 'Funciones simuladas'),
      h('div', { class: 'tarjeta' },
        h('ul', { class: 'simuladas' },
          h('li', {}, 'Cuenta: crear cuenta e iniciar sesión no crean nada real.'),
          h('li', {}, 'Retos: «Enviar por WhatsApp» no envía nada; el enlace es de ejemplo.'),
          h('li', {}, 'Mapa: es ilustrativo y los lugares son de ejemplo.'),
          h('li', {}, 'Reportar, reclamar y marcar lugar: solo muestran un aviso.'),
          h('li', {}, 'La CPU lanza al azar; las reglas están simplificadas.')),
        h('p', { class: 'sub', style: 'margin:8px 0 0' }, estado.cuenta ? 'Tienes una cuenta de prueba abierta.' : 'No has creado cuenta de prueba.'),
        h('div', { style: 'display:grid;gap:10px;margin-top:10px' },
          estado.cuenta ? Boton({ texto: 'Cerrar sesión de prueba', ancho: true, alTocar: () => { estado.cuenta = false; guardar(); avisar('Sesión de prueba cerrada', { simulado: true }); ir('ajustes', { reemplazar: true }); } }) : null,
          Boton({ texto: 'Borrar datos de prueba', ico: 'quitar', ancho: true, alTocar: () => { borrarTodo(); document.documentElement.dataset.hora = 'noche'; avisar('Listo: el prototipo quedó como nuevo'); ir('inicio'); } })))),
    h('div', { class: 'capa abajo' }, Boton({ texto: 'LISTO', ico: 'listo', variante: 'principal', ancho: true, alTocar: () => volver() })));
}
