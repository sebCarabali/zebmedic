import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BarraInferior } from './navegacion/barra-inferior';

@Component({
  imports: [RouterOutlet, BarraInferior],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
