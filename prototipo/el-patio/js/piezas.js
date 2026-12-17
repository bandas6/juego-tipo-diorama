// Catálogo de piezas del patio. Lo usan el diorama 3D, el editor (plano) y la bandeja.
// ancho/fondo: casillas que ocupa (antes de girar). alto: en casillas, para las cajas.
const K = '#141414';

export const FIGURAS = {
  silla: `<svg viewBox="0 0 40 52"><path d="M8 4h24l-2 22H10z" fill="#F4F1EA" stroke="${K}" stroke-width="2.5" stroke-linejoin="round"/><path d="M12 9h16M12 15h16" stroke="#C9C2B8" stroke-width="2"/><path d="M5 26h30v6H5z" fill="#FFFFFF" stroke="${K}" stroke-width="2.5" stroke-linejoin="round"/><path d="M8 32l-3 18M32 32l3 18M14 32l-1 16M26 32l1 16" stroke="${K}" stroke-width="3" stroke-linecap="round"/></svg>`,
  mata: `<svg viewBox="0 0 44 60"><path d="M22 34C10 30 4 18 8 8c6 6 10 14 14 26zM22 34c12-4 18-16 14-26-6 6-10 14-14 26zM22 34C18 20 22 6 22 2c2 4 6 18 0 32z" fill="#3E9B4F" stroke="${K}" stroke-width="2" stroke-linejoin="round"/><path d="M10 34h24l-3 24H13z" fill="#C8572A" stroke="${K}" stroke-width="2.5" stroke-linejoin="round"/><path d="M9 34h26v5H9z" fill="#E07A45" stroke="${K}" stroke-width="2.5"/></svg>`,
  heliconia: `<svg viewBox="0 0 44 70"><path d="M20 68V20M26 68V30" stroke="#2F7A3A" stroke-width="3"/><path d="M8 40c0-14 6-24 12-28-2 12-4 20-12 28zM36 46c0-12-4-20-10-24 0 10 2 18 10 24z" fill="#3E9B4F" stroke="${K}" stroke-width="2" stroke-linejoin="round"/><path d="M20 22l-9 5 8 1-7 7 9-1-5 8 8-4" fill="#E0322B" stroke="${K}" stroke-width="2" stroke-linejoin="round"/><path d="M26 30l8 4-7 2 6 6-8-1 4 7-7-4" fill="#FFB020" stroke="${K}" stroke-width="2" stroke-linejoin="round"/></svg>`,
  perro: `<svg viewBox="0 0 64 34"><path d="M6 28c0-12 14-18 30-16 12 1 20 6 20 16z" fill="#C98A4B" stroke="${K}" stroke-width="2.5" stroke-linejoin="round"/><path d="M44 16c4-8 14-8 16 0 1 6-3 12-10 12-5 0-8-4-6-12z" fill="#D99A58" stroke="${K}" stroke-width="2.5" stroke-linejoin="round"/><path d="M47 13c-2-5 0-9 4-8 1 4 0 6-4 8z" fill="#8A5A2B" stroke="${K}" stroke-width="2"/><path d="M50 21q3 2 6 0" stroke="${K}" stroke-width="2" fill="none" stroke-linecap="round"/><circle cx="60" cy="22" r="1.8" fill="${K}"/><path d="M8 28c-4 0-6-3-4-6" stroke="${K}" stroke-width="2.5" fill="none" stroke-linecap="round"/><path d="M4 31h54" stroke="${K}" stroke-width="2" opacity=".3"/></svg>`,
  mango: `<svg viewBox="0 0 120 150"><path d="M56 148c2-30 0-52-6-70M60 148c0-26 6-48 16-62" stroke="#5B3A22" stroke-width="10" stroke-linecap="round"/><path d="M56 148c2-30 0-52-6-70M60 148c0-26 6-48 16-62" stroke="${K}" stroke-width="13" stroke-linecap="round" opacity=".25"/><path d="M60 6C30 6 8 26 10 52c-8 10-4 30 14 32 6 10 26 12 36 4 12 8 34 6 40-6 16-2 22-20 12-32 4-26-22-44-52-44z" fill="#2F7A3A" stroke="${K}" stroke-width="3" stroke-linejoin="round"/><path d="M30 34c10-10 30-14 46-6M22 60c14 4 30 2 42-6M70 64c10 2 22 0 30-8" stroke="#3E9B4F" stroke-width="6" stroke-linecap="round" fill="none"/><g stroke="${K}" stroke-width="2"><ellipse cx="34" cy="70" rx="6" ry="8" fill="#FFB020"/><ellipse cx="78" cy="76" rx="6" ry="8" fill="#F28C28"/><ellipse cx="96" cy="54" rx="5" ry="7" fill="#FFB020"/><ellipse cx="54" cy="44" rx="5" ry="7" fill="#F28C28"/></g></svg>`,
  tablero: `<svg viewBox="0 0 54 64"><path d="M10 40l-4 22M44 40l4 22" stroke="${K}" stroke-width="3.5" stroke-linecap="round"/><rect x="3" y="3" width="48" height="38" rx="3" fill="#7A4A2A" stroke="${K}" stroke-width="2.5"/><rect x="8" y="8" width="38" height="28" fill="#23443A"/><path d="M27 10v24M10 18h34" stroke="#FFF4DC" stroke-width="1.5" opacity=".8"/><path d="M12 23v8M15 23v8M18 23v8M11 30l9-6M31 23v8M34 23v8" stroke="#FFF4DC" stroke-width="1.8" stroke-linecap="round"/></svg>`,
  poste: `<svg viewBox="0 0 40 120"><path d="M20 118V8" stroke="#5B3A22" stroke-width="6" stroke-linecap="round"/><path d="M20 118V8" stroke="${K}" stroke-width="8.5" stroke-linecap="round" opacity=".3"/><path d="M20 12c-8 10-14 12-20 12M20 12c8 10 14 12 20 12" stroke="${K}" stroke-width="1.5" fill="none"/><g class="foco"><circle cx="5" cy="22" r="11" fill="#FFC86B" opacity=".28"/><circle cx="35" cy="22" r="11" fill="#FFC86B" opacity=".28"/><circle cx="20" cy="12" r="12" fill="#FFC86B" opacity=".3"/><circle cx="5" cy="22" r="4" fill="#FFE6A8" stroke="${K}" stroke-width="1.5"/><circle cx="35" cy="22" r="4" fill="#FFE6A8" stroke="${K}" stroke-width="1.5"/><circle cx="20" cy="12" r="4.5" fill="#FFF0C8" stroke="${K}" stroke-width="1.5"/></g></svg>`,
};

