# PWA Angular — build estático y servido con nginx sin root. Contexto: raíz del repositorio.

FROM node:24-alpine AS build
WORKDIR /app
COPY apps/web/package.json apps/web/package-lock.json ./
RUN npm ci
COPY apps/web/ ./
RUN npm run build -- --configuration production

FROM nginxinc/nginx-unprivileged:1.27-alpine AS runtime
# Actualiza los paquetes Alpine de la imagen base: Trivy marca CVE CRITICAL/HIGH con fix disponible
# en brotli-libs y otros. Se hace como root y se vuelve al usuario 101.
USER root
RUN apk upgrade --no-cache
COPY docker/web.nginx.conf /etc/nginx/conf.d/default.conf
# Angular 22 genera el build en dist/web/browser [ASSUMPTION: confirmar en angular.json]
COPY --from=build /app/dist/web/browser /usr/share/nginx/html
USER 101
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD wget -qO- http://localhost:8080/healthz || exit 1
