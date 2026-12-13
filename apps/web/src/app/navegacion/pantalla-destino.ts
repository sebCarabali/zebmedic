import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

/**
 * Placeholder de un destino. Muestra solo su título; el contenido llega con la
 * épica que lo implementa (criterio de la historia 1.11).
 */
@Component({
  selector: 'app-pantalla-destino',
  template: `<h1>{{ titulo }}</h1>`,
  styles: `
    :host {
      display: block;
    }

    h1 {
      margin: 0;
      font-size: var(--font-size-title);
      font-weight: var(--font-weight-title);
      color: var(--color-ink-primary);
    }
  `,
})
export class PantallaDestino {
  protected readonly titulo: string = inject(ActivatedRoute).snapshot.data['titulo'];
}
