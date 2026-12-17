// Diorama 3D del patio con transformaciones CSS (sin WebGL ni librerías): rinde en gama baja.
// - Cajas: volúmenes con 5 caras (base, cancha, tienda, nevera, banca).
// - Figuras: recortes planos que siempre miran a la cámara (matas, sillas, perro, bombillos).
// El mismo diorama se usa en Inicio, en el editor (vista 3D), en la ficha del mapa y en Retar.
import { FIGURAS, PIEZAS, PATIO, COLORES_TIENDA, huella } from './piezas.js';
import { esc } from './ui.js';

const div = (clase, css = '', html = '') => {
  const d = document.createElement('div');
  d.className = clase; if (css) d.style.cssText = css; if (html) d.innerHTML = html;
  return d;
};

function caja({ x, y, w, d, h, z = 0, arriba, frente, lados, htmlArriba = '', htmlFrente = '', clase = '' }) {
  const c = div('caja ' + clase, `left:${x}px;top:${y}px;width:${w}px;height:${d}px;transform:translateZ(${z}px)`);
  c.append(
    div('cara', `left:0;top:0;width:${w}px;height:${h}px;transform-origin:50% 0;transform:rotateX(90deg);background:${lados}`),
    div('cara', `left:0;top:0;width:${h}px;height:${d}px;transform-origin:0 50%;transform:rotateY(-90deg);background:${lados}`),
    div('cara', `left:${w - h}px;top:0;width:${h}px;height:${d}px;transform-origin:100% 50%;transform:rotateY(90deg);background:${lados}`),
    div('cara', `left:0;top:${d - h}px;width:${w}px;height:${h}px;transform-origin:50% 100%;transform:rotateX(-90deg);background:${frente}`, htmlFrente),
    div('cara', `left:0;top:0;width:${w}px;height:${d}px;transform:translateZ(${h}px);background:${arriba}`, htmlArriba),
  );
  return c;
}

// Recorte que mira a la cámara: anula el giro del mundo.
function figura({ cx, cy, z = 0, w, h, svg, voltear = false }) {
  return div('figura', `left:${cx - w / 2}px;top:${cy - h}px;width:${w}px;height:${h}px;transform:translateZ(${z}px) rotateZ(calc(var(--rz) * -1)) rotateX(calc(var(--rx) * -1))${voltear ? ' scaleX(-1)' : ''}`, svg);
}

// Plano de pie a lo largo del eje x (cuerdas de bombillos y banderines).
function dePie({ x, y, w, h, z = 0, html }) {
  return div('cuerda', `left:${x}px;top:${y - h}px;width:${w}px;height:${h}px;transform:translateZ(${z}px) rotateX(-90deg)`, html);
}

function brillo(cx, cy, r, z = 1) {
  return div('brillo', `left:${cx - r}px;top:${cy - r}px;width:${2 * r}px;height:${2 * r}px;transform:translateZ(${z}px)`);
}

function cuerdaSvg(w, tipo) {
  const n = tipo === 'banderines' ? 9 : 6;
  let cosas = '';
  for (let i = 1; i < n; i++) {
    const t = i / n, x = t * w, y = 8 + Math.sin(t * Math.PI) * 18;
    if (tipo === 'banderines') {
      const col = ['#D21F1B', '#FFC72C', '#1C4FA0', '#17804A'][i % 4];
      cosas += `<path d="M${x - 7} ${y} L${x + 7} ${y} L${x} ${y + 16} Z" fill="${col}" stroke="#141414" stroke-width="1.5" stroke-linejoin="round"/>`;
    } else {
      cosas += `<g class="foco"><circle cx="${x}" cy="${y + 4}" r="11" fill="#FFC86B" opacity=".3"/><circle cx="${x}" cy="${y + 4}" r="4" fill="#FFF0C8" stroke="#141414" stroke-width="1.3"/></g>`;
    }
  }
  return `<svg viewBox="0 0 ${w} 48" preserveAspectRatio="none" aria-hidden="true"><path d="M0 8 Q${w / 2} 44 ${w} 8" stroke="#141414" stroke-width="1.6" fill="none"/>${cosas}</svg>`;
}

