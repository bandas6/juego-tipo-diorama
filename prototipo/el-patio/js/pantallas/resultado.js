// Resultado en un tablero de tiza, como el de la cancha del barrio.
import { estado } from '../estado.js';
import { h, Boton } from '../ui.js';

export function montar(el, { ir }) {
  el.classList.add('en-noche', 'resultado');
  const r = estado.resultado;
  if (!r) { setTimeout(() => ir('inicio', { reemplazar: true })); return; }
  const [a, b] = r.jugadores;
  const reto = r.modo === 'reto';
  let titulo = '¡TU MARCA!';
  if (!reto) titulo = a.puntos === b.puntos ? '¡EMPATE!' : r.modo === 'dos' ? `¡GANÓ ${(a.puntos > b.puntos ? a : b).nombre.toUpperCase()}!` : a.puntos > b.puntos ? '¡GANASTE!' : 'PERDISTE POR POCO';
  const s = r.stats[0];
  const linea = (n, t) => n ? h('li', {}, `${n} ${t}`) : null;
  el.append(
    h('div', { class: 'crece capa centro' },
      h('div', { class: 'tablero-tiza' },
        h('div', { class: 'clavo', 'aria-hidden': 'true' }),
        h('h1', {}, titulo),
        reto ? h('div', { class: 'marca-tiza' }, h('b', {}, a.puntos), h('span', {}, 'puntos en 5 tiros'))
          : h('div', { class: 'marca-tiza dos' },
            h('div', {}, h('span', {}, a.nombre), h('b', {}, a.puntos)), h('i', { 'aria-hidden': 'true' }, '–'),
            h('div', {}, h('span', {}, b.nombre), h('b', {}, b.puntos))),
        h('ul', { class: 'conteo' }, linea(s.mononas, s.mononas === 1 ? 'moñona' : 'moñonas'), linea(s.embocinadas, s.embocinadas === 1 ? 'embocinada' : 'embocinadas'),
          linea(s.mechas, s.mechas === 1 ? 'mecha' : 'mechas'), linea(s.manos, s.manos === 1 ? 'mano' : 'manos'),
          (s.mononas + s.embocinadas + s.mechas + s.manos) ? null : h('li', {}, 'Sin mechas esta vez: ¡la próxima!')),
        h('p', { class: 'donde' }, r.lugar))),
    h('div', { class: 'capa abajo' },
      Boton({ texto: reto ? 'RETAR A ALGUIEN' : 'REVANCHA', ico: reto ? 'retar' : 'repetir', variante: 'principal', ancho: true, alTocar: () => ir(reto ? 'retar' : 'partida') }),
      h('div', { class: 'fila2' },
        reto ? Boton({ texto: 'Otra vez', ico: 'repetir', variante: 'amarillo', alTocar: () => ir('partida') })
          : Boton({ texto: 'Compartir', ico: 'compartir', variante: 'amarillo', alTocar: () => ir('retar') }),
        Boton({ texto: 'Inicio', ico: 'inicio', alTocar: () => ir('inicio') }))));
}
