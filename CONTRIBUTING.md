# Cómo contribuir a ZebMedic

Este documento describe el flujo de trabajo del repositorio. Es una regla de desarrollo: aplica a todas las personas que escriben código o documentación en el proyecto.

## Ramas (GitFlow)

| Rama | Propósito |
|---|---|
| `main` | Código en producción. Solo recibe merges desde `develop` (release) o desde `hotfix/*`. |
| `develop` | Integración. Base de todas las historias. Se despliega a staging. |
| `feature/<id>-<desc>` | Una historia o tarea. Nace **siempre** desde `develop`. Ejemplo: `feature/1-2-pipeline-de-ci`. |
| `release/<version>` | Preparación de una versión, desde `develop` hacia `main`. |
| `hotfix/<desc>` | Corrección urgente, desde `main` hacia `main` y `develop`. |

## Regla: solo por Pull Request

- **Nadie hace push directo a `main` ni a `develop`.** GitHub lo rechaza.
- Todo cambio entra por un Pull Request hacia `develop` (o `main` para release y hotfix).
- Los PR se integran cuando el CI pase (la verificación se añade con la historia 1.2).
- No se reescribe el historial de `main` ni de `develop`: no se permiten force-push ni borrado de ramas protegidas.

## Commits: Conventional Commits

El formato es `tipo(ámbito opcional): descripción`. Tipos aceptados:

`feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`, `build`, `ci`, `perf`, `revert`.

Ejemplo: `feat(api): agrega endpoint de salud`.

## Flujo de una historia

1. Actualizar `develop`: `git switch develop && git pull`.
2. Crear la rama: `git switch -c feature/<id>-<desc>`.
3. Hacer commits con Conventional Commits.
4. Subir la rama: `git push -u origin feature/<id>-<desc>`.
5. Abrir un PR hacia `develop` y esperar el CI.
6. Integrar el PR y borrar la rama.

## Datos sensibles

- Nunca subir secretos, contraseñas reales, `.env` ni claves. Usa `.env.example` con valores ficticios.
- El repositorio es público: no subir datos de pacientes, ni capturas o ejemplos que contengan información de salud real.
