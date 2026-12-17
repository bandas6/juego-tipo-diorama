// Editor del patio visto desde arriba: cuadrícula que encaja sola, girar 90°, quitar, deshacer,
// nombre y color de la tienda, y vista 3D para ver cómo queda. La cancha no se decora.
import { estado, guardar } from '../estado.js';
import { h, Encabezado, Boton, BotonIcono, abrirHoja, avisar, Segmentado } from '../ui.js';
import { PIEZAS, FIGURAS, ORDEN_BANDEJA, PATIO, COLORES_TIENDA, PATIO_INICIAL, huella, cabe } from '../piezas.js';
import { crearDiorama } from '../diorama.js';
import { pedirCuenta } from '../cuenta.js';
import { icono } from '../iconos.js';
import { sonar } from '../sonido.js';

const MINI = {
  nevera: `<svg viewBox="0 0 40 40"><rect x="6" y="4" width="28" height="32" rx="3" fill="#D21F1B" stroke="#141414" stroke-width="2.5"/><rect x="10" y="8" width="20" height="14" fill="#FFF" stroke="#141414" stroke-width="2"/></svg>`,
  banca: `<svg viewBox="0 0 40 80"><rect x="6" y="4" width="28" height="72" rx="3" fill="#9A6239" stroke="#141414" stroke-width="2.5"/><path d="M6 28h28M6 52h28" stroke="#141414" stroke-width="2"/></svg>`,
};
// Las cajas giran de verdad (se ve la banca acostada); las figuras solo se voltean.
function estiloDibujo(p) {
  const d = PIEZAS[p.clase];
  if (d.tipo === 'caja') return `position:absolute;left:50%;top:50%;width:calc(var(--c)*${d.ancho});height:calc(var(--c)*${d.fondo});transform:translate(-50%,-50%) rotate(${p.rot}deg)`;
  return p.rot % 180 ? 'transform:scaleX(-1)' : '';
}
const dibujo = clase => MINI[clase] || FIGURAS[PIEZAS[clase].figura];

