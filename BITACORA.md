# Bitácora — API Genérica CRUD .NET 8
## Proyecto: Sistema de Distribución — GenericCrudAPI

---

## Sesión 1 — 2026-03-18 | Planificación y Construcción Completa (InMemory)

### Objetivo
Diseñar e implementar una API genérica CRUD en .NET 8 capaz de manejar múltiples entidades de dominio (Sucursal, Supervisor, Producto, Categoría, Proveedor) con un solo controller y servicio genérico.

### Decisiones de arquitectura
- **Patrón:** Onion Architecture con 4 proyectos.
- **Proyectos:** `Entities` (modelos + DTOs + metadata), `DataAccess` (DbContext + repositorios), `BusinessLogic` (servicios + mapeo), `API` (controller + middleware + swagger).
- **Base de datos inicial:** EF Core InMemory.
- **Conceptos aplicados:** DTO por operación, OperationResult, Factory Pattern (MetadataProvider), Soft Delete, RowVersion, DI genérica.

### Actividades realizadas

| # | Actividad | Resultado |
|---|-----------|-----------|
| 1 | Crear solución `Generic-Crud.sln` con 4 proyectos | ✅ Compilación exitosa |
| 2 | Configurar referencias: API → BL → DA → Entities | ✅ Cadena Onion correcta |
| 3 | Instalar NuGet: EF Core InMemory, ComponentModel.Annotations | ✅ |
| 4 | Crear `BaseEntity` con Id (Guid), RowVersion, IsDeleted, CreatedAt, UpdatedAt | ✅ |
| 5 | Crear 5 entidades: Sucursal, Supervisor, Producto, Categoría, Proveedor | ✅ |
| 6 | Crear 15 DTOs (Read, Create, Update por entidad) — Update con props nullable | ✅ |
| 7 | Crear `EntityMetadata`, `IEntityMetadataProvider`, `EntityMetadataProvider` | ✅ Diccionario case-insensitive |
| 8 | Crear `OperationResult<T>` con Success, Created, Failure, NotFound, Conflict | ✅ |
| 9 | Crear `AppDbContext` con filtro global de Soft Delete y auditoría automática | ✅ |
| 10 | Crear `IGenericRepository<T>` y `GenericRepository<T>` | ✅ |
| 11 | Crear `MappingHelper` con MapTo y ApplyPartialUpdate por reflexión | ✅ |
| 12 | Crear `IGenericService` y `GenericService` con invocación por reflexión | ✅ |
| 13 | Crear `GenericEntityController` con 5 endpoints REST dinámicos | ✅ |
| 14 | Crear `ExceptionMiddleware` para manejo global de errores | ✅ |
| 15 | Crear `GenericEntityDocumentFilter` para schemas dinámicos en Swagger | ✅ |
| 16 | Configurar `Program.cs` con DI, Swagger, middleware | ✅ |
| 17 | Probar los 5 casos de prueba requeridos | ✅ Todos pasaron |

### Resultados de pruebas (InMemory)

| Caso | Endpoint | Resultado |
|------|----------|-----------|
| 1 | `POST /api/entity/sucursal` | 201 — Sucursal "Centro" creada |
| 2 | `PUT /api/entity/producto/{id}` solo `{"precio":250.75}` | 204 — Solo precio cambió |
| 3 | `GET /api/entity/supervisor` | 200 — Lista devuelta correctamente |
| 4 | `GET /api/entity/proveedor/{id}` | 200 — Proveedor específico devuelto |
| 5 | `DELETE /api/entity/categoria/{id}` | 204 — Soft delete correcto |

---

## Sesión 2 — 2026-03-18 | Migración a SQL Server (LocalDB)

### Objetivo
Migrar de base de datos en memoria a SQL Server real usando LocalDB para persistencia de datos.

### Actividades realizadas