// tipo: 'figura' (recorte que mira a la cámara) o 'caja' (volumen con caras).
export const PIEZAS = {
  silla:     { nombre: 'Silla',      tipo: 'figura', ancho: 1, fondo: 1, figura: 'silla',     alto: 1.25, w: 0.8 },
  mata:      { nombre: 'Mata',       tipo: 'figura', ancho: 1, fondo: 1, figura: 'mata',      alto: 1.4,  w: 0.95 },
  heliconia: { nombre: 'Heliconia',  tipo: 'figura', ancho: 1, fondo: 1, figura: 'heliconia', alto: 1.8,  w: 1.05 },
  perro:     { nombre: 'Perro',      tipo: 'figura', ancho: 1, fondo: 1, figura: 'perro',     alto: 0.6,  w: 1.15 },
  mango:     { nombre: 'Palo de mango', tipo: 'figura', ancho: 1, fondo: 1, figura: 'mango',  alto: 4.2,  w: 3.4 },
  tablero:   { nombre: 'Tablero',    tipo: 'figura', ancho: 1, fondo: 1, figura: 'tablero',   alto: 1.5,  w: 1.25 },
  poste:     { nombre: 'Bombillos',  tipo: 'figura', ancho: 1, fondo: 1, figura: 'poste',     alto: 3.4,  w: 1.15, luz: true },
  nevera:    { nombre: 'Nevera',     tipo: 'caja',   ancho: 1, fondo: 1, alto: 1.5, colores: ['#D21F1B', '#A81815', '#8E1411'], tapa: '#F4F1EA' },
  banca:     { nombre: 'Banca',      tipo: 'caja',   ancho: 1, fondo: 2, alto: 0.45, colores: ['#9A6239', '#7A4A2A', '#5E3820'] },
};

