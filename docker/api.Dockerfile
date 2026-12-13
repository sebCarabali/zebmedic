# API .NET 10 — multi-stage, usuario no root, healthcheck. Contexto: raíz del repositorio.
# Las versiones de imagen se fijan por digest antes de prod (ver ARCHITECTURE-SPINE.md, Stack).

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/api/ ./services/api/
WORKDIR /src/services/api
RUN dotnet restore
RUN dotnet publish ZebMedic.Api -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true
COPY --from=build /app/publish .
# Aplica las correcciones de seguridad del sistema base (p. ej. CVE-2026-136270 en libc-bin) antes de bajar a usuario no root.
RUN apt-get update \
    && apt-get upgrade -y --only-upgrade libc-bin libc6 \
    && rm -rf /var/lib/apt/lists/*
USER app
EXPOSE 8080
# El healthcheck se valida desde fuera (job de CD) y desde docker-compose; la imagen runtime no incluye curl.
ENTRYPOINT ["dotnet", "ZebMedic.Api.dll"]
