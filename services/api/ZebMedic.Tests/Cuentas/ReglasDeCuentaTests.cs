using ZebMedic.Domain.Cuentas;

namespace ZebMedic.Tests.Cuentas;

public class ReglasDeCuentaTests
{
    [Theory]
    [InlineData("a@b.co", true)]
    [InlineData("ana.perez+salud@dominio.test", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("sin-arroba", false)]
    [InlineData("Nombre <a@b.co>", false)]
    public void EmailSeValidaPorFormato(string email, bool esperado)
    {
        Assert.Equal(esperado, ReglasDeEmail.EsValido(email));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("123456789", false)]
    [InlineData("1234567890", true)]
    public void ContrasenaExigeDiezCaracteresComoMinimo(string? contrasena, bool esperado)
    {
        Assert.Equal(esperado, ReglasDeContrasena.CumpleLongitudMinima(contrasena));
    }
}
