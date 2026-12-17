// Enrutador del prototipo: una pantalla a la vez, con transición hacia adelante, hacia atrás o fundido.
// Las rutas son #nombre sencillas; los datos entre pantallas viajan en el estado.
import { estado } from './estado.js';
import { h } from './ui.js';
import { cieloNoche } from './fondo.js';

const RUTAS = {
  inicio:    () => import('./pantallas/inicio.js'),
  jugar:     () => import('./pantallas/jugar.js'),
  partida:   () => import('./pantallas/partida.js'),
  resultado: () => import('./pantallas/resultado.js'),
  explorar:  () => import('./pantallas/explorar.js'),
  editor:    () => import('./pantallas/editor.js'),
  retar:     () => import('./pantallas/retar.js'),
  ajustes:   () => import('./pantallas/ajustes.js'),
};
// Pantallas que llegan con fundido (cambian de "mundo": entrar a jugar o ver el resultado).
const FUNDIDO = new Set(['partida', 'resultado']);

const app = document.getElementById('app');
const pila = [];
let actual = null, turno = 0;

export function ir(nombre, { reemplazar = false } = {}) {
  const destino = '#' + nombre;
  if (location.hash === destino) return mostrar();
  if (reemplazar) { history.replaceState(null, '', destino); mostrar({ reemplazo: true }); }
  else location.hash = destino;
}
export function volver(porDefecto = 'inicio') {
  if (pila.length > 1) history.back(); else ir(porDefecto, { reemplazar: true });
}

async function mostrar({ reemplazo = false } = {}) {
  const nombre = (location.hash.slice(1) || 'inicio');
  const ruta = RUTAS[nombre] ? nombre : 'inicio';
  let sentido = 'adelante';
  if (reemplazo) pila[pila.length - 1] = ruta;
  else if (pila.length > 1 && pila[pila.length - 2] === ruta) { pila.pop(); sentido = 'atras'; }
  else if (pila[pila.length - 1] !== ruta) pila.push(ruta);
  if (ruta === 'inicio') pila.splice(0, pila.length, 'inicio');

  const mio = ++turno;
  const modulo = await RUTAS[ruta]();
  if (mio !== turno) return;
  document.getElementById('cargando')?.remove();
  document.getElementById('capa-hojas').replaceChildren();

  const viejo = actual;
  const el = h('main', { class: `pantalla entra ${FUNDIDO.has(ruta) ? 'funde' : sentido === 'atras' ? 'atras' : ''}`, 'data-ruta': ruta });
  if (modulo.fondo !== false) el.append(h('div', { class: 'fondo', html: cieloNoche(modulo.fondo || {}) }));
  app.append(el);
  const instancia = modulo.montar(el, { ir, volver }) || {};
  actual = { el, instancia };
  // Foco al título de la pantalla nueva, para lectores de pantalla y teclado.
  requestAnimationFrame(() => (el.querySelector('h1') || el).setAttribute?.('tabindex', '-1'));
  requestAnimationFrame(() => (el.querySelector('h1') || el).focus?.({ preventScroll: true }));
  if (viejo) {
    viejo.instancia.destruir?.();
    viejo.el.classList.add('sale');
    setTimeout(() => viejo.el.remove(), 280);
  }
  el.addEventListener('animationend', () => el.classList.remove('entra', 'atras', 'funde'), { once: true });
}

document.documentElement.dataset.hora = estado.ajustes.hora;
addEventListener('hashchange', () => mostrar());
mostrar();
