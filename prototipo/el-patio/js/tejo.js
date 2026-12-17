// La cancha de tejo en un canvas: dibujo en perspectiva, gesto de jalar y soltar, vuelo y caída.
// No decide puntos: avisa dónde cayó el tejo y la pantalla de la partida aplica las reglas.
//
// Coordenadas de la greda (en metros): u = de lado (-0,5 a 0,5), v = hacia el fondo (0 a 1).
// El bocín está en (0; 0,5). Fuera de ese rango el tejo quedó corto, se pasó o salió por un lado.

export const BOCIN = { u: 0, v: 0.5, r: 0.075 };
export const R_TEJO = 0.05;
export const MECHAS = [45, 135, 225, 315].map(a => ({ u: Math.cos(a * Math.PI / 180) * 0.115, v: 0.5 + Math.sin(a * Math.PI / 180) * 0.115 }));

// Reglas sencillas del tejo para el prototipo (ver README): mecha 3, embocinada 6, moñona 9.
export function evaluarCaida({ u, v }, mechasVivas) {
  if (v < 0) return { tipo: 'corto', puntos: 0, enCaja: false };
  if (v > 1 || Math.abs(u) > 0.5) return { tipo: 'fuera', puntos: 0, enCaja: false };
  const d = Math.hypot(u - BOCIN.u, v - BOCIN.v);
  const mecha = mechasVivas.findIndex((vive, i) => vive && Math.hypot(u - MECHAS[i].u, v - MECHAS[i].v) < 0.068);
  const cm = Math.round(d * 100);
  if (d < 0.055 && mecha >= 0) return { tipo: 'monona', puntos: 9, enCaja: true, cm, mecha };
  if (d < 0.055) return { tipo: 'embocinada', puntos: 6, enCaja: true, cm };
  if (mecha >= 0) return { tipo: 'mecha', puntos: 3, enCaja: true, cm, mecha };
  return { tipo: 'greda', puntos: 0, enCaja: true, cm };
}

const azar = s => () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
const gauss = () => { let a = 0; for (let i = 0; i < 6; i++) a += Math.random(); return (a - 3) / 1.2; };
const lerp = (a, b, t) => a + (b - a) * t;
const lim = (x, a, b) => Math.max(a, Math.min(b, x));

