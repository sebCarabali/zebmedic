import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { App } from './app';
import { routes } from './app.routes';

/**
 * Pruebas de la barra inferior de cinco destinos (historia 1.11, UX-DR4, UX-DR14).
 */

async function montar(rutaInicial: string) {
  TestBed.configureTestingModule({
    imports: [App],
    providers: [provideRouter(routes)],
  });
  const router = TestBed.inject(Router);
  const fixture = TestBed.createComponent(App);
  fixture.detectChanges();
  await router.navigateByUrl(rutaInicial);
  await fixture.whenStable();
  fixture.detectChanges();
  return { fixture, router, host: fixture.nativeElement as HTMLElement };
}

function enlaces(host: HTMLElement): HTMLAnchorElement[] {
  return Array.from(host.querySelectorAll<HTMLAnchorElement>('nav a'));
}

describe('Barra inferior', () => {
  it('muestra los cinco destinos en el orden Hoy, Medir, Citas, Medicación, Historial', async () => {
    const { host } = await montar('/hoy');
    const textos = enlaces(host).map((a) => a.textContent?.trim());
    expect(textos).toEqual(['Hoy', 'Medir', 'Citas', 'Medicación', 'Historial']);
  });

  it('apunta cada destino a su ruta Angular', async () => {
    const { host } = await montar('/hoy');
    const rutas = enlaces(host).map((a) => a.getAttribute('href'));
    expect(rutas).toEqual(['/hoy', '/medir', '/citas', '/medicacion', '/historial']);
  });

  it('aterriza en Hoy al entrar a la raíz', async () => {
    const { router, host } = await montar('/');
    expect(router.url).toBe('/hoy');
    expect(host.querySelector('main h1')?.textContent).toContain('Hoy');
  });

  it('marca como activo solo el destino de la ruta actual con aria-current', async () => {
    const { host } = await montar('/citas');
    const activos = enlaces(host).filter((a) => a.classList.contains('activo'));
    expect(activos.map((a) => a.textContent?.trim())).toEqual(['Citas']);
    expect(activos[0].getAttribute('aria-current')).toBe('page');
    const otros = enlaces(host).filter((a) => !a.classList.contains('activo'));
    otros.forEach((a) => expect(a.hasAttribute('aria-current')).toBe(false));
  });

  it('cambia el destino activo al navegar', async () => {
    const { host, router, fixture } = await montar('/hoy');
    await router.navigateByUrl('/historial');
    await fixture.whenStable();
    fixture.detectChanges();
    const activo = enlaces(host).find((a) => a.classList.contains('activo'));
    expect(activo?.textContent?.trim()).toBe('Historial');
    expect(host.querySelector('main h1')?.textContent).toContain('Historial');
  });

  it('muestra el título del destino en la pantalla', async () => {
    const { host } = await montar('/medicacion');
    expect(host.querySelector('main h1')?.textContent?.trim()).toBe('Medicación');
  });

  it('declara toques de al menos 44 px y barra de al menos 56 px', () => {
    // jsdom no calcula layout: se verifica la declaración del CSS fuente.
    const css = readFileSync(join(process.cwd(), 'src/app/navegacion/barra-inferior.css'), 'utf8');
    expect(css).toMatch(/\.barra\s*\{[^}]*min-height:\s*56px/);
    expect(css).toMatch(/\.destino\s*\{[^}]*min-height:\s*44px/);
    expect(css).toMatch(/\.destino\s*\{[^}]*min-width:\s*44px/);
  });
});
