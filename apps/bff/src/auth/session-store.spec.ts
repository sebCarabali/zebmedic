import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { SessionStore } from './session-store.js';

describe('SessionStore', () => {
  beforeEach(() => {
    vi.useFakeTimers();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  const token = { accessToken: 'token-de-prueba', userId: 'usuario-de-prueba', expiresIn: 900 };

  it('devuelve un identificador opaco distinto en cada sesión', () => {
    const store = new SessionStore();

    const primero = store.crear(token);
    const segundo = store.crear(token);

    expect(primero).not.toBe(segundo);
    expect(primero).not.toContain('token-de-prueba');
    expect(primero.length).toBeGreaterThanOrEqual(40);
  });

  it('encuentra la sesión mientras el token no caduca', () => {
    const store = new SessionStore();
    const id = store.crear(token);

    vi.advanceTimersByTime(899_000);

    expect(store.buscar(id)?.accessToken).toBe('token-de-prueba');
  });

  it('deja de encontrar la sesión cuando el token caduca', () => {
    const store = new SessionStore();
    const id = store.crear(token);

    vi.advanceTimersByTime(900_000);

    expect(store.buscar(id)).toBeUndefined();
  });
});