function construir(mundo, patio, u, { tejos = [] } = {}) {
  mundo.replaceChildren();
  const W = PATIO.cols * u, D = PATIO.filas * u, E = 0.9 * u;
  mundo.style.width = W + 'px'; mundo.style.height = D + 'px'; mundo.style.setProperty('--u', u + 'px');

  // Base flotante: ladrillo del patio arriba, tierra roja a los lados (la "isla" del diorama).
  const ladrillo = `repeating-linear-gradient(0deg,rgba(0,0,0,.2) 0 1px,transparent 1px ${u / 2}px),repeating-linear-gradient(90deg,rgba(0,0,0,.16) 0 1px,transparent 1px ${u}px),#A65A3A`;
  const tierra = `repeating-linear-gradient(0deg,rgba(0,0,0,.18) 0 2px,transparent 2px ${u / 3}px),linear-gradient(#7A3424,#4A1F15)`;
  mundo.append(caja({ x: 0, y: 0, w: W, d: D, h: E, z: -E, arriba: ladrillo, frente: tierra, lados: tierra }));

  // Cancha: carril de tierra con tablas a los lados.
  const cx0 = PATIO.canchaX * u, cw = (PATIO.cols - PATIO.canchaX) * u;
  mundo.append(caja({ x: cx0, y: 0, w: cw, d: D, h: 0.12 * u, arriba: `radial-gradient(ellipse at 50% 30%,#E3B27E,#C98F5E)`, frente: '#9B6A44', lados: '#9B6A44' }));
  for (const bx of [cx0, cx0 + cw - 0.18 * u]) mundo.append(caja({ x: bx, y: 0, w: 0.18 * u, d: D, h: 0.32 * u, arriba: '#9A6239', frente: '#6B4027', lados: '#5E3820' }));

  // Pared de tablas y caja de arcilla con el bocín y las mechas.
  const tablas = `repeating-linear-gradient(90deg,#8A5632 0 ${u * 0.42}px,#6B4027 ${u * 0.42}px ${u * 0.46}px)`;
  mundo.append(caja({ x: cx0, y: 0, w: cw, d: 0.3 * u, h: 2.6 * u, arriba: '#5E3820', frente: tablas, lados: '#5E3820' }));
  const bw = cw - 0.5 * u, bd = 2.3 * u;
  const mecha = (l, t, r) => `<i style="position:absolute;left:${l}%;top:${t}%;width:${u * 0.36}px;height:${u * 0.3}px;background:#FF8FB8;border:1.5px solid #141414;clip-path:polygon(50% 0,100% 100%,0 100%);transform:translate(-50%,-50%) rotate(${r}deg)"></i>`;
  const tejo = (l, t) => `<i style="position:absolute;left:${l}%;top:${t}%;width:${u * 0.42}px;height:${u * 0.42}px;border-radius:50%;background:radial-gradient(circle at 35% 35%,#D8D8D8,#7C7C7C);border:1.5px solid #141414;transform:translate(-50%,-50%)"></i>`;
  const arcilla = `<div style="position:absolute;inset:${u * 0.18}px;background:radial-gradient(circle at 50% 45%,#D0642F,#A8481F);border:1.5px solid #141414">
    <i style="position:absolute;left:50%;top:48%;width:${u * 0.62}px;height:${u * 0.62}px;border-radius:50%;border:${Math.max(2, u * 0.12)}px solid #D7D2C8;box-shadow:0 0 0 1.5px #141414,inset 0 0 0 1.5px #141414;transform:translate(-50%,-50%)"></i>
    ${mecha(22, 48, -90)}${mecha(78, 48, 90)}${mecha(50, 20, 0)}${mecha(50, 78, 180)}${tejos.map(t => tejo(t[0], t[1])).join('')}</div>`;
  mundo.append(caja({ x: cx0 + 0.25 * u, y: 0.35 * u, w: bw, d: bd, h: 0.6 * u, arriba: '#7A4A2A', frente: '#5E3820', lados: '#4E2E1A', htmlArriba: arcilla }));

  // Cuerdas de bombillos y banderines sobre la cancha, con sus postes.
  for (const [yy, tipo] of [[4.6, 'bombillos'], [7.4, 'banderines'], [10.4, 'bombillos']]) {
    for (const px of [cx0 - 0.1 * u, cx0 + cw - 0.08 * u]) mundo.append(caja({ x: px, y: yy * u - 0.09 * u, w: 0.18 * u, d: 0.18 * u, h: 2.9 * u, arriba: '#5E3820', frente: '#7A4A2A', lados: '#5E3820' }));
    mundo.append(dePie({ x: cx0, y: yy * u, w: cw, h: 1.1 * u, z: 1.8 * u, html: cuerdaSvg(cw, tipo) }));
    if (tipo === 'bombillos') mundo.append(brillo(cx0 + cw / 2, yy * u, 2.4 * u, 0.14 * u));
  }

  // Tienda del barrio: pared de color, ventana iluminada, techo de zinc y el letrero con el nombre.
  const col = COLORES_TIENDA.find(c => c.id === patio.colorTienda) || COLORES_TIENDA[0];
  const t = PATIO.tienda, tw = t.ancho * u - 0.2 * u, td = t.fondo * u - 0.5 * u, th = 2.1 * u;
  const ventana = `<div style="position:absolute;left:12%;top:22%;width:52%;height:52%;background:linear-gradient(#FFE08A,#FFB547);border:2px solid #141414;box-shadow:0 0 ${u}px ${u * 0.3}px rgba(255,190,90,.55)">
    <i style="position:absolute;left:6%;right:6%;top:33%;height:2px;background:#7A4A2A"></i><i style="position:absolute;left:6%;right:6%;top:66%;height:2px;background:#7A4A2A"></i>
    <i style="position:absolute;left:12%;top:12%;width:14%;height:18%;background:#D21F1B;border:1px solid #141414"></i><i style="position:absolute;left:40%;top:12%;width:14%;height:18%;background:#17804A;border:1px solid #141414"></i><i style="position:absolute;left:66%;top:45%;width:14%;height:18%;background:#1C4FA0;border:1px solid #141414"></i></div>
    <div style="position:absolute;right:8%;top:30%;width:20%;height:70%;background:#5E3820;border:2px solid #141414"></div>`;
  const pared = `repeating-linear-gradient(0deg,rgba(0,0,0,.08) 0 1px,transparent 1px ${u / 3}px),${col.base}`;
  mundo.append(caja({ x: t.x * u + 0.1 * u, y: t.y * u + 0.3 * u, w: tw, d: td, h: th, arriba: col.sombra, frente: pared, lados: col.sombra, htmlFrente: ventana }));
  const zinc = `repeating-linear-gradient(90deg,#9AA0A8 0 ${u * 0.2}px,#7D838B ${u * 0.2}px ${u * 0.4}px)`;
  mundo.append(caja({ x: t.x * u - 0.1 * u, y: t.y * u + 0.1 * u, w: tw + 0.4 * u, d: td + 0.7 * u, h: 0.1 * u, z: th, arriba: zinc, frente: '#6B7078', lados: '#6B7078' }));
  // El letrero se achica con nombres largos para que siempre quepa completo.
  const largo = (patio.nombre || 'El Patio').length;
  const fuente = Math.max(5, Math.min(u * 0.46, (tw - 0.3 * u) / (largo * 0.78)));
  mundo.append(dePie({ x: t.x * u + 0.25 * u, y: t.y * u + td + 1.0 * u, w: tw - 0.3 * u, h: 0.62 * u, z: th + 0.1 * u,
    html: `<div class="letrero-3d" style="width:100%;height:100%;font-size:${fuente}px">${esc((patio.nombre || 'El Patio').toUpperCase())}</div>` }));
  mundo.append(brillo(t.x * u + tw / 2, t.y * u + td + 1.2 * u, 2.2 * u));

  // Piezas que pone la persona.
  for (const p of patio.piezas) {
    const d = PIEZAS[p.clase]; if (!d) continue;
    const h = huella(p);
    if (d.tipo === 'caja') {
      mundo.append(caja({ x: p.x * u + 0.1 * u, y: p.y * u + 0.1 * u, w: h.ancho * u - 0.2 * u, d: h.fondo * u - 0.2 * u, h: d.alto * u,
        arriba: d.tapa || d.colores[0], frente: d.colores[1], lados: d.colores[2],
        htmlFrente: p.clase === 'nevera' ? `<i style="position:absolute;left:12%;right:12%;top:10%;bottom:40%;background:rgba(255,255,255,.85);border:1.5px solid #141414"></i>` : '' }));
    } else {
      if (d.luz) mundo.append(brillo((p.x + 0.5) * u, (p.y + 0.5) * u, 2.6 * u));
      mundo.append(figura({ cx: (p.x + h.ancho / 2) * u, cy: (p.y + h.fondo) * u - 0.18 * u, w: d.w * u, h: d.alto * u, svg: FIGURAS[d.figura], voltear: p.rot === 90 || p.rot === 270 }));
    }
  }
}

