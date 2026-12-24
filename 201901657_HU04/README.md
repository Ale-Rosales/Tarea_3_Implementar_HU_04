# HU-04

## Requisitos

- .NET 10 SDK.

## Ejecutar el proyecto

```bash
dotnet restore
dotnet run
```

## Implementación de HU-04

| HU | Acción | Vista |
|---|---|---|
| HU-04 | Consultar todos los productos | MenuAdminController.Index → Views/MenuAdmin/Index.cshtml |
| HU-04 | Activar o desactivar un producto mediante POST | MenuAdminController.CambiarEstado(id) → redirección a MenuAdmin/Index |
| HU-04 | Mostrar únicamente productos activos | MenuController.Index → Views/Menu/Index.cshtml |