| # | Actividad | Resultado |
|---|-----------|-----------|
| 1 | Verificar disponibilidad de LocalDB (`sqllocaldb info`) | ✅ MSSQLLocalDB disponible |
| 2 | Instalar paquete `Microsoft.EntityFrameworkCore.SqlServer` v8.0.12 | ✅ |
| 3 | Instalar paquete `Microsoft.EntityFrameworkCore.Design` v8.0.12 en API | ✅ |
| 4 | Instalar herramienta global `dotnet-ef` | ✅ v10.0.5 |
| 5 | Agregar connection string en `appsettings.json` | ✅ LocalDB |
| 6 | Modificar `DataAccessServiceExtensions` → `UseSqlServer` con `IConfiguration` | ✅ |
| 7 | Modificar `Program.cs` → pasar `builder.Configuration` a `AddDataAccess()` | ✅ |
| 8 | Configurar `RowVersion` nativo de SQL Server (`IsRowVersion()`) en DbContext | ✅ |
| 9 | Ajustar `GenericRepository.UpdateAsync()` → excluir RowVersion de Modified | ✅ |
| 10 | Crear migración `InitialCreate` | ✅ |
| 11 | Ejecutar `database update` — DB `GenericCrudDb` creada con 5 tablas | ✅ |
| 12 | Probar los 5 casos de prueba contra SQL Server real | ✅ Todos pasaron |
| 13 | Verificar datos directamente en SQL Server (consultas SQL) | ✅ Datos persistidos |

### Cambios en archivos

| Archivo | Cambio |
|---------|--------|
| `appsettings.json` | Agregado `ConnectionStrings.DefaultConnection` |
| `DataAccessServiceExtensions.cs` | `UseInMemoryDatabase` → `UseSqlServer` + recibe `IConfiguration` |
| `Program.cs` | `AddDataAccess()` → `AddDataAccess(builder.Configuration)` |
| `AppDbContext.cs` | Agregado `IsRowVersion()` en el filtro genérico |
| `GenericRepository.cs` | RowVersion excluido de propiedades modificadas en update |
| `Generic-Crud.DataAccess.csproj` | Nuevos paquetes: SqlServer + Design |
| `Generic-Crud.API.csproj` | Nuevo paquete: Design |

### Connection String
```
Server=(localdb)\MSSQLLocalDB;Database=GenericCrudDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

### Esquema de tablas generado
Cada tabla incluye:
- `Id` (uniqueidentifier, PK)
- Campos propios de la entidad (con tipos SQL nativos)
- `RowVersion` (rowversion — concurrencia optimista nativa SQL Server)
- `IsDeleted` (bit — soft delete)
- `CreatedAt` (datetime2)
- `UpdatedAt` (datetime2, nullable)

### Verificación en SQL Server
```
Tablas: Categorias, Productos, Proveedores, Sucursales, Supervisores
Sucursales activas: 1
Categorias activas: 0
Categorias soft-deleted: 1 (confirma que el soft delete persiste en DB real)
```

---

## Sesión 4 — 2026-03-18 | Endpoint de Schema/DTO Discovery

### Objetivo
Agregar un endpoint que permita consultar la estructura (schema) del DTO de cualquier entidad según la operación (create, update, read), para que el consumidor de la API sepa exactamente qué campos enviar, sus tipos, si son requeridos y sus validaciones.

### Actividades realizadas

| # | Actividad | Resultado |
|---|-----------|-----------|
| 1 | Crear endpoint `GET /api/entity/{entityName}/schema?operation=create\|update\|read` | ✅ |
| 2 | Implementar reflexión de propiedades + DataAnnotations (Required, MaxLength, Range, EmailAddress) | ✅ |
| 3 | Detectar tipos amigables y nullabilidad via `NullabilityInfoContext` | ✅ |
| 4 | Compilar y probar con 5 entidades × 3 operaciones + errores | ✅ Todos pasaron |

### Cambios en archivos

| Archivo | Cambio |
|---------|--------|
| `Controllers/GenericEntityController.cs` | Agregado método `GetSchema()` + helpers `GetFriendlyTypeName()` e `IsNullableProperty()` |

### Endpoint

```
GET /api/entity/{entityName}/schema?operation=create|update|read
```

**Parámetros:**
- `entityName` (ruta): nombre de la entidad (sucursal, supervisor, producto, categoria, proveedor)
- `operation` (query, default: `create`): tipo de operación → devuelve el DTO correspondiente

### Ejemplo de respuesta

```http
GET /api/entity/supervisor/schema?operation=create
```
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Schema de create para 'supervisor'.",
  "data": {
    "entity": "supervisor",
    "operation": "create",
    "dtoName": "CreateSupervisorDto",
    "fields": [
      {
        "name": "nombre",
        "type": "string",
        "required": true,
        "nullable": false,
        "maxLength": 150,
        "validations": ["El nombre es obligatorio.", "Máximo 150 caracteres."]
      },
      {
        "name": "correo",
        "type": "string",
        "required": true,
        "nullable": false,
        "maxLength": 200,
        "validations": ["El correo es obligatorio.", "Máximo 200 caracteres.", "El correo no tiene un formato válido."]
      },
      {
        "name": "sucursalId",
        "type": "guid",
        "required": true,
        "nullable": false,
        "validations": ["El SucursalId es obligatorio."]
      }
    ]
  }
}
```

