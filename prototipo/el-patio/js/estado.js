// Estado del prototipo. Se guarda en este celular (localStorage) si el navegador lo permite;
// si no, el prototipo funciona igual y solo olvida al cerrar.
import { PATIO_INICIAL } from './piezas.js';

const CLAVE = 'el-patio-prototipo-v1';
const base = () => ({
  ajustes: { asistido: false, sensibilidad: 100, sonido: true, vibracion: true, avisos: false, hora: 'noche' },
  patio: structuredClone(PATIO_INICIAL),
  cuenta: false,
  tutorialVisto: false,
  partidas: 0,
  marcaReto: null,
  partida: { modo: 'cpu', lugar: null },
  resultado: null,
});

export const estado = (() => {
  let e = base();
  try {
    const g = JSON.parse(localStorage.getItem(CLAVE) || 'null');
    if (g) e = { ...e, ...g, ajustes: { ...e.ajustes, ...g.ajustes } };
  } catch { /* sin almacenamiento: seguimos con lo de base */ }
  return e;
})();

export function guardar() {
  try { localStorage.setItem(CLAVE, JSON.stringify(estado)); } catch { /* ignorar */ }
}

export function borrarTodo() {
  try { localStorage.removeItem(CLAVE); } catch { /* ignorar */ }
  Object.assign(estado, base());
}
