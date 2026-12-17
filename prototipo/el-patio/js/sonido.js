// Sonidos sintetizados con Web Audio (no hay archivos que descargar) y vibración.
// Respetan los ajustes; si el navegador no los permite, no pasa nada.
import { estado } from './estado.js';

let ctx = null;
const audio = () => {
  if (!estado.ajustes.sonido) return null;
  try { ctx ||= new (window.AudioContext || window.webkitAudioContext)(); if (ctx.state === 'suspended') ctx.resume(); return ctx; } catch { return null; }
};

function ruido(a, dur, desde, hasta, vol) {
  const b = a.createBuffer(1, a.sampleRate * dur, a.sampleRate), d = b.getChannelData(0);
  for (let i = 0; i < d.length; i++) d[i] = (Math.random() * 2 - 1) * (1 - i / d.length);
  const s = a.createBufferSource(); s.buffer = b;
  const f = a.createBiquadFilter(); f.type = 'bandpass'; f.frequency.setValueAtTime(desde, a.currentTime); f.frequency.exponentialRampToValueAtTime(hasta, a.currentTime + dur);
  const g = a.createGain(); g.gain.value = vol;
  s.connect(f).connect(g).connect(a.destination); s.start();
}
function tono(a, frec, dur, vol, tipo = 'sine', fin) {
  const o = a.createOscillator(), g = a.createGain();
  o.type = tipo; o.frequency.setValueAtTime(frec, a.currentTime);
  if (fin) o.frequency.exponentialRampToValueAtTime(fin, a.currentTime + dur);
  g.gain.setValueAtTime(vol, a.currentTime); g.gain.exponentialRampToValueAtTime(0.001, a.currentTime + dur);
  o.connect(g).connect(a.destination); o.start(); o.stop(a.currentTime + dur);
}

export function sonar(que) {
  const a = audio(); if (!a) return;
  if (que === 'lanzar') ruido(a, 0.35, 400, 1800, 0.25);
  if (que === 'golpe') { tono(a, 110, 0.25, 0.6, 'sine', 50); ruido(a, 0.15, 300, 120, 0.3); }
  if (que === 'mecha') { ruido(a, 0.6, 1200, 80, 0.9); tono(a, 70, 0.5, 0.8, 'sine', 30); }
  if (que === 'punto') { tono(a, 660, 0.12, 0.25, 'triangle'); setTimeout(() => tono(a, 990, 0.18, 0.25, 'triangle'), 110); }
  if (que === 'toque') tono(a, 520, 0.05, 0.12, 'triangle');
}

export function vibrar(patron) {
  if (!estado.ajustes.vibracion) return;
  try { navigator.vibrate?.(patron); } catch { /* ignorar */ }
}