### Resultados de pruebas

| # | Caso | Resultado |
|---|------|-----------|
| 1 | Schema CREATE sucursal | ✅ 3 campos, nombre/ubicacion required, activo optional |
| 2 | Schema UPDATE sucursal | ✅ 3 campos, todos nullable/optional |
| 3 | Schema CREATE supervisor | ✅ EmailAddress + FK validations incluidas |
| 4 | Schema READ producto | ✅ 7 campos incluyendo id, createdAt, updatedAt |
| 5 | Operación inválida (`delete`) | ✅ 400, mensaje descriptivo |

---

## Sesión 3 — 2026-03-18 | Mejora de Respuestas, Validaciones y Códigos HTTP

### Objetivo
Estandarizar las respuestas del API con un envelope `ApiResponse`, mejorar los códigos HTTP y agregar validaciones de negocio en la capa de servicio.

### Actividades realizadas

| # | Actividad | Resultado |
|---|-----------|-----------|
| 1 | Crear `ApiResponse<T>` como envelope estándar (`success`, `statusCode`, `message`, `data`, `errors`) | ✅ |
| 2 | Agregar `List<string> Errors` y `ValidationFailure(422)` a `OperationResult` | ✅ |
| 3 | Implementar validaciones de negocio en `GenericService`: DataAnnotations, strings vacíos/whitespace, FK existentes | ✅ |
| 4 | Reescribir `GenericEntityController` para usar `ApiResponse` en todas las respuestas | ✅ |
| 5 | Mejorar `ExceptionMiddleware` con pattern matching por tipo de excepción | ✅ |
| 6 | Compilar y ejecutar 10 casos de prueba | ✅ Todos pasaron |

### Cambios en archivos

| Archivo | Cambio |
|---------|--------|
| `Common/ApiResponse.cs` | **NUEVO** — Envelope estándar con factories (Ok, Created, BadRequest, NotFound, etc.) |
| `Common/OperationResult.cs` | Agregado `Errors` (lista) y `ValidationFailure()` (422) |
| `Services/GenericService.cs` | Reescrito — validaciones: DataAnnotations, empty strings, whitespace, FK, campo nulo en update |
| `Controllers/GenericEntityController.cs` | Reescrito — todas las respuestas usan `ApiResponse`, detección de body vacío/null |
| `Middleware/ExceptionMiddleware.cs` | Reescrito — distingue `DbUpdateConcurrencyException` (409), `ArgumentException` (400), `KeyNotFoundException` (404) |

### Validaciones implementadas en servicio

| Validación | Métodos afectados | Código HTTP |
|-----------|-------------------|-------------|
| DataAnnotations (`[Required]`, `[MaxLength]`, `[Range]`, `[EmailAddress]`) | Create | 422 |
| Strings vacíos/whitespace en campos `[Required]` | Create | 422 |
| Strings whitespace en cualquier campo enviado | Update | 422 |
| Body sin campos con valor (todos null) | Update | 400 |
| FK inexistente (`SucursalId`, `CategoriaId`) | Create, Update | 422 |
| Recurso no encontrado | GetById, Update, Delete | 404 |

### Formato estándar de respuesta

