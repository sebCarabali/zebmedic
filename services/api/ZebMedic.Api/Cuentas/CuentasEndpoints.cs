using ZebMedic.Application.Cuentas;
using ZebMedic.Domain.Cuentas;

namespace ZebMedic.Api.Cuentas;

/// <summary>Endpoints de registro e inicio de sesión con email y contraseña (historia 1.6).</summary>
public static class CuentasEndpoints
{
    private const string MensajeEmailYaRegistrado =
        "Ya existe una cuenta con este email. Inicia sesión para continuar.";

    private const string MensajeCredencialesIncorrectas = "El email o la contraseña no son correctos.";

    private const string MensajeBloqueada =
        "Demasiados intentos fallidos. Espera 15 minutos antes de volver a intentarlo.";

    private const int SegundosDeEsperaTrasBloqueo = 15 * 60;

    public static IEndpointRouteBuilder MapCuentas(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (
            SolicitudDeCredenciales? solicitud,
            RegistrarCuentaCasoDeUso registrar,
            CancellationToken cancelacion) =>
        {
            var resultado = await registrar.EjecutarAsync(
                solicitud?.Email ?? string.Empty,
                solicitud?.Contrasena ?? string.Empty,
                cancelacion);

            return resultado.Estado switch
            {
                EstadoAutenticacion.Autenticada => Results.Json(
                    CrearRespuesta(resultado.Token!),
                    statusCode: StatusCodes.Status201Created),
                EstadoAutenticacion.EmailYaRegistrado => Results.Problem(
                    detail: MensajeEmailYaRegistrado,
                    statusCode: StatusCodes.Status409Conflict),
                EstadoAutenticacion.ContrasenaNoValida => Results.Problem(
                    detail: $"La contraseña debe tener al menos {ReglasDeContrasena.LongitudMinima} caracteres.",
                    statusCode: StatusCodes.Status400BadRequest),
                _ => Results.Problem(
                    detail: "Introduce un email válido.",
                    statusCode: StatusCodes.Status400BadRequest),
            };
        })
        .WithName("registrarCuenta");

        app.MapPost("/auth/login", async (
            HttpContext contexto,
            SolicitudDeCredenciales? solicitud,
            IniciarSesionCasoDeUso iniciarSesion,
            CancellationToken cancelacion) =>
        {
            var resultado = await iniciarSesion.EjecutarAsync(
                solicitud?.Email ?? string.Empty,
                solicitud?.Contrasena ?? string.Empty,
                cancelacion);

            switch (resultado.Estado)
            {
                case EstadoAutenticacion.Autenticada:
                    return Results.Ok(CrearRespuesta(resultado.Token!));
                case EstadoAutenticacion.CuentaBloqueada:
                    contexto.Response.Headers.RetryAfter = SegundosDeEsperaTrasBloqueo.ToString();
                    return Results.Problem(
                        detail: MensajeBloqueada,
                        statusCode: StatusCodes.Status429TooManyRequests);
                default:
                    return Results.Problem(
                        detail: MensajeCredencialesIncorrectas,
                        statusCode: StatusCodes.Status401Unauthorized);
            }
        })
        .WithName("iniciarSesion");

        return app;
    }

    private static RespuestaDeAutenticacion CrearRespuesta(TokenDeAcceso token) =>
        new(token.Valor, "Bearer", token.SegundosHastaCaducar, token.UserId);
}
