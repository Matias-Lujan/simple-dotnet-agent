# PrimerAgenteReal

Este proyecto es un ejemplo de cómo crear un agente que interactúa con la API de Gemini para generar respuestas a preguntas. El agente utiliza la biblioteca `Microsoft.Extensions.Configuration` para manejar la configuración y `Microsoft.Extensions.Configuration.UserSecrets` para almacenar de forma segura la clave de API.

## Requisitos

- .NET 9 SDK

## Configuración

1. En la carpeta del proyecto, inicializar User Secrets:
```bash
   dotnet user-secrets init
```
2. Guardar la API key de Gemini:
```bash
   dotnet user-secrets set "Gemini:ApiKey" "TU_API_KEY"
```
3. Verificar que quedó cargada:
```bash
   dotnet user-secrets list
```
4. Ejecutar el proyecto:
```bash
   dotnet run
```