```json
{
  "success": true|false,
  "statusCode": 200|201|204|400|404|409|422|500,
  "message": "Descripción del resultado",
  "data": { ... } | [ ... ] | null,
  "errors": ["error1", "error2"] | null
}
```

### Resultados de pruebas

| # | Caso de prueba | Resultado |
|---|---------------|-----------|
| 1 | GET /api/entity/sucursal — listar todos | ✅ 200, formato ApiResponse |
| 2 | POST body vacío `{}` | ✅ 400, "no puede estar vacío" |
| 3 | POST campos requeridos vacíos `""` | ✅ 422, lista de errores |
| 4 | POST campos con whitespace `"   "` | ✅ 422, validación whitespace |
| 5 | POST exitoso con datos válidos | ✅ 201, data en ApiResponse |
| 6 | POST supervisor con FK inválida | ✅ 422, "No existe Sucursal con Id..." |
| 7 | PUT body vacío `{}` | ✅ 400, "al menos un campo" |
| 8 | PUT con string whitespace | ✅ 422, "no puede estar vacío o solo espacios" |
| 9 | GET id inexistente | ✅ 404, mensaje descriptivo |
| 10 | GET entidad inválida | ✅ 400, "no registrada" |

---

## Estructura final del proyecto

```
Generic-Crud/
├── Generic-Crud.sln
└── src/
    ├── Generic-Crud.Entities/
    │   ├── Models/          → BaseEntity, Sucursal, Supervisor, Producto, Categoria, Proveedor
    │   ├── DTOs/            → 15 DTOs (Read/Create/Update × 5 entidades)
    │   ├── Metadata/        → EntityMetadata, IEntityMetadataProvider, EntityMetadataProvider
    │   └── Common/          → OperationResult, OperationResult<T>, ApiResponse, ApiResponse<T>
    ├── Generic-Crud.DataAccess/
    │   ├── Context/         → AppDbContext (soft delete filter, audit, row version)
    │   ├── Repositories/    → IGenericRepository<T>, GenericRepository<T>
    │   ├── Migrations/      → InitialCreate
    │   └── Extensions/      → DataAccessServiceExtensions
    ├── Generic-Crud.BusinessLogic/
    │   ├── Services/        → IGenericService, GenericService
    │   ├── Mapping/         → MappingHelper (reflexión)
    │   └── Extensions/      → BusinessLogicServiceExtensions
    └── Generic-Crud.API/
        ├── Controllers/     → GenericEntityController
        ├── Middleware/       → ExceptionMiddleware
        ├── Swagger/         → GenericEntityDocumentFilter
        └── Program.cs
```

---

## Notas técnicas

- **Extensibilidad:** Para agregar una nueva entidad, solo hay que crear el modelo, los DTOs, y una entrada en el diccionario de `EntityMetadataProvider`. No se modifica controller ni servicio.
- **Update parcial:** Los DTOs de Update usan propiedades nullable (`string?`, `decimal?`, `bool?`). `MappingHelper.ApplyPartialUpdate()` solo copia propiedades con valor no null.
- **Soft Delete:** Filtro global en `OnModelCreating` aplica `HasQueryFilter(e => !e.IsDeleted)` a todas las entidades.
- **Concurrencia:** `RowVersion` es tipo `rowversion` nativo de SQL Server, manejado automáticamente.
- **Swagger:** `GenericEntityDocumentFilter` genera schemas dinámicos para cada entidad registrada.

---

## Casos de Prueba — Requests de Ejemplo

> **Base URL:** `http://localhost:5050`
> **Content-Type:** `application/json` (para POST y PUT)

---

### SUCURSAL

#### Crear sucursal
```http
POST /api/entity/sucursal
Content-Type: application/json

{
  "nombre": "Sucursal Centro",
  "ubicacion": "San Pedro",
  "activo": true
}
```
**Respuesta esperada:** `201 Created`
```json
{
  "success": true,
  "statusCode": 201,
  "message": "Recurso creado exitosamente.",
  "data": {
    "id": "8e2784e9-8bd1-4330-953d-3f8b8dc16daf",
    "nombre": "Sucursal Centro",
    "ubicacion": "San Pedro",
    "activo": true,
    "createdAt": "2026-03-18T19:07:51Z"
  }
}
```

