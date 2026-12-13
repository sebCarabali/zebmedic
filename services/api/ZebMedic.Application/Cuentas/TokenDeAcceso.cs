namespace ZebMedic.Application.Cuentas;

/// <summary>JWT de acceso emitido por la API, con el usuario al que pertenece.</summary>
public sealed record TokenDeAcceso(string Valor, string UserId, int SegundosHastaCaducar);