export function crearCancha(contenedor, { ajustes, alSoltar, alApuntar, alCancelar, alLanzar }) {
  const lienzo = document.createElement('canvas');
  lienzo.className = 'lienzo-tejo';
  lienzo.setAttribute('role', 'img');
  lienzo.setAttribute('aria-label', 'Cancha de tejo. Pon el dedo abajo, jala hacia abajo para dar fuerza y suelta para lanzar.');
  contenedor.append(lienzo);
  const ctx = lienzo.getContext('2d');

  let W = 0, H = 0, dpr = 1, f = 900, hy = 200, cx = 0;
  const camH = 1.6; // a la altura de los ojos de quien lanza
  const manchas = (() => { const r = azar(11); return Array.from({ length: 26 }, () => ({ u: r() - 0.5, v: r(), s: 0.02 + r() * 0.05, o: 0.08 + r() * 0.12 })); })();

  const P = (x, y, z) => ({ x: cx + f * x / z, y: hy + f * (camH - y) / z, k: f / z });
  const greda = (u, v, alto = 0) => P(u, 0.12 + 0.43 * v + alto, 3.55 + 0.9 * v - alto * 0.3);

  function medir() {
    const r = contenedor.getBoundingClientRect();
    dpr = Math.min(2, devicePixelRatio || 1);
    W = r.width; H = r.height;
    lienzo.width = Math.round(W * dpr); lienzo.height = Math.round(H * dpr);
    lienzo.style.width = W + 'px'; lienzo.style.height = H + 'px';
    cx = W / 2;
    f = Math.min(W * 2.0, H * 0.95);
    hy = H * 0.12;
  }
  const ro = new ResizeObserver(medir); ro.observe(contenedor); medir();

  // ---------- Estado del dibujo ----------
  const tejos = [];           // en la greda: {u, v, color, nuevo}
  let mechasVivas = [true, true, true, true];
  let vuelo = null;           // tejo en el aire
  let particulas = [];
  let temblor = 0;
  let textoFlotante = null;   // {texto, t}
  let colorTurno = '#D21F1B';
  let habilitado = false;
  let apunte = null;          // gesto en curso
  let ultimo = 0, raf = 0;

  // ---------- Gesto: jalar y soltar ----------
  const fuerzaMax = () => H * 0.3 * (100 / (ajustes.sensibilidad || 100));
  function lectura(a, t) {
    const dx = a.x - a.x0, dy = a.y - a.y0;
    const p = lim(dy / fuerzaMax(), 0, 1);
    // Pulso: si la persona se queda apuntando más de 1,2 s, la mano empieza a temblar.
    const quieto = (t - a.t0) / 1000;
    const amp = quieto > 1.2 ? Math.min(0.16, (quieto - 1.2) * (ajustes.asistido ? 0.03 : 0.07)) : 0;
    const pulso = Math.sin(t / 140) * amp;
    const u = lim(-dx / (W * 0.8), -0.9, 0.9) + pulso;
    const v = 0.5 + (p - 0.72) * 2.6;
    return { p, u, v, amp, cerca: Math.hypot(dx, dy) < 24 };
  }
  lienzo.addEventListener('pointerdown', e => {
    if (!habilitado || vuelo) return;
    const r = lienzo.getBoundingClientRect();
    apunte = { x0: e.clientX - r.left, y0: e.clientY - r.top, x: e.clientX - r.left, y: e.clientY - r.top, t0: performance.now(), lejos: false, id: e.pointerId };
    lienzo.setPointerCapture(e.pointerId);
    alApuntar?.(true);
  });
  lienzo.addEventListener('pointermove', e => {
    if (!apunte || e.pointerId !== apunte.id) return;
    const r = lienzo.getBoundingClientRect();
    apunte.x = e.clientX - r.left; apunte.y = e.clientY - r.top;
    if (Math.hypot(apunte.x - apunte.x0, apunte.y - apunte.y0) > 44) apunte.lejos = true;
  });
  const soltar = (e, cancelado = false) => {
    if (!apunte || (e && e.pointerId !== apunte.id)) return;
    const l = lectura(apunte, performance.now());
    const a = apunte; apunte = null;
    alApuntar?.(false);
    if (cancelado || l.cerca || l.p < 0.08) { alCancelar?.(a.lejos ? 'cancelado' : 'toque'); return; }
    alLanzar?.();
    const ruido = ajustes.asistido ? 0.022 : 0.045;
    lanzar({ u: l.u + gauss() * ruido, v: l.v + gauss() * ruido * 1.2 }, colorTurno).then(c => alSoltar?.(c));
  };
  lienzo.addEventListener('pointerup', e => soltar(e));
  lienzo.addEventListener('pointercancel', e => soltar(e, true));

  // Teclado (sin ratón): flechas para apuntar y fuerza, Espacio o Enter para lanzar.
  let tecla = null;
  lienzo.tabIndex = 0;
  lienzo.addEventListener('keydown', e => {
    if (!habilitado || vuelo) return;
    if (!tecla && ['ArrowDown', 'ArrowUp', 'ArrowLeft', 'ArrowRight'].includes(e.key)) {
      tecla = true;
      apunte = { x0: W / 2, y0: H * 0.7, x: W / 2, y: H * 0.7, t0: performance.now() + 1e9, lejos: true, id: 'teclado' };
      alApuntar?.(true);
    }
    if (!apunte) return;
    const paso = 6;
    if (e.key === 'ArrowDown') apunte.y += paso;
    else if (e.key === 'ArrowUp') apunte.y -= paso;
    else if (e.key === 'ArrowLeft') apunte.x += paso;
    else if (e.key === 'ArrowRight') apunte.x -= paso;
    else if (e.key === ' ' || e.key === 'Enter') { tecla = null; soltar({ pointerId: 'teclado' }); }
    else if (e.key === 'Escape') { tecla = null; soltar({ pointerId: 'teclado' }, true); }
    else return;
    e.preventDefault();
  });

  // ---------- Vuelo ----------
  function puntoFinal({ u, v }) {
    if (v < 0) return { x: u, y: 0, z: 3.55 + v * 1.4, suelo: true };
    if (v > 1) return { x: u, y: 0.56, z: 4.47, atras: true };
    return { x: u, y: 0.12 + 0.43 * v, z: 3.55 + 0.9 * v };
  }
  function lanzar(caida, color) {
    return new Promise(resolver => {
      const fin = puntoFinal(caida);
      const cercaBocin = Math.hypot(caida.u, caida.v - 0.5) < 0.16;
      vuelo = { ini: { x: 0, y: 0.3, z: 1.67 }, fin, t: 0, dur: 1.05, cercaBocin, color, caida, resolver };
    });
  }
  function aterrizar() {
    const { caida, color, fin, resolver } = vuelo;
    vuelo = null;
    const enCaja = !fin.suelo && !fin.atras;
    if (enCaja) tejos.push({ u: caida.u, v: caida.v, color });
    const s = P(fin.x, fin.y, fin.z);
    polvo(s.x, s.y, enCaja ? '#C77A4E' : '#8A6A50', 16);
    temblor = enCaja ? 5 : 2;
    resolver({ ...caida });
  }
  function polvo(x, y, color, n) {
    for (let i = 0; i < n; i++) particulas.push({ x, y, vx: (Math.random() - 0.5) * 140, vy: -Math.random() * 120, vida: 0.6 + Math.random() * 0.4, t: 0, color, r: 2 + Math.random() * 3 });
  }

  // ---------- Dibujo ----------
  const camino = (pts) => { ctx.beginPath(); pts.forEach((p, i) => i ? ctx.lineTo(p.x, p.y) : ctx.moveTo(p.x, p.y)); ctx.closePath(); };
  const circuloGreda = (u, v, r, alto = 0) => Array.from({ length: 24 }, (_, i) => { const a = i / 24 * Math.PI * 2; return greda(u + Math.cos(a) * r, v + Math.sin(a) * r, alto); });

  function dibujar(t) {
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, W, H);
    if (temblor > 0.2) { ctx.translate((Math.random() - 0.5) * temblor, (Math.random() - 0.5) * temblor); }
    ctx.lineJoin = 'round'; ctx.lineCap = 'round';
    const K = '#141414';

    // Pared del fondo (tablas) y luz cálida de los bombillos
    const pa = P(-2.4, 0.8, 4.75), pb = P(2.4, 0.8, 4.75), pc = P(2.4, 0, 4.75), pd = P(-2.4, 0, 4.75);
    ctx.fillStyle = '#4A2E1E'; camino([pa, pb, pc, pd]); ctx.fill();
    ctx.strokeStyle = 'rgba(0,0,0,.35)'; ctx.lineWidth = 1.5;
    for (let x = -2.4; x < 2.4; x += 0.3) { const a = P(x, 0.8, 4.75), b = P(x, 0, 4.75); ctx.beginPath(); ctx.moveTo(a.x, a.y); ctx.lineTo(b.x, b.y); ctx.stroke(); }
    ctx.strokeStyle = K; ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(pa.x, pa.y); ctx.lineTo(pb.x, pb.y); ctx.stroke();

    // Suelo: tierra apisonada con tablas a los lados
    const s1 = P(-1.5, 0, 1.2), s2 = P(1.5, 0, 1.2), s3 = P(2.4, 0, 4.75), s4 = P(-2.4, 0, 4.75);
    const gs = ctx.createLinearGradient(0, s4.y, 0, H);
    gs.addColorStop(0, '#5A3D2A'); gs.addColorStop(1, '#2A1C15');
    ctx.fillStyle = gs; camino([s1, s2, s3, s4]); ctx.fill();
    const c1 = P(-0.62, 0, 1.2), c2 = P(0.62, 0, 1.2), c3 = P(0.62, 0, 3.5), c4 = P(-0.62, 0, 3.5);
    const gc = ctx.createLinearGradient(0, c4.y, 0, H);
    gc.addColorStop(0, '#9A6A45'); gc.addColorStop(1, '#4E3424');
    ctx.fillStyle = gc; camino([c1, c2, c3, c4]); ctx.fill();
    ctx.strokeStyle = 'rgba(20,20,20,.5)'; ctx.lineWidth = 2;
    for (const x of [-0.62, 0.62]) { const a = P(x, 0, 1.2), b = P(x, 0, 3.5); ctx.beginPath(); ctx.moveTo(a.x, a.y); ctx.lineTo(b.x, b.y); ctx.stroke(); }
    // Línea de lanzamiento
    const l1 = P(-0.62, 0, 1.75), l2 = P(0.62, 0, 1.75);
    ctx.strokeStyle = 'rgba(255,244,220,.55)'; ctx.lineWidth = 3; ctx.setLineDash([10, 8]);
    ctx.beginPath(); ctx.moveTo(l1.x, l1.y); ctx.lineTo(l2.x, l2.y); ctx.stroke(); ctx.setLineDash([]);

    // Charco de luz cálida sobre la caja
    const cb = greda(0, 0.5);
    const luz = ctx.createRadialGradient(cb.x, cb.y - 10, 4, cb.x, cb.y, W * 0.75);
    luz.addColorStop(0, 'rgba(255,200,107,.42)'); luz.addColorStop(0.45, 'rgba(255,170,70,.12)'); luz.addColorStop(1, 'rgba(255,170,70,0)');
    ctx.fillStyle = luz; ctx.fillRect(0, 0, W, H);

    // Caja de madera inclinada con la greda
    const g00 = greda(-0.5, 0), g10 = greda(0.5, 0), g11 = greda(0.5, 1), g01 = greda(-0.5, 1);
    const marco = 0.09;
    const m00 = greda(-0.5 - marco, -0.06), m10 = greda(0.5 + marco, -0.06), m11 = greda(0.5 + marco, 1.05), m01 = greda(-0.5 - marco, 1.05);
    const piso = (x, z) => P(x, 0, z);
    // costados
    ctx.fillStyle = '#6B3F22'; ctx.strokeStyle = K; ctx.lineWidth = 2.5;
    camino([m00, m01, piso(-0.5 - marco, 4.47), piso(-0.5 - marco, 3.5)]); ctx.fill(); ctx.stroke();
    camino([m10, m11, piso(0.5 + marco, 4.47), piso(0.5 + marco, 3.5)]); ctx.fill(); ctx.stroke();
    // frente
    ctx.fillStyle = '#8A5330'; camino([m00, m10, piso(0.5 + marco, 3.5), piso(-0.5 - marco, 3.5)]); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#7A4A2A'; camino([m00, m10, m11, m01]); ctx.fill(); ctx.stroke();
    // greda
    const gg = ctx.createLinearGradient(0, g01.y, 0, g00.y);
    gg.addColorStop(0, '#8C4426'); gg.addColorStop(0.5, '#B35B33'); gg.addColorStop(1, '#9A4C2B');
    ctx.fillStyle = gg; camino([g00, g10, g11, g01]); ctx.fill(); ctx.stroke();
    for (const m of manchas) { ctx.fillStyle = `rgba(60,24,10,${m.o})`; camino(circuloGreda(m.u * 0.9, m.v, m.s)); ctx.fill(); }

    // Bocín (aro de metal) y mechas
    ctx.fillStyle = '#2A1A12'; camino(circuloGreda(0, 0.5, BOCIN.r)); ctx.fill();
    ctx.strokeStyle = '#C9CCD4'; ctx.lineWidth = Math.max(2, cb.k * 0.018); camino(circuloGreda(0, 0.5, BOCIN.r, 0.005)); ctx.stroke();
    ctx.strokeStyle = K; ctx.lineWidth = 1.2; camino(circuloGreda(0, 0.5, BOCIN.r + 0.012, 0.005)); ctx.stroke();
    MECHAS.forEach((m, i) => {
      if (!mechasVivas[i]) { ctx.fillStyle = 'rgba(20,20,20,.55)'; camino(circuloGreda(m.u, m.v, 0.03)); ctx.fill(); return; }
      const a = greda(m.u, m.v - 0.035, 0.01), b = greda(m.u + 0.035, m.v, 0.03), c = greda(m.u, m.v + 0.035, 0.01), d = greda(m.u - 0.035, m.v, 0.03);
      ctx.fillStyle = '#F7F3EA'; ctx.strokeStyle = K; ctx.lineWidth = 1.5; camino([a, b, c, d]); ctx.fill(); ctx.stroke();
      ctx.fillStyle = '#E8578A'; camino([a, b, greda(m.u, m.v, 0.03)]); ctx.fill();
    });

    // Tejos que ya cayeron
    for (const tj of tejos) dibujarTejoEnGreda(tj);

    // Marcador de caída (solo con modo asistido) y guía
    if (apunte) dibujarGuia(t);

    // Tejo en el aire
    if (vuelo) {
      const { ini, fin } = vuelo; const q = vuelo.t;
      const x = lerp(ini.x, fin.x, q), z = lerp(ini.z, fin.z, q);
      const y = lerp(ini.y, fin.y, q) + 1.0 * 4 * q * (1 - q);
      const sombra = P(x, fin.suelo ? 0 : (z > 3.55 ? 0.12 + 0.43 * lim((z - 3.55) / 0.9, 0, 1) : 0), z);
      ctx.fillStyle = 'rgba(0,0,0,.35)'; ctx.beginPath(); ctx.ellipse(sombra.x, sombra.y, sombra.k * 0.055, sombra.k * 0.02, 0, 0, Math.PI * 2); ctx.fill();
      const p = P(x, y, z);
      dibujarDisco(p.x, p.y, Math.max(5, p.k * 0.06), vuelo.color, 0.35 + 0.3 * Math.abs(Math.sin(q * 9)));
    }

    // Tejo en la mano
    if (habilitado && !vuelo) dibujarMano(t);

    // Partículas
    for (const pt of particulas) {
      ctx.globalAlpha = Math.max(0, 1 - pt.t / pt.vida);
      ctx.fillStyle = pt.color; ctx.beginPath(); ctx.arc(pt.x, pt.y, pt.r, 0, Math.PI * 2); ctx.fill();
      if (pt.borde) { ctx.strokeStyle = K; ctx.lineWidth = 1.5; ctx.stroke(); }
    }
    ctx.globalAlpha = 1;

    // Cuerda de bombillos sobre la caja (lo último: queda adelante)
    dibujarBombillos(t);

    if (textoFlotante) {
      const e = (t - textoFlotante.t) / 1000;
      if (e > 1.6) textoFlotante = null;
      else {
        ctx.save(); ctx.globalAlpha = Math.min(1, 2.2 - e * 1.3);
        ctx.font = `400 ${Math.round(W * 0.075)}px Bungee, Impact, sans-serif`; ctx.textAlign = 'center';
        ctx.lineWidth = 6; ctx.strokeStyle = K; ctx.fillStyle = textoFlotante.color || '#FFF4DC';
        const y = cb.y - 40 - e * 26;
        ctx.strokeText(textoFlotante.texto, cx, y); ctx.fillText(textoFlotante.texto, cx, y);
        ctx.restore();
      }
    }
  }

  function dibujarDisco(x, y, r, color, aplastado = 0.42) {
    const K = '#141414';
    ctx.fillStyle = '#26262E'; ctx.strokeStyle = K; ctx.lineWidth = Math.max(1.5, r * 0.12);
    ctx.beginPath(); ctx.ellipse(x, y + r * 0.18, r, r * aplastado, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    const g = ctx.createRadialGradient(x - r * 0.3, y - r * 0.15, 1, x, y, r);
    g.addColorStop(0, '#9A9CA6'); g.addColorStop(1, '#4A4B55');
    ctx.fillStyle = g; ctx.beginPath(); ctx.ellipse(x, y, r, r * aplastado, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.strokeStyle = color; ctx.lineWidth = Math.max(2, r * 0.2);
    ctx.beginPath(); ctx.ellipse(x, y, r * 0.62, r * aplastado * 0.62, 0, 0, Math.PI * 2); ctx.stroke();
  }
  function dibujarTejoEnGreda(tj) {
    const K = '#141414';
    const borde = circuloGreda(tj.u, tj.v, R_TEJO, 0.012);
    ctx.fillStyle = 'rgba(40,14,4,.55)'; camino(circuloGreda(tj.u, tj.v - 0.01, R_TEJO * 1.25)); ctx.fill();
    ctx.fillStyle = '#5A5B66'; ctx.strokeStyle = K; ctx.lineWidth = 2; camino(borde); ctx.fill(); ctx.stroke();
    ctx.strokeStyle = tj.color; ctx.lineWidth = 3; camino(circuloGreda(tj.u, tj.v, R_TEJO * 0.6, 0.013)); ctx.stroke();
  }
  function dibujarMano(t) {
    let x = cx, y = H * 0.84;
    const r = Math.min(40, W * 0.1);
    if (apunte) { const l = lectura(apunte, t); x = cx + (apunte.x - apunte.x0) * 0.35; y = H * 0.84 + l.p * H * 0.06; }
    else {
      // Invitación: el tejo sube y baja un poquito y una flecha dice hacia dónde jalar.
      y += Math.sin(t / 380) * 3;
      ctx.save(); ctx.globalAlpha = 0.85; ctx.strokeStyle = '#FFF4DC'; ctx.lineWidth = 4;
      const fy = y + r + 14 + (t / 18 % 16);
      ctx.beginPath(); ctx.moveTo(cx, y + r + 10); ctx.lineTo(cx, fy + 8); ctx.moveTo(cx - 9, fy); ctx.lineTo(cx, fy + 9); ctx.lineTo(cx + 9, fy); ctx.stroke();
      ctx.restore();
    }
    dibujarDisco(x, y, r, colorTurno, 0.5);
  }
  function dibujarGuia(t) {
    const l = lectura(apunte, t);
    const fin = puntoFinal(l);
    if (l.cerca && apunte.lejos) { etiquetaCanvas('Suelta aquí para cancelar', cx, H * 0.66); return; }
    const largo = ajustes.asistido ? 1 : 0.38;
    // Puntos de la trayectoria: solo el comienzo, salvo en modo asistido.
    ctx.fillStyle = '#FFF4DC'; ctx.strokeStyle = '#141414'; ctx.lineWidth = 1.5;
    const n = 22;
    for (let i = 1; i <= n * largo; i++) {
      const q = i / n;
      const x = lerp(0, fin.x, q), z = lerp(1.67, fin.z, q), y = lerp(0.3, fin.y, q) + 1.0 * 4 * q * (1 - q);
      const p = P(x, y, z);
      ctx.globalAlpha = ajustes.asistido ? 0.9 : 1 - q / largo * 0.7;
      ctx.beginPath(); ctx.arc(p.x, p.y, Math.max(2.5, p.k * 0.014), 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    }
    ctx.globalAlpha = 1;
    if (ajustes.asistido && l.v >= 0 && l.v <= 1 && Math.abs(l.u) <= 0.5) {
      ctx.strokeStyle = '#FFC72C'; ctx.lineWidth = 3; camino(circuloGreda(l.u, l.v, 0.06, 0.01)); ctx.stroke();
    }
    // Barra de fuerza con la zona buena
    const bx = W - 34, by = H * 0.4, bh = H * 0.34, bw = 18;
    const zona = [0.66, 0.79];
    ctx.fillStyle = 'rgba(20,20,20,.6)'; ctx.strokeStyle = '#141414'; ctx.lineWidth = 3;
    ctx.beginPath(); ctx.roundRect(bx, by, bw, bh, 8); ctx.fill(); ctx.stroke();
    ctx.fillStyle = 'rgba(23,128,74,.85)'; ctx.fillRect(bx + 2, by + bh * (1 - zona[1]), bw - 4, bh * (zona[1] - zona[0]));
    const enZona = l.p >= zona[0] && l.p <= zona[1];
    ctx.fillStyle = enZona ? '#FFC72C' : '#FFF4DC';
    ctx.beginPath(); ctx.roundRect(bx + 3, by + bh * (1 - l.p), bw - 6, bh * l.p - 3, 5); ctx.fill();
    ctx.font = '900 16px Nunito, sans-serif'; ctx.textAlign = 'right'; ctx.fillStyle = '#FFF4DC'; ctx.strokeStyle = '#141414'; ctx.lineWidth = 4;
    const txt = Math.round(l.p * 100) + '%';
    ctx.strokeText(txt, bx + bw, by - 10); ctx.fillText(txt, bx + bw, by - 10);
    ctx.textAlign = 'center';
    if (l.amp > 0.03) etiquetaCanvas('¡El pulso tiembla! Suelta ya', cx, H * 0.66);
    // Marca del origen del gesto
    ctx.strokeStyle = 'rgba(255,244,220,.6)'; ctx.lineWidth = 2; ctx.setLineDash([4, 5]);
    ctx.beginPath(); ctx.arc(apunte.x0, apunte.y0, 24, 0, Math.PI * 2); ctx.stroke(); ctx.setLineDash([]);
  }
  function etiquetaCanvas(texto, x, y) {
    ctx.font = '900 16px Nunito, sans-serif';
    const w = ctx.measureText(texto).width + 24;
    ctx.fillStyle = '#FFF4DC'; ctx.strokeStyle = '#141414'; ctx.lineWidth = 3;
    ctx.beginPath(); ctx.roundRect(x - w / 2, y - 18, w, 34, 10); ctx.fill(); ctx.stroke();
    ctx.fillStyle = '#141414'; ctx.fillText(texto, x, y + 5);
  }
  function dibujarBombillos(t) {
    const a = P(-1.7, 1.55, 4.3), b = P(1.7, 1.55, 4.3);
    const K = '#141414';
    ctx.strokeStyle = K; ctx.lineWidth = 2;
    const pto = q => ({ x: lerp(a.x, b.x, q), y: lerp(a.y, b.y, q) + Math.sin(q * Math.PI) * H * 0.05 });
    ctx.beginPath(); for (let i = 0; i <= 20; i++) { const p = pto(i / 20); i ? ctx.lineTo(p.x, p.y) : ctx.moveTo(p.x, p.y); } ctx.stroke();
    for (let i = 1; i < 9; i++) {
      const p = pto(i / 9);
      const titila = 0.85 + 0.15 * Math.sin(t / 300 + i * 1.7);
      const g = ctx.createRadialGradient(p.x, p.y + 6, 1, p.x, p.y + 6, 26);
      g.addColorStop(0, `rgba(255,214,140,${0.55 * titila})`); g.addColorStop(1, 'rgba(255,200,107,0)');
      ctx.fillStyle = g; ctx.beginPath(); ctx.arc(p.x, p.y + 6, 26, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#FFE6A8'; ctx.strokeStyle = K; ctx.lineWidth = 1.5;
      ctx.beginPath(); ctx.arc(p.x, p.y + 7, 5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    }
    // Banderines de colores de chiva bajo la cuerda
    const col = ['#D21F1B', '#FFC72C', '#1C4FA0', '#17804A'];
    for (let i = 0; i < 12; i++) {
      const p = pto((i + 0.5) / 12), p2 = pto((i + 1) / 12);
      ctx.fillStyle = col[i % 4]; ctx.strokeStyle = K; ctx.lineWidth = 1.2;
      ctx.beginPath(); ctx.moveTo(p.x - 6, p.y + 18); ctx.lineTo(p2.x - 6, p2.y + 18); ctx.lineTo((p.x + p2.x) / 2 - 6, (p.y + p2.y) / 2 + 30); ctx.closePath(); ctx.fill(); ctx.stroke();
    }
  }

  // ---------- Bucle (a unos 30 cuadros por segundo para cuidar la batería) ----------
  function paso(t) {
    raf = requestAnimationFrame(paso);
    if (t - ultimo < 30) return;
    const dt = Math.min(0.05, (t - ultimo) / 1000); ultimo = t;
    if (vuelo) {
      const lento = vuelo.cercaBocin && vuelo.t > 0.72 ? 0.35 : 1; // cámara lenta al llegar al bocín
      vuelo.t = Math.min(1, vuelo.t + dt / vuelo.dur * lento);
      if (vuelo.t >= 1) aterrizar();
    }
    particulas = particulas.filter(p => (p.t += dt) < p.vida);
    for (const p of particulas) { p.x += p.vx * dt; p.y += p.vy * dt; p.vy += 260 * dt; }
    temblor *= 0.86;
    dibujar(t);
  }
  raf = requestAnimationFrame(paso);

  return {
    lienzo,
    habilitar(color) { colorTurno = color; habilitado = true; },
    deshabilitar() { habilitado = false; apunte = null; },
    lanzar,
    tejos: () => tejos,
    mechas: () => mechasVivas,
    explotar(i) {
      mechasVivas[i] = false;
      const m = MECHAS[i], s = greda(m.u, m.v, 0.03);
      for (let k = 0; k < 34; k++) {
        const a = Math.random() * Math.PI * 2, v = 120 + Math.random() * 260;
        particulas.push({ x: s.x, y: s.y, vx: Math.cos(a) * v, vy: Math.sin(a) * v - 120, vida: 0.5 + Math.random() * 0.5, t: 0, color: ['#FFC72C', '#FF7A1A', '#FFF4DC', '#D21F1B'][k % 4], r: 2 + Math.random() * 4, borde: k % 3 === 0 });
      }
      temblor = 16;
    },
    texto(texto, color) { textoFlotante = { texto, color, t: performance.now() }; },
    nuevaRonda() { tejos.length = 0; mechasVivas = [true, true, true, true]; },
    destruir() { cancelAnimationFrame(raf); ro.disconnect(); lienzo.remove(); },
  };
}