export function montar(el, { ir, volver }) {
  el.classList.add('en-noche', 'editor');
  const patio = estado.patio;
  const deshacer = [];
  let sel = null, vista3d = false, d3 = null, n = Date.now() % 1000;

  const foto = () => JSON.stringify(patio);
  const recordar = () => { deshacer.push(foto()); if (deshacer.length > 40) deshacer.shift(); botonDeshacer.disabled = false; };
  const cambio = () => { guardar(); pintar(); };

  const plano = h('div', { class: 'plano-patio', role: 'application', 'aria-label': 'Plano del patio. Flechas para mover la pieza escogida, R para girar, Suprimir para quitar.', tabindex: 0 });
  const zona = h('div', { class: 'zona-plano crece capa' }, plano);
  const herramientas = h('div', { class: 'herramientas', hidden: true },
    h('span', { class: 'nombre-pieza' }),
    BotonIcono({ ico: 'girar', etiqueta: 'Girar 90 grados', alTocar: () => girar() }),
    BotonIcono({ ico: 'quitar', etiqueta: 'Quitar pieza', alTocar: () => quitar() }));
  const botonDeshacer = BotonIcono({ ico: 'deshacer', etiqueta: 'Deshacer', alTocar: () => { const f = deshacer.pop(); if (!f) return; Object.assign(patio, JSON.parse(f)); sel = null; botonDeshacer.disabled = !deshacer.length; cambio(); avisar('Deshecho'); } });
  botonDeshacer.disabled = true;
  const botonVista = BotonIcono({ ico: 'cubo', etiqueta: 'Ver en 3D', alTocar: () => alternarVista() });
  const bandeja = h('div', { class: 'bandeja capa', role: 'toolbar', 'aria-label': 'Piezas para poner' },
    ...ORDEN_BANDEJA.map(c => h('button', { type: 'button', class: 'pieza-bandeja', onclick: () => poner(c), 'aria-label': `Poner ${PIEZAS[c].nombre}` },
      h('span', { class: 'dibujo', html: dibujo(c), 'aria-hidden': 'true' }), h('span', {}, PIEZAS[c].nombre))));

  // ---------- Plano ----------
  let celda = 30;
  function medir() {
    const r = zona.getBoundingClientRect();
    celda = Math.floor(Math.min((r.width - 8) / PATIO.cols, (r.height - 8) / PATIO.filas));
    plano.style.setProperty('--c', celda + 'px');
    plano.style.width = celda * PATIO.cols + 'px'; plano.style.height = celda * PATIO.filas + 'px';
  }
  const ro = new ResizeObserver(() => { medir(); }); ro.observe(zona);

  function pintar() {
    const color = COLORES_TIENDA.find(c => c.id === patio.colorTienda) || COLORES_TIENDA[0];
    const t = PATIO.tienda;
    plano.replaceChildren(
      h('div', { class: 'cancha-plano', style: `left:calc(var(--c)*${PATIO.canchaX});width:calc(var(--c)*${PATIO.cols - PATIO.canchaX})` },
        h('span', {}, 'Cancha'), h('small', {}, 'no se decora')),
      h('div', { class: 'tienda-plano', style: `left:0;top:0;width:calc(var(--c)*${t.ancho});height:calc(var(--c)*${t.fondo});background:${color.base}` },
        h('span', {}, patio.nombre || 'El Patio')));
    for (const p of patio.piezas) {
      const hu = huella(p);
      const b = h('button', { type: 'button', class: 'pieza' + (sel === p.id ? ' sel' : ''), 'data-id': p.id,
        style: `left:calc(var(--c)*${p.x});top:calc(var(--c)*${p.y});width:calc(var(--c)*${hu.ancho});height:calc(var(--c)*${hu.fondo})`,
        'aria-label': `${PIEZAS[p.clase].nombre}${sel === p.id ? ', escogida' : ''}`, 'aria-pressed': String(sel === p.id) },
        h('span', { class: 'dibujo', style: estiloDibujo(p), html: dibujo(p.clase) }));
      b.addEventListener('pointerdown', e => arrastrar(e, p));
      plano.append(b);
    }
    const p = patio.piezas.find(x => x.id === sel);
    herramientas.hidden = !p;
    if (p) herramientas.querySelector('.nombre-pieza').textContent = PIEZAS[p.clase].nombre;
    if (vista3d && d3) d3.actualizar(patio);
  }

  function arrastrar(e, p) {
    e.preventDefault();
    const b = e.currentTarget;
    const r0 = plano.getBoundingClientRect();
    const ox = e.clientX - r0.left - p.x * celda, oy = e.clientY - r0.top - p.y * celda;
    let movio = false, nx = p.x, ny = p.y;
    b.setPointerCapture(e.pointerId);
    b.classList.add('arrastrando');
    const mover = ev => {
      const x = ev.clientX - r0.left - ox, y = ev.clientY - r0.top - oy;
      if (!movio && Math.hypot(x - p.x * celda, y - p.y * celda) < 6) return;
      movio = true;
      b.style.left = x + 'px'; b.style.top = y + 'px';
      nx = Math.round(x / celda); ny = Math.round(y / celda);
      b.classList.toggle('no-cabe', !cabe(patio.piezas, p, nx, ny));
    };
    const fin = () => {
      b.removeEventListener('pointermove', mover); b.removeEventListener('pointerup', fin); b.removeEventListener('pointercancel', fin);
      if (!movio) { sel = sel === p.id ? null : p.id; sonar('toque'); return pintar(); }
      if (cabe(patio.piezas, p, nx, ny)) { if (nx !== p.x || ny !== p.y) { recordar(); p.x = nx; p.y = ny; sonar('toque'); } sel = p.id; }
      else avisar('Ahí no cabe: choca con otra pieza, la tienda o la cancha');
      cambio();
    };
    b.addEventListener('pointermove', mover); b.addEventListener('pointerup', fin); b.addEventListener('pointercancel', fin);
  }

  function poner(clase) {
    const p = { id: 'n' + (++n), clase, x: 0, y: 0, rot: 0 };
    // Busca la casilla libre más cerca del centro del patio.
    const libres = [];
    for (let y = 0; y < PATIO.filas; y++) for (let x = 0; x < PATIO.canchaX; x++) if (cabe(patio.piezas, p, x, y)) libres.push([x, y]);
    if (!libres.length) return avisar('No queda espacio. Quita alguna pieza primero.');
    libres.sort((a, b) => Math.hypot(a[0] - 2, a[1] - 7) - Math.hypot(b[0] - 2, b[1] - 7));
    recordar();
    [p.x, p.y] = libres[0];
    patio.piezas.push(p); sel = p.id; sonar('toque');
    if (vista3d) alternarVista();
    cambio();
    avisar(`${PIEZAS[clase].nombre} puesta. Arrástrala a donde quieras.`);
  }
  function girar() {
    const p = patio.piezas.find(x => x.id === sel); if (!p) return;
    const rot = (p.rot + 90) % 360;
    if (!cabe(patio.piezas, p, p.x, p.y, rot)) return avisar('No cabe girada aquí. Muévela un poco primero.');
    recordar(); p.rot = rot; sonar('toque'); cambio();
  }
  function quitar() {
    const i = patio.piezas.findIndex(x => x.id === sel); if (i < 0) return;
    recordar(); const [p] = patio.piezas.splice(i, 1); sel = null; cambio();
    avisar(`${PIEZAS[p.clase].nombre} quitada. Puedes deshacer.`);
  }
  plano.addEventListener('keydown', e => {
    const p = patio.piezas.find(x => x.id === sel);
    if (!p) { if (e.key.startsWith('Arrow') && patio.piezas.length) { sel = patio.piezas[0].id; pintar(); e.preventDefault(); } return; }
    const m = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] }[e.key];
    if (m) { e.preventDefault(); if (cabe(patio.piezas, p, p.x + m[0], p.y + m[1])) { recordar(); p.x += m[0]; p.y += m[1]; cambio(); } }
    else if (e.key === 'r' || e.key === 'R') girar();
    else if (e.key === 'Delete' || e.key === 'Backspace') quitar();
    else if (e.key === 'Tab' && !e.shiftKey) { const i = patio.piezas.indexOf(p); if (i < patio.piezas.length - 1) { e.preventDefault(); sel = patio.piezas[i + 1].id; pintar(); } }
    else if (e.key === 'Escape') { sel = null; pintar(); }
  });
  plano.addEventListener('pointerdown', e => { if (e.target === plano) { sel = null; pintar(); } });

  function alternarVista() {
    vista3d = !vista3d;
    botonVista.innerHTML = icono(vista3d ? 'plano' : 'cubo', 24);
    botonVista.setAttribute('aria-label', vista3d ? 'Ver el plano' : 'Ver en 3D');
    if (vista3d) {
      plano.hidden = true; herramientas.hidden = true;
      d3 = crearDiorama(zona, { patio, girable: true, etiqueta: 'Así queda tu patio' });
    } else { d3?.destruir(); d3 = null; plano.hidden = false; pintar(); }
  }

  function tienda() {
    const nombre = h('input', { class: 'campo', id: 't-nombre', value: patio.nombre, maxlength: 18, autocomplete: 'off' });
    const contenido = h('div', {},
      h('label', { for: 't-nombre', style: 'display:block;font-weight:900;margin-bottom:6px' }, 'Nombre del letrero'), nombre,
      h('p', { style: 'margin:14px 0 6px;font-weight:900' }, 'Color de la tienda'),
      h('div', { class: 'colores', role: 'radiogroup', 'aria-label': 'Color de la tienda' },
        ...COLORES_TIENDA.map(c => h('button', { type: 'button', role: 'radio', class: 'color', 'aria-checked': String(c.id === patio.colorTienda), 'aria-label': c.nombre, style: `--c:${c.base}`,
          onclick: e => { for (const x of e.currentTarget.parentNode.children) x.setAttribute('aria-checked', 'false'); e.currentTarget.setAttribute('aria-checked', 'true'); recordar(); patio.colorTienda = c.id; cambio(); } },
          h('span', {}, c.nombre)))),
      h('div', { class: 'acciones' },
        Boton({ texto: 'LISTO', variante: 'principal', ancho: true, alTocar: () => hoja.cerrar('listo') }),
        Boton({ texto: 'Volver a la plantilla', ico: 'repetir', ancho: true, alTocar: () => { recordar(); Object.assign(patio, structuredClone(PATIO_INICIAL)); sel = null; cambio(); hoja.cerrar('plantilla'); avisar('Volviste a la plantilla. Puedes deshacer.'); } })));
    const hoja = abrirHoja({ titulo: 'Tu tienda', contenido, alCerrar: () => {
      const v = nombre.value.trim() || 'El Patio';
      if (v !== patio.nombre) { recordar(); patio.nombre = v; cambio(); }
    } });
  }

  el.append(
    Encabezado({ titulo: 'Mi cancha', alVolver: () => volver(), derecha: h('div', { class: 'grupo-iconos' }, botonDeshacer, botonVista) }),
    h('div', { class: 'capa fila-editor' },
      Boton({ texto: 'Tienda y letrero', ico: 'rodillo', variante: 'amarillo', alTocar: tienda }),
      herramientas),
    zona, bandeja,
    h('div', { class: 'capa abajo' }, Boton({ texto: 'GUARDAR', ico: 'guardar', variante: 'principal', ancho: true, alTocar: async () => {
      guardar();
      const ok = await pedirCuenta();
      if (ok) avisar('Patio guardado en tu cuenta de prueba', { simulado: true });
      else avisar('Tu decoración quedó en este celular. Puedes seguir.');
    } })));
  medir(); pintar();
  return { destruir() { ro.disconnect(); d3?.destruir(); } };
}
