/** Token de acceso que la API devuelve tras registro o inicio de sesión. Se guarda solo en el servidor. */
export interface TokenDeAcceso {
  accessToken: string;
  userId: string;
  expiresIn: number;
}
