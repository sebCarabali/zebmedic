namespace ZebMedic.Application.Excepciones;

/// <summary>Se lanza cuando una consulta o escritura se intenta sin un UserId válido.</summary>
public sealed class UsuarioNoValidoException : InvalidOperationException
{
    public UsuarioNoValidoException()
        : base("La operación requiere un UserId válido en la sesión.")
    {
    }
}
