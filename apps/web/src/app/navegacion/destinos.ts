import { Destino } from './destino';

/**
 * Fuente única de los cinco destinos (EXPERIENCE.md, Information Architecture).
 * La barra y las rutas se construyen a partir de esta lista.
 */
export const DESTINOS: readonly Destino[] = [
  { ruta: 'hoy', titulo: 'Hoy' },
  { ruta: 'medir', titulo: 'Medir' },
  { ruta: 'citas', titulo: 'Citas' },
  { ruta: 'medicacion', titulo: 'Medicación' },
  { ruta: 'historial', titulo: 'Historial' },
];

/** Destino al que se aterriza al entrar a la app. */
export const DESTINO_INICIAL: string = DESTINOS[0].ruta;
