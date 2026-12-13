/** Sesión guardada en el BFF, indexada por el valor de la cookie. */
export interface SesionDelNavegador {
  userId: string;
  accessToken: string;
  expiresAt: number;
}
