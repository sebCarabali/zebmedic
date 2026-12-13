import { Routes } from '@angular/router';
import { DESTINO_INICIAL, DESTINOS } from './navegacion/destinos';
import { PantallaDestino } from './navegacion/pantalla-destino';

/**
 * Una ruta por destino de la barra inferior. Entrar a la raíz o a una ruta
 * desconocida lleva a Hoy.
 */
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: DESTINO_INICIAL },
  ...DESTINOS.map((destino) => ({
    path: destino.ruta,
    component: PantallaDestino,
    data: { titulo: destino.titulo },
  })),
  { path: '**', redirectTo: DESTINO_INICIAL },
];
