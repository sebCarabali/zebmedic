namespace ZebMedic.Application.Cuentas;

public sealed record ResultadoAutenticacion(EstadoAutenticacion Estado, TokenDeAcceso? Token);
