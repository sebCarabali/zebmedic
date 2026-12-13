import { INestApplication } from '@nestjs/common';
import { Test, TestingModule } from '@nestjs/testing';
import request from 'supertest';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { App } from 'supertest/types.js';
import { AuthModule } from './auth.module.js';
import { SessionStore } from './session-store.js';

const TOKEN_DE_PRUEBA = 'eyJhbGciOiJSUzI1NiJ9.token-de-prueba.firma';
const USER_ID = '0190a5c2-7d1e-7b3a-9f00-1c2d3e4f5a6b';
const EMAIL = 'persona@ejemplo.test';
const CONTRASENA = 'clave-de-ejemplo-1';

function respuestaApi(status: number, cuerpo: unknown, cabeceras: Record<string, string> = {}): Response {
  return new Response(JSON.stringify(cuerpo), {
    status,
    headers: { 'Content-Type': 'application/json', ...cabeceras },
  });
}

const AUTENTICADA = {
  accessToken: TOKEN_DE_PRUEBA,
  tokenType: 'Bearer',
  expiresIn: 900,
  userId: USER_ID,
};

describe('AuthController (historia 1.6)', () => {
  let app: INestApplication<App>;
  let fetchSimulado: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    fetchSimulado = vi.fn();
    vi.stubGlobal('fetch', fetchSimulado);

    const modulo: TestingModule = await Test.createTestingModule({ imports: [AuthModule] }).compile();
    app = modulo.createNestApplication();
    await app.init();
  });

  afterEach(async () => {
    vi.unstubAllGlobals();
    await app?.close();
  });

  function cookieDeSesion(respuesta: request.Response): string | undefined {
    const cabeceras = respuesta.headers['set-cookie'] as unknown as string[] | undefined;
    return cabeceras?.find((c) => c.startsWith('zm_sesion='));
  }

  function valorDeCookie(cookie: string): string {
    return /zm_sesion=([^;]+)/.exec(cookie)![1];
  }

  describe('POST /auth/register', () => {
    it('crea la cuenta y deja la sesión iniciada con la cookie segura', async () => {
      fetchSimulado.mockResolvedValue(respuestaApi(201, AUTENTICADA));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/register')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.status).toBe(201);
      expect(respuesta.body).toEqual({ authenticated: true, userId: USER_ID });

      const cookie = cookieDeSesion(respuesta);
      expect(cookie).toBeDefined();
      expect(cookie).toContain('HttpOnly');
      expect(cookie).toContain('Secure');
      expect(cookie).toContain('SameSite=Strict');
      expect(cookie).toContain('Path=/');
    });

    it('guarda el token solo en el servidor: ni la cookie ni el cuerpo lo contienen', async () => {
      fetchSimulado.mockResolvedValue(respuestaApi(201, AUTENTICADA));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/register')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(cookieDeSesion(respuesta)).not.toContain(TOKEN_DE_PRUEBA);
      expect(JSON.stringify(respuesta.body)).not.toContain(TOKEN_DE_PRUEBA);

      const sesion = app.get(SessionStore).buscar(valorDeCookie(cookieDeSesion(respuesta)!));
      expect(sesion?.accessToken).toBe(TOKEN_DE_PRUEBA);
      expect(sesion?.userId).toBe(USER_ID);
    });

    it('envía el email y la contraseña a la API de registro', async () => {
      fetchSimulado.mockResolvedValue(respuestaApi(201, AUTENTICADA));

      await request(app.getHttpServer()).post('/auth/register').send({ email: EMAIL, contrasena: CONTRASENA });

      const [url, init] = fetchSimulado.mock.calls[0] as [string, RequestInit];
      expect(url).toMatch(/\/auth\/register$/);
      expect(JSON.parse(init.body as string)).toEqual({ email: EMAIL, contrasena: CONTRASENA });
    });

    it('pasa el mensaje de la API cuando el email ya está registrado, sin cookie', async () => {
      const mensaje = 'Ya existe una cuenta con este email. Inicia sesión para continuar.';
      fetchSimulado.mockResolvedValue(respuestaApi(409, { type: 'x', status: 409, detail: mensaje }));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/register')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.status).toBe(409);
      expect(respuesta.body.message).toBe(mensaje);
      expect(cookieDeSesion(respuesta)).toBeUndefined();
    });

    it('pasa el requisito de contraseña de la API sin crear sesión', async () => {
      const mensaje = 'La contraseña debe tener al menos 10 caracteres.';
      fetchSimulado.mockResolvedValue(respuestaApi(400, { status: 400, detail: mensaje }));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/register')
        .send({ email: EMAIL, contrasena: 'corta-9-car' });

      expect(respuesta.status).toBe(400);
      expect(respuesta.body.message).toBe(mensaje);
      expect(cookieDeSesion(respuesta)).toBeUndefined();
    });

    it('rechaza el cuerpo sin email o sin contraseña antes de llamar a la API', async () => {
      const respuesta = await request(app.getHttpServer()).post('/auth/register').send({ email: EMAIL });

      expect(respuesta.status).toBe(400);
      expect(fetchSimulado).not.toHaveBeenCalled();
    });

    it('responde 503 si la API no contesta', async () => {
      fetchSimulado.mockRejectedValue(new TypeError('fetch failed'));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/register')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.status).toBe(503);
      expect(cookieDeSesion(respuesta)).toBeUndefined();
    });
  });

  describe('POST /auth/login', () => {
    it('con credenciales correctas emite la misma cookie segura que el registro', async () => {
      fetchSimulado.mockResolvedValue(respuestaApi(200, AUTENTICADA));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/login')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.status).toBe(200);
      expect(respuesta.body).toEqual({ authenticated: true, userId: USER_ID });

      const cookie = cookieDeSesion(respuesta);
      expect(cookie).toContain('HttpOnly');
      expect(cookie).toContain('Secure');
      expect(cookie).toContain('SameSite=Strict');
      expect(app.get(SessionStore).buscar(valorDeCookie(cookie!))?.accessToken).toBe(TOKEN_DE_PRUEBA);
    });

    it('con credenciales incorrectas responde con el mensaje genérico de la API y sin cookie', async () => {
      fetchSimulado.mockResolvedValue(
        respuestaApi(401, { status: 401, detail: 'El email o la contraseña no son correctos.' }),
      );

      const respuesta = await request(app.getHttpServer())
        .post('/auth/login')
        .send({ email: EMAIL, contrasena: 'mal-intento-x' });

      expect(respuesta.status).toBe(401);
      expect(respuesta.body.message).toBe('El email o la contraseña no son correctos.');
      expect(cookieDeSesion(respuesta)).toBeUndefined();
    });

    it('con la cuenta bloqueada responde 429 y reenvía Retry-After', async () => {
      fetchSimulado.mockResolvedValue(
        respuestaApi(
          429,
          { status: 429, detail: 'Demasiados intentos fallidos. Espera 15 minutos antes de volver a intentarlo.' },
          { 'Retry-After': '900' },
        ),
      );

      const respuesta = await request(app.getHttpServer())
        .post('/auth/login')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.status).toBe(429);
      expect(respuesta.headers['retry-after']).toBe('900');
      expect(respuesta.body.message).toContain('15 minutos');
      expect(cookieDeSesion(respuesta)).toBeUndefined();
    });

    it('rechaza el cuerpo sin contraseña antes de llamar a la API', async () => {
      const respuesta = await request(app.getHttpServer()).post('/auth/login').send({ email: EMAIL, contrasena: '' });

      expect(respuesta.status).toBe(400);
      expect(fetchSimulado).not.toHaveBeenCalled();
    });

    it('nunca devuelve el token de acceso en el cuerpo de la respuesta', async () => {
      fetchSimulado.mockResolvedValue(respuestaApi(200, AUTENTICADA));

      const respuesta = await request(app.getHttpServer())
        .post('/auth/login')
        .send({ email: EMAIL, contrasena: CONTRASENA });

      expect(respuesta.body).not.toHaveProperty('accessToken');
      expect(JSON.stringify(respuesta.body)).not.toContain(TOKEN_DE_PRUEBA);
    });
  });
});
