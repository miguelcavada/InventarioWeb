# 📦 Sistema de Inventario Web

[![CI](https://github.com/miguelcavada/InventarioWeb/actions/workflows/ci.yml/badge.svg)](https://github.com/miguelcavada/InventarioWeb/actions/workflows/ci.yml)

Sistema de gestión de inventarios multi-almacén con soporte para consignaciones, compuesto por una **API REST** (ASP.NET Core 8 + JWT) y un **cliente Blazor WebAssembly**, siguiendo los principios de Clean Architecture y usando **MySQL 8**.

## 📋 Características Principales

### 📦 Gestión de Productos
- CRUD completo de productos con categorías y unidades de medida
- Doble precio de venta: Minorista (obligatorio) y Mayorista (opcional)
- Precio de costo opcional
- Cálculo automático de márgenes de ganancia para ambos precios
- Historial completo de cambios de precios con registro de variaciones
- Fecha de caducidad opcional y reporte de próximos a vencer
- Alertas visuales de stock bajo con indicadores de color

### 📏 Unidades de Medida
- Nomenclador gestionable de unidades (Unidad, Kg, Litro, Metro, Caja, Docena, etc.)
- CRUD completo con abreviatura personalizable
- Asignación de unidad a cada producto
- Conversiones entre unidades (CRUD, carga desde JSON y calculadora)

### 🏪 Múltiples Almacenes y Mercados
- Soporte para almacenes y mercados como tipos de ubicación
- Stock independiente por cada ubicación
- Control de stock mínimo y máximo por almacén
- Ubicación física dentro del almacén (pasillo, estante)
- Vista de inventario actual filtrada por almacén

### ↔️ Movimientos de Inventario
- Entradas: ingreso de productos al almacén con actualización automática de stock
- Salidas: egreso de productos con validación de stock disponible y motivo
- Traslados: movimiento de productos entre almacenes con transferencia de stock
- Registro detallado de cada movimiento con productos, cantidades y precios

### 🤝 Consignaciones
- Entrega de productos a vendedores o mercados externos
- Control de productos entregados, vendidos y devueltos
- Registro de ventas por producto con precios unitarios
- Registro de devoluciones con reintegro automático al almacén
- Generación automática de movimientos de almacén (salida al consignar, entrada al devolver)
- Estados: Pendiente, Parcial, Completada
- Trazabilidad completa de cada producto consignado

### 📊 Dashboard y Gráficos Estadísticos
- KPIs en tiempo real: stock normal, stock bajo, sin stock, inactivos
- Productos por categoría, stock por almacén, movimientos mensuales (entradas vs salidas), estado general del inventario y top 10 de productos más movidos
- Gráficos generados dinámicamente con Chart.js

### 📋 Reportes Exportables
- **Excel**: catálogo de productos, movimientos por tipo y fecha, stock bajo, inventario por almacén, vencimientos
- **PDF**: catálogo de productos, comprobantes de movimiento, inventario por almacén, vencimientos
- Filtros por tipo de movimiento, rango de fechas y almacén
- Formato profesional: colores, totales e indicadores visuales

### 👥 Gestión de Usuarios con Roles
- Autenticación con ASP.NET Core Identity y tokens **JWT**
- 4 roles predefinidos:
  - **Admin**: acceso total, gestión de usuarios, eliminación de registros
  - **Gerente**: gestión de productos, precios, almacenes, consignaciones y reportes
  - **Operador**: registro de movimientos y consignaciones
  - **Consulta**: acceso de solo lectura
- Activación/desactivación de usuarios y cambio de contraseñas por administrador

### 🚚 Gestión de Proveedores
- CRUD completo de proveedores
- Validación de RUC único
- Búsqueda por nombre, RUC o email

## 🏗️ Arquitectura del Proyecto

```text
InventarioWeb/
├── 📁 InventarioWeb.Core/            # Dominio: entidades, DTOs, interfaces, mappings y constantes
├── 📁 InventarioWeb.Application/     # Servicios de aplicación y lógica de negocio
├── 📁 InventarioWeb.Infrastructure/  # EF Core, repositorios, migraciones y generación de reportes
├── 📁 InventarioWeb.Api/             # API REST con endpoints minimal, JWT y Swagger
└── 📁 InventarioWeb.BlazorApp/       # Cliente Blazor WebAssembly (consume la API)
```

La API expone todos los módulos del sistema y el cliente Blazor consume esos endpoints mediante `HttpClient` con el token JWT adjunto automáticamente.

## 🛠️ Tecnologías Utilizadas

| Tecnología | Uso |
|---|---|
| .NET 8.0 | Framework principal |
| ASP.NET Core Web API 8.0 | API REST |
| Blazor WebAssembly 8.0 | Cliente web |
| Entity Framework Core 8.0 | ORM |
| Pomelo.EntityFrameworkCore.MySql | Proveedor MySQL |
| ASP.NET Core Identity 8.0 | Usuarios y roles |
| JWT Bearer | Autenticación de la API |
| MySQL 8 | Base de datos |
| Swagger / Swashbuckle | Documentación de la API |
| Bootstrap 5.3 / Bootstrap Icons | Interfaz del cliente |
| Chart.js 4.4 | Gráficos estadísticos |
| ClosedXML | Reportes Excel |
| QuestPDF | Reportes PDF |
| BCrypt.Net | Hash seguro de contraseñas |

## 📋 Requisitos Previos

- .NET 8 SDK
- MySQL 8 en ejecución (por defecto `localhost:3306`)
- Visual Studio 2022, VS Code o Rider

## ⚡ Puesta en Marcha

### 1. Clonar el repositorio

```bash
git clone https://github.com/miguelcavada/InventarioWeb.git
cd InventarioWeb
```

### 2. Configurar secretos (desarrollo)

`appsettings.json` no contiene secretos. En local se guardan con `user-secrets`, fuera del repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=InventarioDB;User=root;Password=root;" --project InventarioWeb.Api
dotnet user-secrets set "Jwt:Key" "<clave-aleatoria-de-al-menos-32-caracteres>" --project InventarioWeb.Api
```

Para generar una clave aleatoria:

```bash
# Linux / macOS
openssl rand -base64 48
```

```powershell
# Windows PowerShell
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
[Convert]::ToBase64String($b)
```

### 3. Crear la base de datos (si no existe)

La API aplica las migraciones automáticamente, pero la detección de la versión de MySQL necesita que la base exista:

```sql
CREATE DATABASE IF NOT EXISTS InventarioDB CHARACTER SET utf8mb4;
```

### 4. Ejecutar la API

```bash
dotnet run --project InventarioWeb.Api
```

- API: `http://localhost:5242`
- Swagger: `http://localhost:5242/swagger`

### 5. Ejecutar el cliente Blazor

```bash
dotnet run --project InventarioWeb.BlazorApp
```

- Cliente: `http://localhost:5215`

La URL de la API se configura en `InventarioWeb.BlazorApp/wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "http://localhost:5242"
}
```

## 🔐 Configuración de producción

La API lee la configuración de variables de entorno, que tienen prioridad sobre `appsettings.json`. En el servidor define:

| Variable | Ejemplo | Obligatoria |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | Sí |
| `ConnectionStrings__DefaultConnection` | `Server=localhost;Port=3306;Database=InventarioDB;User=inventario;Password=...;` | Sí |
| `Jwt__Key` | Clave aleatoria de al menos 32 caracteres | Sí |
| `Cors__AllowedOrigins__0` | `https://inventario.ejemplo.com` | Sí en `Production` |
| `Jwt__Issuer` | `InventarioAPI` | No (tiene valor por defecto) |
| `Jwt__Audience` | `InventarioApp` | No (tiene valor por defecto) |

Ejemplo en Linux (systemd, Docker o similar):

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ConnectionStrings__DefaultConnection="Server=localhost;Port=3306;Database=InventarioDB;User=inventario;Password=...;"
export Jwt__Key="$(openssl rand -base64 48)"
export Cors__AllowedOrigins__0="https://inventario.ejemplo.com"
dotnet InventarioWeb.Api.dll
```

Recomendaciones:

- Usa un usuario MySQL dedicado con permisos solo sobre `InventarioDB`, no `root`.
- **Rota `Jwt__Key`** si alguna vez estuvo en el repositorio: la clave anterior quedó en el historial de Git y los tokens emitidos con ella seguirán siendo válidos hasta que caduquen.
- Publica el cliente Blazor por HTTPS y añade su origen exacto a `Cors__AllowedOrigins__0`.
- Si usas Nginx, IIS o un balanceador, termina TLS allí y reenvía a Kestrel.
- La API falla al arrancar con un mensaje claro si faltan la cadena de conexión, `Jwt:Key` o los orígenes CORS en producción.

## 👥 Usuarios de Prueba

| Rol | Email | Contraseña | Permisos |
|---|---|---|---|
| Admin | admin@inventario.com | Admin123! | Acceso total, gestión de usuarios |
| Gerente | gerente@inventario.com | Gerente123! | Productos, precios, almacenes, consignaciones, reportes |
| Operador | operador@inventario.com | Operador123! | Registro de movimientos y consignaciones |
| Consulta | consulta@inventario.com | Consulta123! | Solo lectura |

## 💰 Lógica de Precios

Cada producto maneja:

- `PrecioCosto` (opcional): costo de compra/fabricación
- `PrecioVentaMinorista` (obligatorio): precio de venta al por menor
- `PrecioVentaMayorista` (opcional): precio de venta al por mayor

Márgenes de ganancia:

- Margen Minorista: `((PrecioMinorista - Costo) / Costo) × 100`
- Margen Mayorista: `((PrecioMayorista - Costo) / Costo) × 100`
- Colores: verde ≥ 30 %, amarillo 15–29 %, rojo < 15 %, gris sin costo

Cada modificación de precios queda registrada en el historial (precios anteriores y nuevos, variación, motivo, fecha y usuario).

### Precio aplicado a los movimientos

El backend resuelve el precio con el valor **vigente** del producto (el activo en la tabla), sin confiar en el que envíe el cliente:

| Movimiento | Precio aplicado |
|---|---|
| Entrada | `PrecioCosto` actual; si no existe, `PrecioVentaMinorista` |
| Salida por venta | `PrecioVentaMinorista` o `PrecioVentaMayorista` actual, según el tipo de precio elegido |
| Salida por otros motivos | `PrecioCosto` actual; si no existe, `PrecioVentaMinorista` |
| Traslado | `PrecioCosto` actual; si no existe, `PrecioVentaMinorista` |
| Consignación | `PrecioVentaMinorista` actual al crear; venta y devolución posteriores conservan el precio pactado |

El formulario consulta el precio al seleccionar el producto y de nuevo al agregar la línea, por lo que refleja cambios hechos mientras la pantalla estaba abierta. El histórico conserva la fecha de cada cambio y el movimiento guarda una instantánea del precio aplicado.

## 🤝 Flujo de Consignaciones

1. Crear consignación: seleccionar almacén, ingresar vendedor y agregar productos
2. El sistema genera la salida automática del almacén
3. Registrar ventas producto por producto
4. Registrar devoluciones producto por producto
5. El sistema genera la entrada automática al almacén
6. Estados: Pendiente → Parcial → Completada

## 🔐 Permisos por Rol

| Módulo | Consulta | Operador | Gerente | Admin |
|---|:---:|:---:|:---:|:---:|
| Dashboard | ✅ | ✅ | ✅ | ✅ |
| Productos (ver) | ✅ | ✅ | ✅ | ✅ |
| Productos (crear/editar) | ❌ | ❌ | ✅ | ✅ |
| Productos (eliminar) | ❌ | ❌ | ❌ | ✅ |
| Cambiar precios | ❌ | ❌ | ✅ | ✅ |
| Movimientos (ver) | ✅ | ✅ | ✅ | ✅ |
| Movimientos (crear) | ❌ | ✅ | ✅ | ✅ |
| Traslados | ❌ | ❌ | ✅ | ✅ |
| Consignaciones (ver) | ✅ | ✅ | ✅ | ✅ |
| Consignaciones (gestionar) | ❌ | ✅ | ✅ | ✅ |
| Almacenes (ver) | ✅ | ✅ | ✅ | ✅ |
| Almacenes (gestionar) | ❌ | ❌ | ✅ | ✅ |
| Proveedores (ver) | ✅ | ✅ | ✅ | ✅ |
| Proveedores (gestionar) | ❌ | ❌ | ✅ | ✅ |
| Categorías/Unidades (gestionar) | ❌ | ❌ | ✅ | ✅ |
| Reportes/Gráficos | ✅ | ✅ | ✅ | ✅ |
| Usuarios | ❌ | ❌ | ❌ | ✅ |

## 🗄️ Base de Datos y Migraciones

La API inicializa la base de datos con `DatabaseInitializer`, que:

- Aplica las migraciones de EF Core pendientes.
- Si encuentra una base creada anteriormente con `EnsureCreated` (tablas sin `__EFMigrationsHistory`), registra el esquema actual como línea base para no recrear tablas existentes.

Las eliminaciones de productos, categorías, almacenes y proveedores son **bajas lógicas** (`Activo = false`), de modo que se conserva el historial de movimientos, precios y consignaciones.

Comandos útiles:

```bash
# Listar migraciones
dotnet ef migrations list --project InventarioWeb.Infrastructure --startup-project InventarioWeb.Api

# Crear una migración
dotnet ef migrations add NombreMigracion --project InventarioWeb.Infrastructure --startup-project InventarioWeb.Api

# Aplicar migraciones manualmente
dotnet ef database update --project InventarioWeb.Infrastructure --startup-project InventarioWeb.Api
```

## 🧪 Pruebas

El repositorio incluye un script de pruebas de humo que recorre autenticación, lecturas, CRUD, movimientos, consignaciones, permisos por rol, bajas lógicas y descargas de reportes:

```bash
# Con la API en ejecución y una base de datos de pruebas
pwsh ./scripts/smoke-test.ps1 -BaseUrl http://localhost:5242
```

También puedes indicar otras credenciales de administrador:

```bash
pwsh ./scripts/smoke-test.ps1 -BaseUrl http://localhost:5242 -AdminEmail admin@inventario.com -AdminPassword 'Admin123!'
```

El script crea sus propios registros con un prefijo único. Se recomienda ejecutarlo contra una base de datos vacía o de pruebas, no contra datos reales.

El flujo de integración continua (`.github/workflows/ci.yml`) compila la solución y ejecuta estas pruebas contra un servicio MySQL 8 en cada push o pull request a `master`.

## 📦 Publicación

```bash
dotnet publish InventarioWeb.Api -c Release -o ./publish/api
dotnet publish InventarioWeb.BlazorApp -c Release -o ./publish/blazor
```

## 📄 Licencia

MIT

## 📧 Contacto

Project Link: https://github.com/miguelcavada/InventarioWeb
