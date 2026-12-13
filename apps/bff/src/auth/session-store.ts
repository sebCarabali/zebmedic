import { randomBytes } from 'node:crypto';
import { Injectable } from '@nestjs/common';
import type { SesionDelNavegador } from './sesion-del-navegador.js';
import type { TokenDeAcceso } from './token-de-acceso.js';

/**
 * Guarda los tokens en el servidor del BFF y entrega al navegador solo un identificador opaco
 * (AD-8). En memoria: al reiniciar el BFF se pierden las sesiones; el almacén persistente llega
 * con la historia 1.8.
 */
@Injectable()
export class SessionStore {
  private readonly sesiones = new Map<string, SesionDelNavegador>();

  crear(token: TokenDeAcceso): string {
    const id = randomBytes(32).toString('base64url');

    this.sesiones.set(id, {
      userId: token.userId,
      accessToken: token.accessToken,
      expiresAt: Date.now() + token.expiresIn * 1000,
    });

    return id;
  }

  buscar(id: string): SesionDelNavegador | undefined {
    const sesion = this.sesiones.get(id);

    if (!sesion) {
      return undefined;
    }

    if (sesion.expiresAt <= Date.now()) {
      this.sesiones.delete(id);
      return undefined;
    }

    return sesion;
  }
}
