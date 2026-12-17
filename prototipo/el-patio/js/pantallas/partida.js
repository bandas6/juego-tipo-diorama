// Partida de tejo: turnos, reglas, marcador que se esconde al apuntar, pausa y celebraciones.
import { estado, guardar } from '../estado.js';
import { h, BotonIcono, Boton, abrirHoja, Interruptor, Deslizador, Celebracion, avisar } from '../ui.js';
import { crearCancha, evaluarCaida } from '../tejo.js';
import { sonar, vibrar } from '../sonido.js';
import { icono } from '../iconos.js';

export const fondo = { horizonte: 0.24 };
const RONDAS = 5;
const COLORES = ['#D21F1B', '#1C4FA0'];

export function montar(el, { ir }) {
  const modo = estado.partida?.modo || 'cpu';
  const lugar = estado.partida?.lugar || estado.patio.nombre || 'El Patio';
  const jugadores = modo === 'reto' ? [{ nombre: 'Tú', puntos: 0 }]
    : [{ nombre: modo === 'dos' ? 'Jugador 1' : 'Tú', puntos: 0 }, { nombre: modo === 'dos' ? 'Jugador 2' : 'CPU', puntos: 0, cpu: modo === 'cpu' }];
  const stats = jugadores.map(() => ({ mechas: 0, embocinadas: 0, mononas: 0, manos: 0 }));
  let ronda = 1, turno = 0, tirosRonda = [], terminado = false;

  el.classList.add('partida');
  const escena = h('div', { class: 'escena' });
  const hud = h('div', { class: 'hud capa' });
  const marcador = h('div', { class: 'marcador', 'aria-live': 'polite' });
  const rotulo = h('div', { class: 'rotulo-turno' });
  hud.append(marcador, BotonIcono({ ico: 'pausa', etiqueta: 'Pausa', alTocar: pausa }));
  const pie = h('div', { class: 'pie-partida capa' }, rotulo);
  el.append(escena, hud, pie);

  const cancha = crearCancha(escena, {
    ajustes: estado.ajustes,
    alApuntar: a => el.classList.toggle('apuntando', a),
    alCancelar: motivo => { if (motivo === 'toque') pista('Pon el dedo, jala hacia abajo y suelta'); else pista('Tiro cancelado. Jala otra vez'); },
    alLanzar: () => { sonar('lanzar'); pista('¡Allá va!'); },
    alSoltar: caida => resolverTiro(caida),
  });

  function pintarMarcador() {
    marcador.replaceChildren(
      ...jugadores.map((j, i) => h('div', { class: 'casilla' + (i === turno ? ' activo' : ''), style: `--c:${COLORES[i]}` },
        h('span', {}, j.nombre), h('b', {}, j.puntos))),
      h('div', { class: 'ronda' }, modo === 'reto' ? `Tiro ${Math.min(ronda, RONDAS)}/${RONDAS}` : `Ronda ${Math.min(ronda, RONDAS)}/${RONDAS}`));
  }
  function pista(texto) { rotulo.textContent = texto; rotulo.classList.remove('late'); void rotulo.offsetWidth; rotulo.classList.add('late'); }

  function empezarTurno() {
    pintarMarcador();
    const j = jugadores[turno];
    if (j.cpu) {
      pista('Turno de la CPU…');
      cancha.deshabilitar();
      setTimeout(() => {
        if (terminado || !el.isConnected) return;
        sonar('lanzar');
        const buena = Math.random() < 0.18;
        const s = buena ? 0.04 : 0.16;
        const g = () => (Math.random() + Math.random() + Math.random() - 1.5) * s * 1.4;
        cancha.lanzar({ u: g(), v: 0.5 + g() }, COLORES[1]).then(resolverTiro);
      }, 900);
      return;
    }
    cancha.habilitar(COLORES[turno]);
    pista(modo === 'dos' ? `${j.nombre}: jala hacia abajo y suelta` : 'Jala hacia abajo y suelta');
  }

  async function resolverTiro(caida) {
    if (terminado) return;
    cancha.deshabilitar();
    const r = evaluarCaida(caida, cancha.mechas());
    const j = jugadores[turno], st = stats[turno];
    if (r.mecha != null) { cancha.explotar(r.mecha); sonar('mecha'); vibrar([60, 40, 120]); }
    else if (r.enCaja) { sonar('golpe'); vibrar(30); }
    if (estado.ajustes.avisos) cancha.texto(r.mecha != null ? '¡PUM!' : r.enCaja ? '¡TOC!' : '¡FUSH!', '#FFC72C');

    // Reto: +1 si quedó a menos de 30 cm del bocín.
    let extra = 0;
    if (modo === 'reto' && r.enCaja && r.puntos === 0 && r.cm < 30) extra = 1;
    j.puntos += r.puntos + extra;
    if (r.tipo === 'mecha') st.mechas++;
    if (r.tipo === 'embocinada') st.embocinadas++;
    if (r.tipo === 'monona') st.mononas++;
    tirosRonda.push({ jugador: turno, ...r });
    pintarMarcador();

    const grande = { mecha: ['¡MECHA!', '+3', ['#FFC72C', '#D21F1B']], embocinada: ['¡EMBOCINADA!', '+6', ['#FFC72C', '#1C4FA0']], monona: ['¡MOÑONA!', '+9', ['#FFC72C', '#17804A']] }[r.tipo];
    if (grande) {
      await esperar(500);
      sonar('punto');
      await celebrar({ grito: grande[0], puntos: grande[1], colores: grande[2], nota: `${j.nombre === 'Tú' ? 'Tu tejo' : j.nombre} · ${r.cm} cm del bocín` });
    } else {
      const textos = { corto: 'Se quedó corto', fuera: 'Se salió de la caja', greda: `En la greda · ${r.cm} cm del bocín` };
      pista(extra ? `¡Cerquita! +1 · ${r.cm} cm` : textos[r.tipo]);
      if (extra) sonar('punto');
      await esperar(1100);
    }
    siguiente();
  }

  async function siguiente() {
    if (!el.isConnected) return;
    turno++;
    if (turno < jugadores.length) {
      if (modo === 'dos') await pasarCelular(jugadores[turno].nombre);
      return empezarTurno();
    }
    // Fin de la ronda: la mano es para el tejo más cercano, si nadie más anotó.
    if (modo !== 'reto') {
      const anotaron = tirosRonda.some(t => t.puntos > 0);
      const enCaja = tirosRonda.filter(t => t.enCaja).sort((a, b) => a.cm - b.cm);
      if (!anotaron && enCaja.length && (enCaja.length === 1 || enCaja[0].cm !== enCaja[1].cm)) {
        const g = enCaja[0], otro = enCaja[1];
        jugadores[g.jugador].puntos += 1; stats[g.jugador].manos++;
        pintarMarcador(); sonar('punto');
        await celebrar({
          grito: '¡MANO!', puntos: '+1', colores: ['#FFF4DC', '#1C4FA0'], espera: 3200,
          nota: otro ? `${quien(g.jugador, 'Ganaste', 'ganó')} por ${otro.cm - g.cm} cm (${g.cm} cm contra ${otro.cm} cm)` : `${quien(g.jugador, 'Quedaste', 'quedó')} a ${g.cm} cm del bocín`,
        });
      }
    }
    ronda++; turno = 0; tirosRonda = [];
    if (ronda > RONDAS) return terminar();
    cancha.nuevaRonda();
    if (modo === 'dos') await pasarCelular(jugadores[0].nombre);
    empezarTurno();
  }

  function terminar() {
    terminado = true;
    estado.partidas = (estado.partidas || 0) + 1;
    estado.resultado = { modo, lugar, jugadores: jugadores.map(j => ({ nombre: j.nombre, puntos: j.puntos })), stats };
    if (modo === 'reto') estado.marcaReto = jugadores[0].puntos;
    guardar();
    ir('resultado');
  }

  const quien = (i, tu, el3) => jugadores[i].nombre === 'Tú' ? tu : `${jugadores[i].nombre} ${el3}`;

  function celebrar(op) {
    return new Promise(res => el.append(Celebracion({ ...op, alSeguir: res })));
  }
  function pasarCelular(nombre) {
    return new Promise(res => {
      const b = h('button', { type: 'button', class: 'celebracion pasar', 'aria-label': `Pásale el celular a ${nombre}. Toca cuando lo tenga.` },
        h('div', { class: 'tarjeta', style: 'max-width:300px;text-align:center' },
          h('div', { html: icono('vibrar', 48), style: 'display:flex;justify-content:center' }),
          h('h2', { style: 'font:400 26px var(--titulo);margin:8px 0' }, `Pásale el celular a ${nombre}`),
          h('p', { style: 'margin:0;font-weight:800' }, 'Toca cuando lo tenga en la mano')));
      b.addEventListener('click', () => { b.remove(); res(); });
      el.append(b);
      requestAnimationFrame(() => b.focus());
    });
  }

  function pausa() {
    cancha.deshabilitar();
    const contenido = h('div', {},
      h('p', {}, `${modo === 'cpu' ? 'Contra la CPU' : modo === 'dos' ? 'Dos jugadores' : 'Reto de 5 tiros'} · ${lugar}`),
      h('div', { style: 'display:grid;gap:10px' },
        Interruptor({ id: 'p-asistido', titulo: 'Modo asistido', desc: 'Guía completa y menos temblor', valor: estado.ajustes.asistido, ico: 'mira', alCambiar: v => { estado.ajustes.asistido = v; guardar(); } }),
        Deslizador({ id: 'p-sens', titulo: 'Sensibilidad', min: 50, max: 150, paso: 10, valor: estado.ajustes.sensibilidad, unidad: '%', alCambiar: v => { estado.ajustes.sensibilidad = v; guardar(); } })),
      h('div', { class: 'acciones' },
        Boton({ texto: 'SEGUIR', variante: 'principal', ancho: true, alTocar: () => hoja.cerrar('seguir') }),
        Boton({ texto: 'Salir al inicio', variante: 'amarillo', ancho: true, ico: 'inicio', alTocar: () => { hoja.cerrar('salir'); ir('inicio'); } })));
    const hoja = abrirHoja({ titulo: 'Pausa', contenido, alCerrar: m => { if (m !== 'salir' && !jugadores[turno].cpu && !terminado) cancha.habilitar(COLORES[turno]); } });
  }

  function tutorial() {
    const t = h('div', { class: 'tutorial', role: 'dialog', 'aria-modal': 'true', 'aria-label': 'Cómo lanzar' },
      h('div', { class: 'tarjeta' },
        h('div', { class: 'demo', 'aria-hidden': 'true' }, h('div', { class: 'dedo' }), h('div', { class: 'rastro' })),
        h('h2', {}, '¡Jala y suelta!'),
        h('p', {}, 'Pon el dedo abajo, jala hacia abajo para dar fuerza y suelta para lanzar. Si te arrepientes, vuelve al punto de partida y suelta.'),
        Interruptor({ id: 't-asistido', titulo: 'Modo asistido', desc: 'Muestra dónde va a caer', valor: estado.ajustes.asistido, ico: 'mira', alCambiar: v => { estado.ajustes.asistido = v; guardar(); } }),
        h('div', { style: 'height:14px' }),
        Boton({ texto: '¡ENTENDIDO!', variante: 'principal', ancho: true, alTocar: () => { t.remove(); estado.tutorialVisto = true; guardar(); empezarTurno(); } })));
    el.append(t);
    requestAnimationFrame(() => t.querySelector('.boton.principal').focus());
  }

  pintarMarcador();
  if (!estado.tutorialVisto) tutorial(); else setTimeout(empezarTurno, 350);

  return { destruir() { terminado = true; cancha.destruir(); } };
}

const esperar = ms => new Promise(r => setTimeout(r, ms));
