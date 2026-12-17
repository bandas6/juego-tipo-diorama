// Inicio: el patio de noche como protagonista y una sola acción grande para jugar.
import { estado } from '../estado.js';
import { h, Letrero, Boton, BotonIcono } from '../ui.js';
import { crearDiorama } from '../diorama.js';
import { icono } from '../iconos.js';

export function montar(el, { ir }) {
  el.classList.add('inicio');
  const escenario = h('div', { class: 'escenario crece capa' });
  const atajo = (ico, texto, ruta) => h('button', { type: 'button', class: 'atajo', onclick: () => ir(ruta) },
    h('span', { html: icono(ico, 26), 'aria-hidden': 'true' }), h('span', {}, texto));
  el.append(
    h('header', { class: 'cabeza capa' },
      h('div', { class: 'marca-inicio' },
        Letrero({ titulo: 'EL PATIO', sub: 'SILOÉ · CALI', nivel: 'h1', inc: -3, brilla: true }),
        h('span', { class: 'etiqueta amarilla', style: '--inc:4deg' }, estado.partidas === 1 ? '1 partida' : `${estado.partidas || 0} partidas`)),
      BotonIcono({ ico: 'ajustes', etiqueta: 'Ajustes', alTocar: () => ir('ajustes') })),
    escenario,
    h('div', { class: 'acciones-inicio capa' },
      Boton({ texto: '¡A JUGAR!', ico: 'jugar', variante: 'principal', ancho: true, alTocar: () => ir('jugar') }),
      h('nav', { class: 'atajos', 'aria-label': 'Más opciones' },
        atajo('mapa', 'Explorar', 'explorar'), atajo('rodillo', 'Decorar', 'editor'), atajo('retar', 'Retar', 'retar'))));
  const d = crearDiorama(escenario, { patio: estado.patio, girable: true, tejos: [{ u: 0.12, v: 0.4 }, { u: -0.2, v: 0.62 }], etiqueta: `Tu patio, ${estado.patio.nombre}, de noche` });
  escenario.append(h('div', { class: 'giro-ayuda', 'aria-hidden': 'true' }, '↔ Arrastra para girar el patio'));
  return { destruir: () => d.destruir() };
}
