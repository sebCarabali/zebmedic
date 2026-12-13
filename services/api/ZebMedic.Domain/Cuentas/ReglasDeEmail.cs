using System.Net.Mail;

namespace ZebMedic.Domain.Cuentas;

/// <summary>Formato mínimo aceptable de un email para crear o buscar una cuenta.</summary>
public static class ReglasDeEmail
{
    public const int LongitudMaxima = 254;

    public static bool EsValido(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > LongitudMaxima)
        {
            return false;
        }

        try
        {
            var direccion = new MailAddress(email);
            return direccion.Address == email;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
