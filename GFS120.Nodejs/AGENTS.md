# AGENTS.md — GFS120.Nodejs

## IAsetup

Este proyecto usa IAsetup para configuración de agente.
Todos los recursos viven en `~/.iasetup` y se actualizan con `~/.iasetup/install.sh`.

## Al iniciar una sesión en este repo

1. Leer `CONTEXT.md` si existe para retomar contexto de sesiones anteriores
2. Leer `~/.iasetup/docs/especialidades/indice.md` para el mapa de especialidades
3. Preguntar en qué está trabajando el usuario hoy

## Recursos disponibles

- **Especialidades:** `~/.iasetup/docs/especialidades/` — 15 catálogos granulares combinables
- **Índice:** `~/.iasetup/docs/especialidades/indice.md` — mapa keyword → especialidad
- **Catálogo completo:** `~/.iasetup/docs/skills_catalog.md`
- **Workflows:** `~/.iasetup/.agents/workflows/`
  - `/skills-recommend` — recomienda 1 imprescindible + 2 opcionales para tu tarea
  - `/context-save` — guarda decisiones y avances en CONTEXT.md
  - `/nuevo-proyecto` — genera configuración inicial

## Stack del proyecto

<!-- TODO: completar esto -->
- Lenguaje: 
- Framework: 
- Base de datos: 
- Deploy: 

## Skills activos

<!-- TODO: ajustar según el stack real -->
- Ver especialidades recomendadas en `~/.iasetup/docs/especialidades/`
- Usar `/skills-recommend` para obtener los 3 más relevantes para la tarea actual

## Convenciones

<!-- TODO: agregar convenciones específicas del proyecto -->
