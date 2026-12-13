import { BadRequestException, Body, Controller, HttpCode, HttpException, HttpStatus, Post, Res } from '@nestjs/common';
import type { Response } from 'express';
import { CuentasApiClient } from './cuentas-api.client.js';
import { CredencialesDto } from './credenciales.dto.js';
import { ErrorDeCuentas } from './error-de-cuentas.js';
import { NOMBRE_COOKIE_SESION, OPCIONES_COOKIE_SESION } from './session-cookie.js';
import { SessionStore } from './session-store.js';
import type { TokenDeAcceso } from './token-de-acceso.js';

@Controller('auth')
export class AuthController {
  constructor(
    private readonly cuentas: CuentasApiClient,
    private readonly sesiones: SessionStore,
  ) {}

  @Post('register')
  register(
    @Body() cuerpo: CredencialesDto,
    @Res({ passthrough: true }) respuesta: Response,
  ): Promise<{ authenticated: true; userId: string }> {
    const credenciales = validarCredenciales(cuerpo);

    return this.abrirSesion(respuesta, () => this.cuentas.registrar(credenciales.email, credenciales.contrasena));
  }

  @Post('login')
  @HttpCode(HttpStatus.OK)
  login(
    @Body() cuerpo: CredencialesDto,
    @Res({ passthrough: true }) respuesta: Response,
  ): Promise<{ authenticated: true; userId: string }> {
    const credenciales = validarCredenciales(cuerpo);

    return this.abrirSesion(respuesta, () => this.cuentas.iniciarSesion(credenciales.email, credenciales.contrasena));
  }

  private async abrirSesion(
    respuesta: Response,
    autenticar: () => Promise<TokenDeAcceso>,
  ): Promise<{ authenticated: true; userId: string }> {
    let token: TokenDeAcceso;

    try {
      token = await autenticar();
    } catch (error) {
      if (error instanceof ErrorDeCuentas) {
        if (error.retryAfterSegundos !== undefined) {
          respuesta.setHeader('Retry-After', String(error.retryAfterSegundos));
        }

        throw new HttpException(error.mensaje, error.status);
      }

      throw error;
    }

    const id = this.sesiones.crear(token);
    respuesta.cookie(NOMBRE_COOKIE_SESION, id, OPCIONES_COOKIE_SESION);

    return { authenticated: true, userId: token.userId };
  }
}

function validarCredenciales(cuerpo: CredencialesDto | undefined): CredencialesDto {
  const valido =
    typeof cuerpo?.email === 'string' &&
    cuerpo.email.trim() !== '' &&
    typeof cuerpo.contrasena === 'string' &&
    cuerpo.contrasena !== '';

  if (!valido) {
    throw new BadRequestException('Escribe tu email y tu contraseña.');
  }

  return cuerpo;
}
