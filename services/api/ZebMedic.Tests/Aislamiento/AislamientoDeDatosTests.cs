using Microsoft.EntityFrameworkCore;
using ZebMedic.Application.Excepciones;

namespace ZebMedic.Tests.Aislamiento;

/// <summary>Historia 1.9: dos cuentas no pueden verse ni modificar los datos de la otra (AD-9, NFR-1).</summary>
public class AislamientoDeDatosTests : IAsyncLifetime
{
    private const string CuentaA = "cuenta-a";
    private const string CuentaB = "cuenta-b";

    private readonly Guid _idRegistroA = Guid.Parse("0196a000-0000-7000-8000-00000000000a");
    private readonly Guid _idRegistroB = Guid.Parse("0196a000-0000-7000-8000-00000000000b");
    private readonly Guid _idInexistente = Guid.Parse("0196a000-0000-7000-8000-0000000000ff");

    private BaseDePruebaAislamiento _base = null!;

    public async Task InitializeAsync()
    {
        _base = new BaseDePruebaAislamiento();

        await using var contextoA = _base.Crear(new UsuarioDePrueba(CuentaA));
        contextoA.Registros.Add(new RegistroDePrueba(_idRegistroA, CuentaA, "registro de A"));
        await contextoA.SaveChangesAsync();

        await using var contextoB = _base.Crear(new UsuarioDePrueba(CuentaB));
        contextoB.Registros.Add(new RegistroDePrueba(_idRegistroB, CuentaB, "registro de B"));
        await contextoB.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await _base.DisposeAsync();
    }

    [Fact]
    public async Task PedirPorIdElRegistroDeOtraCuenta_DevuelveNulo_IgualQueUnRegistroInexistente()
    {
        await using var contextoA = _base.Crear(new UsuarioDePrueba(CuentaA));

        var registroDeB = await contextoA.Registros.FirstOrDefaultAsync(r => r.Id == _idRegistroB);
        var registroInexistente = await contextoA.Registros.FirstOrDefaultAsync(r => r.Id == _idInexistente);

        Assert.Null(registroDeB);
        Assert.Null(registroInexistente);
    }

    [Fact]
    public async Task ListarRegistros_NoIncluyeLosDeOtraCuenta()
    {
        await using var contextoA = _base.Crear(new UsuarioDePrueba(CuentaA));

        var ids = await contextoA.Registros.Select(r => r.Id).ToListAsync();

        Assert.Equal([_idRegistroA], ids);
    }

    [Fact]
    public async Task ModificarElRegistroDeOtraCuenta_DevuelveNulo_YNoCambiaNada()
    {
        await using (var contextoA = _base.Crear(new UsuarioDePrueba(CuentaA)))
        {
            var registroDeB = await contextoA.Registros.FirstOrDefaultAsync(r => r.Id == _idRegistroB);
            Assert.Null(registroDeB);

            var filasAfectadas = await contextoA.Registros
                .Where(r => r.Id == _idRegistroB)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.Texto, "modificado por A"));

            Assert.Equal(0, filasAfectadas);
        }

        await using var contextoB = _base.Crear(new UsuarioDePrueba(CuentaB));
        var registroDeBTras = await contextoB.Registros.SingleAsync(r => r.Id == _idRegistroB);
        Assert.Equal("registro de B", registroDeBTras.Texto);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ConsultaSinUserIdValido_FallaAntesDeLaBase(string? userId)
    {
        await using var contexto = _base.Crear(new UsuarioDePrueba(userId));
        var consultasAntes = _base.Contador.Total;

        await Assert.ThrowsAsync<UsuarioNoValidoException>(() => contexto.Registros.ToListAsync());

        Assert.Equal(consultasAntes, _base.Contador.Total);
    }

    [Fact]
    public async Task EscrituraSinUserIdValido_FallaAntesDeLaBase()
    {
        await using var contexto = _base.Crear(new UsuarioDePrueba(null));
        contexto.Registros.Add(new RegistroDePrueba(Guid.NewGuid(), CuentaA, "intento"));
        var consultasAntes = _base.Contador.Total;

        await Assert.ThrowsAsync<UsuarioNoValidoException>(() => contexto.SaveChangesAsync());

        Assert.Equal(consultasAntes, _base.Contador.Total);
    }

    [Fact]
    public async Task EscrituraDeRegistroAjenoAlUsuarioDeSesion_FallaYNoSeGuarda()
    {
        await using (var contextoA = _base.Crear(new UsuarioDePrueba(CuentaA)))
        {
            contextoA.Registros.Add(new RegistroDePrueba(Guid.NewGuid(), CuentaB, "suplantación"));

            await Assert.ThrowsAsync<UsuarioNoValidoException>(() => contextoA.SaveChangesAsync());
        }

        await using var contextoB = _base.Crear(new UsuarioDePrueba(CuentaB));
        Assert.Single(await contextoB.Registros.ToListAsync());
    }

}
