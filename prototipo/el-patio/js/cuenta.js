// Cuenta diferida (simulada): se pide solo en el momento de valor (guardar, marcar un lugar)
// y, se responda lo que se responda, la persona vuelve a lo que estaba haciendo.
import { estado, guardar } from './estado.js';
import { h, abrirHoja, Boton, avisar } from './ui.js';

export function pedirCuenta({ titulo = 'Guarda tu cancha', texto = 'Con una cuenta tu patio queda guardado aunque cambies de celular.' } = {}) {
  if (estado.cuenta) return Promise.resolve(true);
  return new Promise(resolver => {
    let respuesta = false;
    const entrar = (como) => () => {
      estado.cuenta = { nombre: 'Jugador de prueba' }; guardar();
      respuesta = true; hoja.cerrar('listo');
      avisar(como === 'crear' ? 'Cuenta de prueba creada' : 'Sesión de prueba iniciada', { simulado: true });
    };
    const contenido = h('div', {},
      h('p', {}, texto),
      h('p', { class: 'sub', style: 'margin-top:-4px' }, 'Es un prototipo: no se crea ninguna cuenta real.'),
      h('div', { class: 'acciones' },
        Boton({ texto: 'CREAR CUENTA', variante: 'principal', ancho: true, alTocar: entrar('crear') }),
        Boton({ texto: 'Ya tengo cuenta', variante: 'amarillo', ancho: true, alTocar: entrar('entrar') }),
        Boton({ texto: 'Ahora no', variante: 'plano', ancho: true, alTocar: () => hoja.cerrar('ahora-no') })));
    contenido.querySelector('.boton.plano').style.color = 'var(--tinta)';
    const hoja = abrirHoja({ titulo, contenido, alCerrar: () => resolver(respuesta) });
  });
}
