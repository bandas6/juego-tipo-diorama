// Escoger cómo jugar. Tocar una opción la escoge; el botón rojo de abajo arranca.
import { estado, guardar } from '../estado.js';
import { h, Encabezado, Boton, Interruptor } from '../ui.js';
import { icono } from '../iconos.js';

const MODOS = [
  { id: 'cpu', titulo: 'Contra la CPU', desc: '5 rondas. Gana el que más sume.', ico: 'cubo', boton: 'JUGAR CONTRA LA CPU' },
  { id: 'dos', titulo: 'Dos jugadores', desc: 'En este celular, pasándolo de mano.', ico: 'persona', boton: 'JUGAR LOS DOS' },
  { id: 'reto', titulo: 'Reto de 5 tiros', desc: 'Haz tu marca y rétalos por mensaje.', ico: 'retar', boton: 'HACER MI MARCA' },
];

export function montar(el, { ir, volver }) {
  el.classList.add('en-noche');
  let modo = estado.partida?.modo || 'cpu';
  const lugar = estado.partida?.lugar || estado.patio.nombre;
  const principal = Boton({ texto: '', ico: 'jugar', variante: 'principal', ancho: true, alTocar: () => { estado.partida = { modo, lugar }; guardar(); ir('partida'); } });
  const lista = h('div', { class: 'modos', role: 'radiogroup', 'aria-label': 'Modo de juego' });
  const pinta = () => {
    principal.querySelector('span:last-child').textContent = MODOS.find(m => m.id === modo).boton;
    for (const b of lista.children) b.setAttribute('aria-checked', String(b.dataset.id === modo));
  };
  for (const m of MODOS) {
    lista.append(h('button', { type: 'button', role: 'radio', class: 'modo', 'data-id': m.id, onclick: () => { modo = m.id; pinta(); } },
      h('span', { class: 'ico', html: icono(m.ico, 30), 'aria-hidden': 'true' }),
      h('span', { class: 'txt' }, h('b', {}, m.titulo), h('span', {}, m.desc)),
      h('span', { class: 'marca', html: icono('listo', 22), 'aria-hidden': 'true' })));
  }
  el.append(
    Encabezado({ titulo: 'Jugar', alVolver: () => volver() }),
    h('div', { class: 'crece capa desliza' },
      h('p', { class: 'lugar' }, h('span', { html: icono('pin', 20), 'aria-hidden': 'true' }), 'Cancha: ', h('b', {}, lugar)),
      lista,
      h('div', { style: 'height:14px' }),
      Interruptor({ id: 'j-asistido', titulo: 'Modo asistido', desc: 'Guía completa y menos temblor. Ideal para empezar.', valor: estado.ajustes.asistido, ico: 'mira', alCambiar: v => { estado.ajustes.asistido = v; guardar(); } })),
    h('div', { class: 'capa abajo' }, principal));
  pinta();
}
