# BFF NestJS — multi-stage, usuario no root, sin devDependencies en runtime.
# Contexto: raíz del repositorio.

FROM node:24-alpine AS deps
WORKDIR /app
COPY apps/bff/package.json apps/bff/package-lock.json ./
RUN npm ci

FROM deps AS build
COPY apps/bff/ ./
RUN npm run build && npm prune --omit=dev

FROM node:24-alpine AS runtime
WORKDIR /app
ENV NODE_ENV=production
COPY --from=build --chown=node:node /app/node_modules ./node_modules
COPY --from=build --chown=node:node /app/dist ./dist
COPY --from=build --chown=node:node /app/package.json ./
# El runtime solo ejecuta `node dist/main.js`. Se quita npm de la imagen base para no
# arrastrar su `tar` embebido, que Trivy marca con CVE HIGH sin fix en la rama instalada.
RUN rm -rf /usr/local/lib/node_modules/npm /usr/local/bin/npm /usr/local/bin/npx
USER node
EXPOSE 3000
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD wget -qO- http://localhost:3000/health || exit 1
CMD ["node", "dist/main.js"]
