// Componentes reutilizables con el estilo Rótulo de barrio.
// Todos devuelven elementos del DOM; ninguno depende de una pantalla concreta.
import { icono } from './iconos.js';

export const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

// h('button', {class:'boton', onclick: fn, 'aria-label': '…'}, hijo1, 'texto', …)
export function h(etiqueta, props = {}, ...hijos) {
  const el = document.createElement(etiqueta);
  for (const [k, v] of Object.entries(props || {})) {
    if (v == null || v === false) continue;
    if (k === 'class') el.className = v;
    else if (k === 'style') el.style.cssText = v;
    else if (k === 'html') el.innerHTML = v;
    else if (k.startsWith('on')) el.addEventListener(k.slice(2), v);
    else el.setAttribute(k, v === true ? '' : v);
  }
  for (const hijo of hijos.flat()) if (hijo != null && hijo !== false) el.append(hijo instanceof Node ? hijo : document.createTextNode(hijo));
  return el;
}

export function Letrero({ titulo, sub, nivel = 'h2', variante = '', inc = -2, brilla = false }) {
  return h('div', { class: `letrero ${variante} ${brilla ? 'brilla' : ''}`, style: `--inc:${inc}deg` },
    sub ? h('small', {}, sub) : null, h(nivel, {}, titulo));
}

export function Boton({ texto, ico, variante = '', ancho = false, alTocar, etiqueta, deshabilitado = false, tipo = 'button' }) {
  return h('button', { type: tipo, class: `boton ${variante} ${ancho ? 'ancho' : ''}`, onclick: alTocar, 'aria-label': etiqueta, disabled: deshabilitado },
    ico ? h('span', { html: icono(ico, variante === 'principal' ? 26 : 22), 'aria-hidden': 'true', style: 'display:inline-flex' }) : null,
    h('span', {}, texto));
}

export function BotonIcono({ ico, etiqueta, alTocar, extra = '' }) {
  return h('button', { type: 'button', class: 'boton-icono ' + extra, 'aria-label': etiqueta, title: etiqueta, onclick: alTocar, html: icono(ico, 24) });
}

export function Encabezado({ titulo, alVolver, derecha }) {
  return h('header', { class: 'encabezado capa' },
    alVolver ? BotonIcono({ ico: 'atras', etiqueta: 'Volver', alTocar: alVolver }) : null,
    Letrero({ titulo, nivel: 'h1', inc: -2 }),
    h('div', { class: 'espacio' }), derecha || null);
}

export function Etiqueta(texto, color = '', inc = 4) {
  return h('span', { class: `etiqueta ${color}`, style: `--inc:${inc}deg` }, texto);
}

export function Interruptor({ id, titulo, desc, valor, alCambiar, ico }) {
  const b = h('button', { type: 'button', class: 'interruptor', role: 'switch', id, 'aria-checked': String(!!valor), 'aria-labelledby': id + '-t' });
  b.addEventListener('click', () => { const v = b.getAttribute('aria-checked') !== 'true'; b.setAttribute('aria-checked', String(v)); alCambiar?.(v); });
  return h('div', { class: 'fila-ajuste' },
    ico ? h('span', { html: icono(ico, 28), 'aria-hidden': 'true', style: 'display:inline-flex' }) : null,
    h('div', { class: 'txt' }, h('b', { id: id + '-t' }, titulo), desc ? h('span', {}, desc) : null), b);
}

export function Deslizador({ id, titulo, min, max, paso = 1, valor, unidad = '', alCambiar, ico }) {
  const salida = h('output', { for: id, style: 'font-weight:900;min-width:54px;text-align:right' }, valor + unidad);
  const r = h('input', { type: 'range', id, min, max, step: paso, value: valor });
  const pinta = () => { r.style.setProperty('--p', ((r.value - min) / (max - min) * 100) + '%'); salida.textContent = r.value + unidad; };
  r.addEventListener('input', () => { pinta(); alCambiar?.(Number(r.value)); });
  pinta();
  return h('div', { class: 'fila-ajuste', style: 'flex-wrap:wrap' },
    ico ? h('span', { html: icono(ico, 28), 'aria-hidden': 'true', style: 'display:inline-flex' }) : null,
    h('label', { class: 'txt', for: id }, h('b', {}, titulo)), salida, h('div', { style: 'flex-basis:100%' }, r));
}

