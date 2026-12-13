/** Cuerpo de registro e inicio de sesión. El BFF valida solo el formato; las reglas las aplica la API. */
export class CredencialesDto {
  email!: string;
  contrasena!: string;
}
