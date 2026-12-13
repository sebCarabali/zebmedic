import type { CookieOptions } from 'express';

/** Nombre de la cookie de sesión del navegador. Su valor es un identificador opaco, nunca un token. */
export const NOMBRE_COOKIE_SESION = 'zm_sesion';

/** Atributos de la cookie de sesión (AD-8): HttpOnly, Secure y SameSite=Strict. */
export const OPCIONES_COOKIE_SESION: CookieOptions = {
  httpOnly: true,
  secure: true,
  sameSite: 'strict',
  path: '/',
};