export function crearDiorama(contenedor, { patio, rz = -34, rx = 57, girable = false, tejos = [], etiqueta = 'Diorama de tu patio' } = {}) {
  const raiz = div('diorama' + (girable ? '' : ' quieto'));
  const mundo = div('mundo');
  raiz.append(mundo);
  raiz.setAttribute('role', 'img');
  raiz.setAttribute('aria-label', etiqueta + (girable ? '. Arrastra o usa las flechas para girarlo.' : ''));
  contenedor.append(raiz);

  let actual = patio, u = 20, giro = { rz, rx }, vel = 0, raf = 0, tocando = false, ultimoToque = 0;
  const pon = () => { raiz.style.setProperty('--rz', giro.rz + 'deg'); raiz.style.setProperty('--rx', giro.rx + 'deg'); };
  const medir = () => {
    const r = contenedor.getBoundingClientRect();
    const nu = Math.max(8, Math.min(r.width / 15.5, r.height / 11.5));
    if (Math.abs(nu - u) > 0.5 || !mundo.childElementCount) { u = nu; construir(mundo, actual, u, { tejos }); }
  };
  pon();
  const ro = new ResizeObserver(medir); ro.observe(contenedor);
  medir();

  const quieto = matchMedia('(prefers-reduced-motion: reduce)');
  const anima = (t) => {
    raf = 0;
    if (!tocando) {
      if (Math.abs(vel) > 0.02) { giro.rz += vel; vel *= 0.93; }
      else if (!quieto.matches && t - ultimoToque > 2500) giro.rz += Math.sin(t / 2600) * 0.04;
      pon();
    }
    if (girable && raiz.isConnected) raf = requestAnimationFrame(anima);
  };
  if (girable) {
    let px = 0, py = 0;
    raiz.tabIndex = 0;
    raiz.addEventListener('pointerdown', e => { tocando = true; vel = 0; px = e.clientX; py = e.clientY; raiz.setPointerCapture(e.pointerId); });
    raiz.addEventListener('pointermove', e => {
      if (!tocando) return;
      const dx = e.clientX - px, dy = e.clientY - py; px = e.clientX; py = e.clientY;
      vel = dx * 0.35; giro.rz += vel; giro.rx = Math.max(38, Math.min(68, giro.rx - dy * 0.15)); pon();
    });
    const suelta = () => { tocando = false; ultimoToque = performance.now(); };
    raiz.addEventListener('pointerup', suelta); raiz.addEventListener('pointercancel', suelta);
    raiz.addEventListener('keydown', e => {
      const m = { ArrowLeft: [-8, 0], ArrowRight: [8, 0], ArrowUp: [0, -4], ArrowDown: [0, 4] }[e.key];
      if (!m) return; e.preventDefault(); giro.rz += m[0]; giro.rx = Math.max(38, Math.min(68, giro.rx + m[1])); pon(); ultimoToque = performance.now();
    });
    raf = requestAnimationFrame(anima);
  }
  return {
    el: raiz,
    actualizar(p, opciones = {}) { actual = p; if (opciones.tejos) tejos = opciones.tejos; construir(mundo, actual, u, { tejos }); },
    girar(nuevo) { Object.assign(giro, nuevo); pon(); },
    destruir() { cancelAnimationFrame(raf); ro.disconnect(); raiz.remove(); },
  };
}
