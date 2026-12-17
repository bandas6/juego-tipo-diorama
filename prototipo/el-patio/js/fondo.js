// Cielo de noche sobre las lomas de Siloé: estrellas, cerro con las tres cruces y casitas con luz.
// Devuelve un SVG en texto; se reutiliza en todas las pantallas.

function azar(semilla) {
  let s = semilla >>> 0;
  return () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
}

export function cieloNoche({ alto = 844, ancho = 390, semilla = 7, horizonte = 0.42, cruces = true } = {}) {
  const r = azar(semilla);
  const hy = Math.round(alto * horizonte);
  let estrellas = '';
  for (let i = 0; i < 46; i++) {
    const x = (r() * ancho).toFixed(1), y = (r() * hy * 0.8).toFixed(1), t = (0.6 + r() * 1.3).toFixed(2);
    estrellas += `<circle cx="${x}" cy="${y}" r="${t}" fill="#FFF4DC" opacity="${(0.35 + r() * 0.6).toFixed(2)}"/>`;
  }
  // Lomas: dos capas con casitas iluminadas
  const loma = (base, amp, fase, color) => {
    let d = `M0 ${alto} L0 ${base}`;
    for (let x = 0; x <= ancho + 20; x += 20) {
      const y = base - Math.sin((x / ancho) * Math.PI * 1.3 + fase) * amp - Math.sin(x / 37 + fase) * 6;
      d += ` L${x} ${y.toFixed(1)}`;
    }
    return `<path d="${d} L${ancho} ${alto} Z" fill="${color}"/>`;
  };
  const casitas = (base, amp, fase, n, tono) => {
    let out = '';
    for (let i = 0; i < n; i++) {
      const x = r() * ancho;
      const y = base - Math.sin((x / ancho) * Math.PI * 1.3 + fase) * amp + r() * (alto - base) * 0.5 + 6;
      const w = 6 + r() * 7, h = 4 + r() * 5;
      out += `<rect x="${x.toFixed(1)}" y="${y.toFixed(1)}" width="${w.toFixed(1)}" height="${h.toFixed(1)}" fill="${tono}" rx="1"/>`;
      if (r() > 0.35) out += `<rect x="${(x + w * 0.3).toFixed(1)}" y="${(y + h * 0.3).toFixed(1)}" width="2.6" height="2.4" fill="#FFC86B"/><circle cx="${(x + w * 0.3 + 1.3).toFixed(1)}" cy="${(y + h * 0.3 + 1.2).toFixed(1)}" r="4" fill="#FFC86B" opacity=".18"/>`;
    }
    return out;
  };
  const cy = hy - 70;
  const cruz = (x, y, s) => `<path d="M${x} ${y} v${-14 * s} M${x - 5 * s} ${y - 10 * s} h${10 * s}" stroke="#FFF4DC" stroke-width="${2 * s}" stroke-linecap="round"/>`;
  return `<svg viewBox="0 0 ${ancho} ${alto}" preserveAspectRatio="xMidYMax slice" aria-hidden="true">
<defs><linearGradient id="cielo" x1="0" y1="0" x2="0" y2="1">
<stop offset="0" stop-color="var(--noche, #17142B)"/><stop offset=".55" stop-color="var(--noche2, #231C3D)"/><stop offset="1" stop-color="#6B2F3F"/></linearGradient>
<radialGradient id="luna" cx=".5" cy=".5" r=".5"><stop offset="0" stop-color="#FFF4DC"/><stop offset=".6" stop-color="#FFE7B0"/><stop offset="1" stop-color="#FFE7B0" stop-opacity="0"/></radialGradient></defs>
<rect width="${ancho}" height="${alto}" fill="url(#cielo)"/>
${estrellas}
<circle cx="${ancho * 0.82}" cy="${hy * 0.22}" r="34" fill="url(#luna)" opacity=".5"/><circle cx="${ancho * 0.82}" cy="${hy * 0.22}" r="15" fill="#FFF4DC"/>
${loma(cy + 30, 52, 0.4, '#2A2240')}
${cruces ? `<g opacity=".95">${cruz(ancho * 0.66, cy - 12, 1)}${cruz(ancho * 0.7, cy - 16, 1.2)}${cruz(ancho * 0.74, cy - 12, 1)}</g>` : ''}
${casitas(cy + 30, 52, 0.4, 26, '#3A2E52')}
${loma(hy + 10, 26, 2.1, '#1E1932')}
${casitas(hy + 10, 26, 2.1, 34, '#2C2444')}
</svg>`;
}
