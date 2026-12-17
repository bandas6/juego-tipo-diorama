// Explorar: mapa ilustrado de noche (no es un mapa real) con letreros de canchas y juegos de barrio.
import { estado, guardar } from '../estado.js';
import { h, Encabezado, Boton, BotonIcono, Etiqueta, abrirHoja, avisar } from '../ui.js';
import { crearDiorama } from '../diorama.js';
import { pedirCuenta } from '../cuenta.js';
import { icono } from '../iconos.js';
import { PATIO_INICIAL } from '../piezas.js';

const TIPOS = { tejo: { nombre: 'Tejo', color: '#D21F1B' }, rana: { nombre: 'Rana', color: '#17804A' }, billar: { nombre: 'Billar', color: '#1C4FA0' }, bolos: { nombre: 'Bolos', color: '#5A4636' } };
// Lugares de ejemplo: nombres inventados sobre un mapa ilustrativo.
const LUGARES = [
  { id: 'patio', nombre: 'El Patio', barrio: 'Siloé', tipo: 'tejo', x: 24, y: 62, record: 24, color: 'turquesa' },
  { id: 'monona', nombre: 'Club La Moñona', barrio: 'San Antonio', tipo: 'tejo', x: 40, y: 48, record: 31, color: 'rosado' },
  { id: 'cuadra', nombre: 'Tejo La Cuadra', barrio: 'Alameda', tipo: 'tejo', x: 68, y: 68, record: 18, color: 'amarillo' },
  { id: 'esquina', nombre: 'Rana Don Chepe', barrio: 'El Peñón', tipo: 'rana', x: 32, y: 22, record: 12 },
  { id: 'taco', nombre: 'Billares El Taco', barrio: 'Granada', tipo: 'billar', x: 70, y: 36 },
  { id: 'chuza', nombre: 'Bolos La Chuza', barrio: 'Pance', tipo: 'bolos', x: 58, y: 84 },
];

function mapaSvg() {
  // Lomas al occidente, río que baja, calles y manzanas con ventanitas encendidas.
  let manzanas = '';
  for (let i = 0; i < 9; i++) for (let j = 0; j < 12; j++) {
    const x = 120 + i * 30 + (j % 2) * 6, y = 40 + j * 34;
    if ((i * 7 + j * 3) % 5 === 0) continue;
    manzanas += `<rect x="${x}" y="${y}" width="22" height="24" rx="3" fill="#2E2650" stroke="#141414" stroke-width="1.5"/>`;
    if ((i + j) % 3 === 0) manzanas += `<rect x="${x + 6}" y="${y + 7}" width="5" height="5" fill="#FFC86B"/><rect x="${x + 13}" y="${y + 13}" width="4" height="4" fill="#FFC86B" opacity=".7"/>`;
  }
  return `<svg viewBox="0 0 400 460" preserveAspectRatio="xMidYMid slice" aria-hidden="true">
  <rect width="400" height="460" fill="#201A38"/>
  ${manzanas}
  <path d="M0 0h110c-10 60 14 120-6 190s10 150-10 270H0z" fill="#2B2342" stroke="#141414" stroke-width="3"/>
  <path d="M20 40c20 10 40-4 60 6M14 120c26 8 44-6 70 4M18 220c22 10 46-4 66 6M10 320c26 8 50-4 76 6" stroke="#3E3460" stroke-width="5" fill="none" stroke-linecap="round"/>
  <g stroke="#141414" stroke-width="2.5" fill="#FFF4DC"><path d="M40 70v-22M33 55h14"/><path d="M58 64v-26M50 46h16"/><path d="M76 72v-20M70 58h12"/></g>
  <path d="M260 0c-20 80 50 120 10 200s40 150 10 260" stroke="#141414" stroke-width="20" fill="none"/>
  <path d="M260 0c-20 80 50 120 10 200s40 150 10 260" stroke="#2F6FA8" stroke-width="14" fill="none"/>
  <g stroke="#141414" stroke-width="9" fill="none" stroke-linecap="round"><path d="M100 120h300M110 300h290M180 0v460M340 0l-30 460"/></g>
  <g stroke="#B9A57E" stroke-width="5" fill="none" stroke-linecap="round"><path d="M100 120h300M110 300h290M180 0v460M340 0l-30 460"/></g>
  <text x="285" y="230" fill="#9CC3E6" font-family="Nunito" font-weight="900" font-size="12" transform="rotate(80 285 230)">río</text>
  <text x="18" y="440" fill="#9A8DC0" font-family="Nunito" font-weight="900" font-size="12">lomas</text>
  </svg>`;
}

