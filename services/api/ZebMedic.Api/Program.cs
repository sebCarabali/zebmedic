using Microsoft.EntityFrameworkCore;
using ZebMedic.Api.Cuentas;
using ZebMedic.Application.Cuentas;
using ZebMedic.Infrastructure;
using ZebMedic.Infrastructure.Identidad;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<OpcionesJwt>(builder.Configuration.GetSection(OpcionesJwt.Seccion));
builder.Services.AddZebMedicIdentidad(opciones =>
    opciones.UseNpgsql(builder.Configuration.GetConnectionString("ZebMedic")));
builder.Services.AddScoped<RegistrarCuentaCasoDeUso>();
builder.Services.AddScoped<IniciarSesionCasoDeUso>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok());
app.MapCuentas();

app.Run();

public partial class Program
{
}