export const ORDEN_BANDEJA = ['silla', 'mata', 'heliconia', 'banca', 'nevera', 'tablero', 'poste', 'perro', 'mango'];

// Medidas del patio en casillas. La cancha ocupa las columnas 5 a 7 y no se decora:
// así la decoración nunca cambia el juego.
export const PATIO = { cols: 9, filas: 14, canchaX: 5, tienda: { x: 0, y: 0, ancho: 3, fondo: 3 } };

export const COLORES_TIENDA = [
  { id: 'turquesa', nombre: 'Turquesa', base: '#2E9C95', sombra: '#21756F' },
  { id: 'rosado',   nombre: 'Rosado',   base: '#D9668F', sombra: '#A84A6C' },
  { id: 'amarillo', nombre: 'Amarillo', base: '#E8B43A', sombra: '#B88A22' },
  { id: 'azul',     nombre: 'Azul',     base: '#3D6FC2', sombra: '#2B5296' },
];

export const PATIO_INICIAL = {
  nombre: 'El Patio',
  colorTienda: 'turquesa',
  piezas: [
    { id: 'p1', clase: 'silla', x: 0, y: 4, rot: 0 },
    { id: 'p2', clase: 'silla', x: 1, y: 4, rot: 0 },
    { id: 'p3', clase: 'nevera', x: 3, y: 1, rot: 0 },
    { id: 'p4', clase: 'mata', x: 4, y: 0, rot: 0 },
    { id: 'p5', clase: 'perro', x: 1, y: 6, rot: 0 },
    { id: 'p6', clase: 'poste', x: 4, y: 5, rot: 0 },
    { id: 'p7', clase: 'heliconia', x: 0, y: 8, rot: 0 },
    { id: 'p8', clase: 'banca', x: 3, y: 8, rot: 0 },
    { id: 'p9', clase: 'poste', x: 4, y: 11, rot: 0 },
    { id: 'p10', clase: 'mango', x: 1, y: 12, rot: 0 },
    { id: 'p11', clase: 'tablero', x: 3, y: 4, rot: 0 },
  ],
};

// Casillas que ocupa una pieza según su giro.
export function huella(p) {
  const d = PIEZAS[p.clase];
  const girada = p.rot % 180 !== 0;
  return { ancho: girada ? d.fondo : d.ancho, fondo: girada ? d.ancho : d.fondo };
}

export function bloqueada(x, y) {
  const t = PATIO.tienda;
  if (x >= PATIO.canchaX) return true;
  return x >= t.x && x < t.x + t.ancho && y >= t.y && y < t.y + t.fondo;
}

// ¿Cabe la pieza en (x, y) sin chocar con la cancha, la tienda u otra pieza?
export function cabe(piezas, p, x, y, rot = p.rot) {
  const h = huella({ ...p, rot });
  if (x < 0 || y < 0 || x + h.ancho > PATIO.cols || y + h.fondo > PATIO.filas) return false;
  for (let i = x; i < x + h.ancho; i++) for (let j = y; j < y + h.fondo; j++) {
    if (bloqueada(i, j)) return false;
    for (const o of piezas) {
      if (o.id === p.id) continue;
      const ho = huella(o);
      if (i >= o.x && i < o.x + ho.ancho && j >= o.y && j < o.y + ho.fondo) return false;
    }
  }
  return true;
}