#### Crear segunda sucursal
```http
POST /api/entity/sucursal
Content-Type: application/json

{
  "nombre": "Sucursal Norte",
  "ubicacion": "Tegucigalpa",
  "activo": true
}
```

#### Obtener todas las sucursales
```http
GET /api/entity/sucursal
```
**Respuesta esperada:** `200 OK` — Array con todas las sucursales activas.

#### Obtener sucursal por Id
```http
GET /api/entity/sucursal/{id}
```
> Reemplazar `{id}` con el GUID devuelto al crear.

#### Actualizar sucursal (parcial — solo ubicación)
```http
PUT /api/entity/sucursal/{id}
Content-Type: application/json

{
  "ubicacion": "La Ceiba"
}
```
**Respuesta esperada:** `204 No Content` — Solo cambia ubicación, nombre y activo se conservan.

#### Desactivar sucursal (parcial)
```http
PUT /api/entity/sucursal/{id}
Content-Type: application/json

{
  "activo": false
}
```

#### Eliminar sucursal (soft delete)
```http
DELETE /api/entity/sucursal/{id}
```
**Respuesta esperada:** `200 OK`
```json
{
  "success": true,
  "statusCode": 200,
  "message": "sucursal eliminado correctamente."
}
```
> La sucursal ya no aparecerá en GET pero sigue en la BD con `IsDeleted=1`.

---

### SUPERVISOR

#### Crear supervisor
```http
POST /api/entity/supervisor
Content-Type: application/json

{
  "nombre": "Carlos López",
  "correo": "carlos.lopez@empresa.com",
  "sucursalId": "8e2784e9-8bd1-4330-953d-3f8b8dc16daf"
}
```
> **Nota:** `sucursalId` debe ser un Id válido de una sucursal existente.

#### Crear segundo supervisor
```http
POST /api/entity/supervisor
Content-Type: application/json

{
  "nombre": "María Torres",
  "correo": "maria.torres@empresa.com",
  "sucursalId": "8e2784e9-8bd1-4330-953d-3f8b8dc16daf"
}
```

#### Obtener todos los supervisores
```http
GET /api/entity/supervisor
```

#### Obtener supervisor por Id
```http
GET /api/entity/supervisor/{id}
```

#### Actualizar correo del supervisor (parcial)
```http
PUT /api/entity/supervisor/{id}
Content-Type: application/json

{
  "correo": "carlos.nuevo@empresa.com"
}
```

#### Reasignar supervisor a otra sucursal (parcial)
```http
PUT /api/entity/supervisor/{id}
Content-Type: application/json

{
  "sucursalId": "GUID-DE-OTRA-SUCURSAL"
}
```

#### Eliminar supervisor
```http
DELETE /api/entity/supervisor/{id}
```

---

### CATEGORÍA

#### Crear categoría
```http
POST /api/entity/categoria
Content-Type: application/json

{
  "descripcion": "Electrónicos",
  "codigo": "ELEC-001"
}
```

#### Crear segunda categoría
```http
POST /api/entity/categoria
Content-Type: application/json

{
  "descripcion": "Alimentos y Bebidas",
  "codigo": "ALIM-001"
}
```

#### Obtener todas las categorías
```http
GET /api/entity/categoria
```

#### Obtener categoría por Id
```http
GET /api/entity/categoria/{id}
```

#### Actualizar descripción de categoría (parcial)
```http
PUT /api/entity/categoria/{id}
Content-Type: application/json

{
  "descripcion": "Electrónicos y Tecnología"
}
```

#### Actualizar código y descripción (parcial múltiple)
```http
PUT /api/entity/categoria/{id}
Content-Type: application/json

{
  "descripcion": "Bebidas",
  "codigo": "BEB-001"
}
```

#### Eliminar categoría
```http
DELETE /api/entity/categoria/{id}
```

---

### PRODUCTO

