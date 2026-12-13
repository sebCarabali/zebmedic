import { Injectable } from '@nestjs/common';
import { ErrorDeCuentas } from './error-de-cuentas.js';
import type { TokenDeAcceso } from './token-de-acceso.js';

interface RespuestaDeAutenticacionApi {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  userId: string;
}

interface ProblemaApi {
  detail?: string;
}

const MENSAJE_SERVICIO_NO_DISPONIBLE = 'El servicio de cuentas no responde. Inténtalo de nuevo en unos minutos.';

/** Cliente HTTP del BFF hacia los endpoints de registro e inicio de sesión de la API. */
@Injectable()
export class CuentasApiClient {
  private readonly urlBase = process.env.API_BASE_URL ?? 'http://localhost:8081';

  registrar(email: string, contrasena: string): Promise<TokenDeAcceso> {
    return this.enviar('/auth/register', email, contrasena);
  }

  iniciarSesion(email: string, contrasena: string): Promise<TokenDeAcceso> {
    return this.enviar('/auth/login', email, contrasena);
  }

  private async enviar(ruta: string, email: string, contrasena: string): Promise<TokenDeAcceso> {
    let respuesta: Response;

    try {
      respuesta = await fetch(`${this.urlBase}${ruta}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({ email, contrasena }),
      });
    } catch {
      throw new ErrorDeCuentas(503, MENSAJE_SERVICIO_NO_DISPONIBLE);
    }

    if (respuesta.ok) {
      const cuerpo = (await respuesta.json()) as RespuestaDeAutenticacionApi;

      return { accessToken: cuerpo.accessToken, userId: cuerpo.userId, expiresIn: cuerpo.expiresIn };
    }

    if (respuesta.status >= 500) {
      throw new ErrorDeCuentas(503, MENSAJE_SERVICIO_NO_DISPONIBLE);
    }

    const problema = (await respuesta.json().catch(() => ({}))) as ProblemaApi;
    const retryAfter = Number(respuesta.headers.get('Retry-After'));

    throw new ErrorDeCuentas(
      respuesta.status,
      problema.detail ?? 'No se pudo completar la operación.',
      retryAfter > 0 ? retryAfter : undefined,
    );
  }
}