export function Segmentado({ etiqueta, opciones, valor, alCambiar }) {
  const g = h('div', { class: 'segmentado', role: 'group', 'aria-label': etiqueta });
  for (const o of opciones) {
    const b = h('button', { type: 'button', 'aria-pressed': String(o.valor === valor) }, o.texto);
    b.addEventListener('click', () => { for (const x of g.children) x.setAttribute('aria-pressed', 'false'); b.setAttribute('aria-pressed', 'true'); alCambiar?.(o.valor); });
    g.append(b);
  }
  return g;
}

// Hoja inferior: se cierra con la X, tocando fuera o con Escape; devuelve el foco al cerrar.
export function abrirHoja({ titulo, contenido, alCerrar, etiqueta }) {
  const capa = document.getElementById('capa-hojas');
  const previo = document.activeElement;
  const velo = h('div', { class: 'velo' });
  const hoja = h('section', { class: 'hoja', role: 'dialog', 'aria-modal': 'true', 'aria-label': etiqueta || titulo || 'Ventana' },
    h('div', { class: 'asa', 'aria-hidden': 'true' }),
    BotonIcono({ ico: 'cerrar', etiqueta: 'Cerrar', alTocar: () => cerrar('cerrar'), extra: 'cerrar' }),
    titulo ? h('h2', {}, titulo) : null);
  if (contenido) hoja.append(contenido);
  let cerrada = false;
  function cerrar(motivo) {
    if (cerrada) return; cerrada = true;
    document.removeEventListener('keydown', tecla);
    velo.remove(); hoja.remove();
    capa.style.pointerEvents = 'none';
    previo?.focus?.();
    alCerrar?.(motivo);
  }
  const tecla = e => { if (e.key === 'Escape') cerrar('cerrar'); };
  velo.addEventListener('click', () => cerrar('cerrar'));
  document.addEventListener('keydown', tecla);
  capa.append(velo, hoja);
  requestAnimationFrame(() => (hoja.querySelector('.acciones button, input, .boton') || hoja.querySelector('button'))?.focus());
  return { hoja, cerrar };
}

export function avisar(texto, { simulado = false } = {}) {
  const a = h('div', { class: 'aviso' + (simulado ? ' simulado' : '') }, texto);
  document.getElementById('avisos').append(a);
  setTimeout(() => a.remove(), 3300);
}

const estallido = (relleno, centro) => `<svg viewBox="0 0 340 260" aria-hidden="true">
<polygon points="170,4 196,70 262,30 236,100 330,98 252,140 318,198 222,176 214,250 170,190 126,250 118,176 22,198 88,140 10,98 104,100 78,30 144,70" fill="${relleno}" stroke="#141414" stroke-width="5" stroke-linejoin="round"/>
<polygon points="170,40 186,88 232,64 214,112 278,112 224,138 268,178 204,164 198,212 170,172 142,212 136,164 72,178 116,138 62,112 126,112 108,64 154,88" fill="${centro}" stroke="#141414" stroke-width="4" stroke-linejoin="round"/></svg>`;

// Celebración a pantalla completa. Se salta tocando; si no, sigue sola.
export function Celebracion({ grito, puntos, nota, colores = ['#FFC72C', '#D21F1B'], espera = 2300, alSeguir }) {
  const el = h('button', { type: 'button', class: 'celebracion', 'aria-label': `${grito}${puntos ? ', ' + puntos : ''}. Toca para seguir` },
    h('div', { class: 'estallido' }, h('div', { html: estallido(...colores), style: 'position:absolute;inset:0' }),
      h('div', { class: 'grito' }, grito), puntos ? h('div', { class: 'puntos' }, puntos) : null),
    nota ? h('div', { class: 'nota' }, nota) : null,
    h('div', { class: 'seguir' }, 'Toca para seguir'));
  let hecho = false;
  const seguir = () => { if (hecho) return; hecho = true; clearTimeout(t); el.remove(); alSeguir?.(); };
  const t = setTimeout(seguir, espera);
  el.addEventListener('click', seguir);
  return el;
}
