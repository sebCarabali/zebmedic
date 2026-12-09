- source_spec: `_bmad-output/implementation-artifacts/spec-1-1-configurar-repositorio-gitflow.md`
  summary: Verificar que el despliegue exige TLS 1.2 o superior en el proxy externo y documentarlo, y comprobar manualmente el cifrado del disco de PostgreSQL en la VM de Oracle Bogotá.
  evidence: Se separó de la historia 1.1 porque el despliegue (`docker-compose.deploy.yml`, proxy TLS y VM) se configura en la historia 1.3, y el cifrado del disco es un ajuste de la VM, no del repositorio.
