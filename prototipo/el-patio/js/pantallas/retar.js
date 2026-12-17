// Retar: preparar el reto y "enviarlo". Es simulado: no se abre WhatsApp ni se envía nada.
import { estado, guardar } from '../estado.js';
import { h, Encabezado, Boton, Letrero, avisar } from '../ui.js';
import { crearDiorama } from '../diorama.js';

export function montar(el, { ir, volver }) {
  el.classList.add('en-noche');
  const marca = estado.marcaReto;
  let tiros = 5;
  const codigo = 'r' + ((estado.partidas || 1) * 7919).toString(36);
  const enlace = `https://elpatio.example/reto/${codigo}`;
  const vista = h('div', { class: 'burbuja' });
  const pinta = () => {
    vista.replaceChildren(
      h('b', {}, '¡Te reto al tejo!'),
      h('span', {}, marca != null ? `Hice ${marca} puntos en ${tiros} tiros en ${estado.patio.nombre}. ¿Me ganas?` : `A ${tiros} tiros en ${estado.patio.nombre}. ¿Quién hace más?`),
      h('span', { class: 'enlace' }, enlace));
  };
  const chips = h('div', { class: 'chips', role: 'group', 'aria-label': 'Cantidad de tiros' },
    ...[5, 10].map(n => h('button', { type: 'button', class: 'chip', 'aria-pressed': String(n === tiros), onclick: e => { tiros = n; for (const c of chips.children) c.setAttribute('aria-pressed', String(c === e.currentTarget)); pinta(); } }, `${n} tiros`)));
  const mini = h('div', { class: 'mini-diorama' });
  el.append(
    Encabezado({ titulo: 'Retar', alVolver: () => volver() }),
    h('div', { class: 'crece capa desliza' },
      h('div', { class: 'fila-reto' }, mini,
        Letrero({ titulo: marca != null ? `${marca} PUNTOS` : 'SIN MARCA', sub: 'TU MARCA', inc: 3 })),
      marca == null ? h('p', { class: 'sub', style: 'margin:10px 0' }, 'Aún no tienes marca. Puedes retar igual o hacerla primero.') : null,
      marca == null ? Boton({ texto: 'Hacer mi marca', ico: 'jugar', variante: 'amarillo', ancho: true, alTocar: () => { estado.partida = { modo: 'reto', lugar: estado.patio.nombre }; guardar(); ir('partida'); } }) : null,
      h('h2', { class: 'titulo-seccion' }, 'Así llega el mensaje'),
      vista,
      h('h2', { class: 'titulo-seccion' }, 'Tiros del reto'),
      chips,
      h('p', { class: 'sub' }, 'Quien abra el enlace juega en tu patio, con tu decoración.')),
    h('div', { class: 'capa abajo' },
      Boton({ texto: 'ENVIAR POR WHATSAPP', ico: 'mensaje', variante: 'principal', ancho: true, alTocar: () => avisar('No se envió nada: en el prototipo el envío es simulado', { simulado: true }) }),
      Boton({ texto: 'Copiar enlace', ico: 'enlace', variante: 'amarillo', ancho: true, alTocar: async () => {
        try { await navigator.clipboard.writeText(enlace); avisar('Enlace de prueba copiado', { simulado: true }); }
        catch { avisar('No se pudo copiar. El enlace es: ' + enlace, { simulado: true }); }
      } })));
  pinta();
  const d = crearDiorama(mini, { patio: estado.patio, rz: -28, rx: 55, tejos: [{ u: 0.1, v: 0.45 }], etiqueta: 'Tu patio' });
  return { destruir: () => d.destruir() };
}