export function montar(el, { ir, volver }) {
  el.classList.add('en-noche', 'explorar');
  const extras = [];
  let filtro = 'todos', busca = '', marcando = false;
  const mapa = h('div', { class: 'mapa crece capa', html: mapaSvg() });
  const pines = h('div', { class: 'pines' });
  mapa.append(pines);
  const ayuda = h('div', { class: 'ayuda-mapa', hidden: true }, 'Toca el mapa donde queda el lugar');
  mapa.append(ayuda, h('span', { class: 'nota-mapa' }, 'Mapa ilustrativo · lugares de ejemplo'));

  const pinta = () => {
    pines.replaceChildren();
    for (const l of [...LUGARES, ...extras]) {
      if (filtro !== 'todos' && l.tipo !== filtro) continue;
      if (busca && !(l.nombre + ' ' + l.barrio).toLowerCase().includes(busca)) continue;
      const t = TIPOS[l.tipo];
      pines.append(h('button', { type: 'button', class: 'pin-letrero', style: `left:${l.x}%;top:${l.y}%;--c:${t.color}`, 'aria-label': `${l.nombre}, ${t.nombre}, ${l.barrio}`, onclick: e => { e.stopPropagation(); ficha(l); } },
        h('span', { class: 'tipo' }, t.nombre), h('span', { class: 'nombre' }, l.nombre)));
    }
    if (!pines.children.length) pines.append(h('p', { class: 'vacio' }, 'No hay lugares con ese filtro. Prueba con «Todos».'));
  };
  const chips = h('div', { class: 'chips capa', role: 'group', 'aria-label': 'Filtrar por juego' },
    ...['todos', 'tejo', 'rana', 'billar', 'bolos'].map(k => h('button', { type: 'button', class: 'chip', 'aria-pressed': String(k === filtro),
      onclick: e => { filtro = k; for (const c of chips.children) c.setAttribute('aria-pressed', String(c === e.currentTarget)); pinta(); } }, k === 'todos' ? 'Todos' : TIPOS[k].nombre)));
  const campo = h('input', { class: 'campo', type: 'search', placeholder: 'Buscar lugar o barrio', 'aria-label': 'Buscar lugar o barrio', enterkeyhint: 'search' });
  campo.addEventListener('input', () => { busca = campo.value.trim().toLowerCase(); pinta(); });

  mapa.addEventListener('click', e => {
    if (!marcando) return;
    const r = mapa.getBoundingClientRect();
    const x = Math.round((e.clientX - r.left) / r.width * 100), y = Math.round((e.clientY - r.top) / r.height * 100);
    marcando = false; ayuda.hidden = true; mapa.classList.remove('marcando');
    formularioLugar(x, y);
  });

  function ficha(l) {
    const t = TIPOS[l.tipo];
    const mini = h('div', { class: 'mini-diorama ficha' });
    const contenido = h('div', {},
      h('div', { class: 'cabeza-ficha' }, Etiqueta(t.nombre, l.tipo === 'tejo' ? 'roja' : l.tipo === 'rana' ? '' : 'azul', -4), h('span', { class: 'sub' }, l.barrio + ' · Cali')),
      l.tipo === 'tejo' ? mini : h('div', { class: 'pronto' }, h('span', { html: icono('cubo', 40), 'aria-hidden': 'true' }), h('b', {}, `${t.nombre} en 3D: próximamente`), h('span', {}, 'Por ahora solo se juega tejo.')),
      l.record ? h('p', { class: 'record' }, h('span', { html: icono('trofeo', 22), 'aria-hidden': 'true' }), `Récord del lugar: ${l.record} puntos`) : null,
      h('div', { class: 'acciones' },
        l.tipo === 'tejo' ? Boton({ texto: 'JUGAR AQUÍ', ico: 'jugar', variante: 'principal', ancho: true, alTocar: () => { estado.partida = { modo: estado.partida?.modo || 'cpu', lugar: l.nombre }; guardar(); hoja.cerrar('jugar'); ir('jugar'); } })
          : Boton({ texto: 'Próximamente', variante: 'amarillo', ancho: true, deshabilitado: true }),
        h('div', { class: 'fila2' },
          Boton({ texto: 'Reportar', ico: 'reportar', alTocar: () => { hoja.cerrar('x'); avisar('Gracias. Reporte de prueba recibido', { simulado: true }); } }),
          Boton({ texto: 'Es mío', ico: 'sello', alTocar: () => { hoja.cerrar('x'); avisar('Reclamo de prueba: te pediríamos una foto del lugar', { simulado: true }); } }))));
    let d = null;
    const hoja = abrirHoja({ titulo: l.nombre, contenido, etiqueta: `Ficha de ${l.nombre}`, alCerrar: () => d?.destruir() });
    if (l.tipo === 'tejo') {
      const patio = l.id === 'patio' ? estado.patio : { ...structuredClone(PATIO_INICIAL), nombre: l.nombre, colorTienda: l.color || 'rosado' };
      d = crearDiorama(mini, { patio, rz: -30, rx: 56, tejos: [{ u: -0.1, v: 0.6 }], etiqueta: `Diorama de ${l.nombre}` });
    }
  }

  function formularioLugar(x, y) {
    let tipo = 'tejo';
    const nombre = h('input', { class: 'campo', id: 'nl-nombre', placeholder: 'Ej.: Tejo Donde Mario', maxlength: 40, autocomplete: 'off' });
    const tipos = h('div', { class: 'chips', role: 'group', 'aria-label': 'Tipo de juego' },
      ...Object.entries(TIPOS).map(([k, t]) => h('button', { type: 'button', class: 'chip', 'aria-pressed': String(k === tipo), onclick: e => { tipo = k; for (const c of tipos.children) c.setAttribute('aria-pressed', String(c === e.currentTarget)); } }, t.nombre)));
    const contenido = h('form', { onsubmit: e => {
      e.preventDefault();
      const n = nombre.value.trim();
      if (!n) { nombre.focus(); avisar('Escribe el nombre del lugar'); return; }
      extras.push({ id: 'x' + extras.length, nombre: n, barrio: 'Lugar nuevo', tipo, x: Math.max(6, Math.min(80, x)), y: Math.max(8, Math.min(92, y)) });
      hoja.cerrar('listo'); pinta();
      avisar(`«${n.slice(0, 30)}» quedó marcado solo en este celular`, { simulado: true });
    } },
      h('label', { for: 'nl-nombre', style: 'display:block;font-weight:900;margin-bottom:6px' }, 'Nombre del lugar'), nombre,
      h('p', { style: 'margin:14px 0 6px;font-weight:900' }, '¿Qué se juega?'), tipos,
      h('p', { class: 'sub' }, 'Solo lugares públicos, nunca casas particulares.'),
      h('div', { class: 'acciones' }, Boton({ texto: 'MARCAR LUGAR', ico: 'pin', variante: 'principal', ancho: true, tipo: 'submit' })));
    const hoja = abrirHoja({ titulo: 'Lugar nuevo', contenido });
  }

  el.append(
    Encabezado({ titulo: 'Explorar', alVolver: () => volver() }),
    h('div', { class: 'capa', style: 'margin-bottom:8px' }, campo),
    chips, mapa,
    h('div', { class: 'capa abajo' }, Boton({ texto: 'MARCAR LUGAR', ico: 'mas', variante: 'principal', ancho: true, alTocar: async () => {
      const ok = await pedirCuenta({ titulo: 'Marca tu cancha', texto: 'Para marcar un lugar necesitas cuenta: así sabemos quién lo sugirió.' });
      if (!ok) { avisar('Sin cuenta no se marcan lugares. Puedes seguir explorando.'); return; }
      marcando = true; ayuda.hidden = false; mapa.classList.add('marcando');
    } })));
  pinta();
}