#### Crear producto
```http
POST /api/entity/producto
Content-Type: application/json

{
  "nombre": "Laptop HP Pavilion",
  "categoriaId": "GUID-DE-CATEGORIA",
  "precio": 999.99,
  "activo": true
}
```

#### Crear segundo producto
```http
POST /api/entity/producto
Content-Type: application/json

{
  "nombre": "Mouse Logitech MX",
  "categoriaId": "GUID-DE-CATEGORIA",
  "precio": 45.50,
  "activo": true
}
```

#### Crear tercer producto (inactivo)
```http
POST /api/entity/producto
Content-Type: application/json

{
  "nombre": "Teclado Descontinuado",
  "categoriaId": "GUID-DE-CATEGORIA",
  "precio": 25.00,
  "activo": false
}
```

#### Obtener todos los productos
```http
GET /api/entity/producto
```

#### Obtener producto por Id
```http
GET /api/entity/producto/{id}
```

#### Actualizar solo el precio (parcial)
```http
PUT /api/entity/producto/{id}
Content-Type: application/json

{
  "precio": 250.75
}
```
**Respuesta esperada:** `204 No Content` — Solo cambia precio, nombre/categoría/activo se conservan.

#### Cambiar categoría y precio a la vez (parcial múltiple)
```http
PUT /api/entity/producto/{id}
Content-Type: application/json

{
  "categoriaId": "GUID-DE-OTRA-CATEGORIA",
  "precio": 899.00
}
```

#### Desactivar producto
```http
PUT /api/entity/producto/{id}
Content-Type: application/json

{
  "activo": false
}
```

#### Eliminar producto
```http
DELETE /api/entity/producto/{id}
```

---

### PROVEEDOR

#### Crear proveedor
```http
POST /api/entity/proveedor
Content-Type: application/json

{
  "nombre": "Distribuciones ABC",
  "telefono": "2222-3333",
  "correo": "ventas@abc.com"
}
```

#### Crear proveedor sin teléfono (campo opcional)
```http
POST /api/entity/proveedor
Content-Type: application/json

{
  "nombre": "Importadora XYZ",
  "correo": "contacto@xyz.com"
}
```

#### Obtener todos los proveedores
```http
GET /api/entity/proveedor
```

#### Obtener proveedor por Id
```http
GET /api/entity/proveedor/{id}
```

#### Actualizar teléfono del proveedor (parcial)
```http
PUT /api/entity/proveedor/{id}
Content-Type: application/json

{
  "telefono": "9999-8888"
}
```

#### Actualizar nombre y correo (parcial múltiple)
```http
PUT /api/entity/proveedor/{id}
Content-Type: application/json

{
  "nombre": "Distribuciones ABC S.A. de C.V.",
  "correo": "nuevo.contacto@abc.com"
}
```

#### Eliminar proveedor
```http
DELETE /api/entity/proveedor/{id}
```

---

### CASOS DE ERROR ESPERADOS

#### Entidad no registrada
```http
GET /api/entity/inventario
```
**Respuesta:** `400 Bad Request`
```json
{
  "success": false,
  "statusCode": 400,
  "message": "Entidad 'inventario' no registrada."
}
```

#### Id no encontrado
```http
GET /api/entity/sucursal/00000000-0000-0000-0000-000000000000
```
**Respuesta:** `404 Not Found`
```json
{
  "success": false,
  "statusCode": 404,
  "message": "No se encontró Sucursal con Id '00000000-0000-0000-0000-000000000000'.",
  "errors": ["No se encontró Sucursal con Id '00000000-0000-0000-0000-000000000000'."]
}
```

#### Crear con campos obligatorios faltantes
```http
POST /api/entity/sucursal
Content-Type: application/json

{
  "activo": true
}
```
**Respuesta:** `422 Unprocessable Entity`
```json
{
  "success": false,
  "statusCode": 422,
  "message": "El nombre es obligatorio.",
  "errors": [
    "El nombre es obligatorio.",
    "La ubicación es obligatoria."
  ]
}
```

#### Body vacío
```http
POST /api/entity/sucursal
Content-Type: application/json

{}
```
**Respuesta:** `400 Bad Request`
```json
{
  "success": false,
  "statusCode": 400,
  "message": "El cuerpo de la petición no puede estar vacío."
}
```

