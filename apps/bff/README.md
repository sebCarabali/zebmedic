# BFF (NestJS)

Backend for frontend de ZebMedic: sesión por cookie HttpOnly, OAuth con Google y agregación de respuestas. No guarda usuarios ni reglas de negocio.

Estado actual: solo expone `GET /health`.

## Comandos

```bash
npm ci               # instalar dependencias
npm run lint         # oxlint
npm test             # pruebas unitarias (Vitest)
npm run test:e2e     # pruebas de integración HTTP
npm run build        # compilar a dist/
npm run start:dev    # arrancar en modo desarrollo (puerto 3000)
```
