# Catálogo de Repuestos Automotrices

Aplicación Windows Forms (.NET 4.8) con:

- **Tabla hash** manual con encadenamiento separado, función hash FNV-1a, rehashing automático (α > 0.75) y estadísticas internas.
- **Árbol AVL** ordenado por (categoría, nombre; número de parte como desempate), sincronizado con la tabla hash (mismo objeto `Repuesto`).
- CRUD con validaciones (RF-01 a RF-06), listado InOrden y búsqueda por número de parte / fabricante.
- Interfaz (RF-07) con detalle técnico, compatibilidad y diagrama del motor que resalta la categoría seleccionada.
- Módulo de benchmark (Hash vs AVL vs secuencial) para N = 1 000 / 10 000 / 50 000.

## Estructura

- `src/CatalogoRepuestos`: aplicación (Models, DataStructures, Services, UI, Assets, Data).
- `tests/CatalogoRepuestos.Tests`: pruebas unitarias MSTest.

## Uso

```
dotnet run --project src/CatalogoRepuestos
dotnet test
```

Al iniciar se carga `Data/catalogo_inicial.json`; el botón **Guardar** escribe sobre ese archivo en la carpeta de salida.
