/** Error al hablar con la API de cuentas. El mensaje ya está en español y no revela datos de cuentas. */
export class ErrorDeCuentas extends Error {
  readonly status: number;
  readonly retryAfterSegundos: number | undefined;

  constructor(status: number, mensaje: string, retryAfterSegundos?: number) {
    super(mensaje);
    this.name = 'ErrorDeCuentas';
    this.status = status;
    this.retryAfterSegundos = retryAfterSegundos;
  }

  get mensaje(): string {
    return this.message;
  }
}
