import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { DESTINOS } from './destinos';

/**
 * Barra inferior con los cinco destinos en orden (UX-DR4, UX-DR14). El destino
 * activo lo marca RouterLinkActive: clase visual y aria-current="page" para
 * lectores de pantalla.
 */
@Component({
  selector: 'app-barra-inferior',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './barra-inferior.html',
  styleUrl: './barra-inferior.css',
})
export class BarraInferior {
  protected readonly destinos = DESTINOS;
}