#### Crear supervisor con FK inválida
```http
POST /api/entity/supervisor
Content-Type: application/json

{
  "nombre": "Juan Test",
  "correo": "juan@test.com",
  "sucursalId": "00000000-0000-0000-0000-000000000001"
}
```
**Respuesta:** `422 Unprocessable Entity`
```json
{
  "success": false,
  "statusCode": 422,
  "message": "No existe Sucursal con Id '00000000-0000-0000-0000-000000000001'.",
  "errors": ["No existe Sucursal con Id '00000000-0000-0000-0000-000000000001'."]
}
```

#### Crear producto con precio inválido
```http
POST /api/entity/producto
Content-Type: application/json

{
  "nombre": "Producto Test",
  "categoriaId": "GUID-DE-CATEGORIA",
  "precio": 0,
  "activo": true
}
```
**Respuesta:** `422 Unprocessable Entity`
```json
{
  "success": false,
  "statusCode": 422,
  "message": "El precio debe ser mayor a 0.",
  "errors": ["El precio debe ser mayor a 0."]
}
```

#### Crear supervisor con correo inválido
```http
POST /api/entity/supervisor
Content-Type: application/json

{
  "nombre": "Juan Test",
  "correo": "no-es-un-correo",
  "sucursalId": "8e2784e9-8bd1-4330-953d-3f8b8dc16daf"
}
```
**Respuesta:** `422 Unprocessable Entity`
```json
{
  "success": false,
  "statusCode": 422,
  "message": "El correo no tiene un formato válido.",
  "errors": ["El correo no tiene un formato válido."]
}
```

#### Update con body vacío (sin campos)
```http
PUT /api/entity/sucursal/{id}
Content-Type: application/json

{}
```
**Respuesta:** `400 Bad Request`
```json
{
  "success": false,
  "statusCode": 400,
  "message": "Debe enviar al menos un campo para actualizar."
}
```

#### Update con string whitespace
```http
PUT /api/entity/sucursal/{id}
Content-Type: application/json

{
  "nombre": "   "
}
```
**Respuesta:** `422 Unprocessable Entity`
```json
{
  "success": false,
  "statusCode": 422,
  "message": "El campo 'Nombre' no puede estar vacío o contener solo espacios.",
  "errors": ["El campo 'Nombre' no puede estar vacío o contener solo espacios."]
}
```

#### Eliminar recurso inexistente
```http
DELETE /api/entity/producto/00000000-0000-0000-0000-000000000000
```
**Respuesta:** `404 Not Found`
```json
{
  "success": false,
  "statusCode": 404,
  "message": "No se encontró Producto con Id '00000000-0000-0000-0000-000000000000'.",
  "errors": ["No se encontró Producto con Id '00000000-0000-0000-0000-000000000000'."]
}
```

---

### FLUJO COMPLETO SUGERIDO PARA PRUEBAS

> Ejecutar en este orden para probar todo el ciclo:

1. `POST /api/entity/categoria` — Crear "Electrónicos" → guardar el `id`
2. `POST /api/entity/categoria` — Crear "Alimentos" → guardar el `id`
3. `POST /api/entity/sucursal` — Crear "Sucursal Centro" → guardar el `id`
4. `POST /api/entity/supervisor` — Crear supervisor asignado a la sucursal
5. `POST /api/entity/producto` — Crear producto con categoría "Electrónicos"
6. `POST /api/entity/proveedor` — Crear proveedor
7. `GET /api/entity/sucursal` — Verificar que todo existe
8. `GET /api/entity/producto/{id}` — Verificar producto con precio original
9. `PUT /api/entity/producto/{id}` con `{"precio": 250.75}` — Update parcial
10. `GET /api/entity/producto/{id}` — Confirmar que solo cambió el precio
11. `DELETE /api/entity/categoria/{id}` — Eliminar "Alimentos"
12. `GET /api/entity/categoria` — Confirmar que solo queda "Electrónicos"
13. `GET /api/entity/inventario` — Probar entidad no registrada → 400
