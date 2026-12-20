# Gestión de hoteles

Aplicación web para consultar, buscar y calificar una cadena de hoteles, con un panel de administración para gestionarlos (crear, listar, editar y eliminar).

## Funcionalidades

**Usuario (público)**
- Landing page con introducción a la cadena de hoteles.
- Listado de todos los hoteles activos.
- Búsqueda por **nombre** y filtro por **calificación mínima**.
- Vista adaptada a móvil.

**Administrador**
- Path del menu administrador /admin
- Crear, listar, editar y eliminar hoteles (eliminación lógica).
- Carga de una imagen por hotel (máximo 400 KB).

## Tecnologías

| Capa | Tecnología |
|---|---|
| Frontend | Angular 22, componentes standalone, CSS, Tailwind, Bootstrap, Primeng |
| Backend | .NET 10, ASP.NET Core Web API |
| Acceso a datos | Entity Framework Core 9.0.0 + Pomelo.EntityFrameworkCore.MySql 9.0.0 |
| Base de datos | MySQL 8 (esquema `hotel`) |
| Tipografías | Fraunces (títulos) e Inter (texto) |

## Estructura del repositorio

```
hoteles/
├── README.md
├── .gitignore
├── database/
│   ├── 01_schema.sql           # esquema, usuario y tabla
│   └── 02_seed.sql             # datos de prueba
├── backend/
│   └── TechTest/
│       ├── Controllers/        # recibe la petición y valida con el escudo
│       ├── Business/           # lógica de negocio
│       ├── Repositories/       # acceso a datos y transacciones
│       ├── Data/ Models/       # entidades y DbContext (scaffold)
│       ├── Dto/ Mappers/ Validators/
│       ├── appsettings.json
│       └── appsettings.Development.json
└── frontend/
    ├── src/environments/
    └── src/app/ (core, shared, layouts, features)
```

## Requisitos previos

- SDK de .NET 10
- Node.js 24 y Angular CLI 22
- MySQL 8 (o Docker)
- Herramienta de EF Core, solo si vas a regenerar el modelo: `dotnet tool install --global dotnet-ef --version 9.0.0`

## Puesta en marcha

### 1. Base de datos

Con MySQL instalado:

```bash
mysql -u root -p < database/01_schema.sql
mysql -u root -p < database/02_seed.sql

El script crea el esquema `hotel` y el usuario de la aplicación `techtest` con permisos solo sobre ese esquema. Es el usuario indicado por el ejercicio; en un entorno real debe cambiarse.

### 2. Backend

```bash
cd backend/TechTest
dotnet restore
dotnet run
```

La API queda disponible en https://localhost:4200].

### 3. Frontend

```bash
cd frontend
npm install
ng serve
```

La aplicación queda disponible en `http://localhost:4200`.

## Configuración por entorno

El mismo código se comporta distinto en desarrollo y producción, sin editar archivos a mano.

### Backend

.NET selecciona el archivo de configuración según la variable `ASPNETCORE_ENVIRONMENT`.

| Archivo | Uso |
|---|---|
| `launchSettings.json` | Cadena de conexión local, CORS hacia `localhost:4200`, logs detallados |
| Variables de entorno | Producción: reemplazan cualquier valor de los archivos |

Variables de producción (el doble guion bajo equivale a los dos puntos de la jerarquía JSON):

| Variable | Descripción |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Cadena de conexión a MySQL, por ejemplo `Server=...;Port=3306;Database=hotel;Uid=...;Pwd=...;` |
| `Cors__AllowedOrigins__0` | Origen permitido del frontend, por ejemplo `https://mi-sitio.com` |

### Frontend

| Archivo | Uso |
|---|---|
| `src/environments/environment.ts` | Desarrollo: `apiUrl: '/api/hotel'` |
| `src/environments/environment.prod.ts` | Producción: URL pública de la API |

Para generar la versión de producción: `ng build`.

## API

Ruta base: `/api/hotel`

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/hotel?nombre=sol&calificacion=4.5` | Lista hoteles activos. Ambos filtros son opcionales y combinables. |
| POST | `/api/hotel` | Crea un hotel. |
| PUT | `/api/hotel` | Edita un hotel. |

Notas de uso:
- `calificacion` usa **punto decimal** (`4.5`) y se interpreta como calificación **mínima** (`>=`). Debe estar entre 0 y 5.
- `nombre` busca por coincidencia parcial y no distingue mayúsculas.

Ejemplo de cuerpo:

```json
{
  "nombre": "Hotel Sol Caribe",
  "ciudad": "Cartagena",
  "pais": "Colombia",
  "direccion": "Calle 10 # 5-20, Bocagrande",
  "telefono": "+57 605 555 1234",
  "email": "reservas@solcaribe.com",
  "calificacion": 4.5,
  "precioNoche": 320000.00,
  "descripcion": "Hotel frente al mar con piscina y desayuno incluido."
}
```

Respuesta estándar: objeto `Response` con código, mensaje y datos (`0` = correcto, `1` = datos inválidos).

## Validación y sanitización

Una clase "escudo" (`Shield`) procesa cada `HotelDto` antes de llegar a la capa de negocio:

1. **Sanitiza:** elimina etiquetas HTML y scripts, decodifica entidades, quita caracteres de control e invisibles, normaliza Unicode y espacios, y limpia el teléfono y el email.
2. **Valida:** campos obligatorios (`nombre`, `ciudad`, `pais`), longitudes máximas, listas de caracteres permitidos, formato de email, calificación entre 0 y 5 con un decimal, estrellas entre 1 y 5, precio con máximo dos decimales y no negativo, e imagen de máximo 400 KB.
3. **Protege campos del servidor:** ignora lo que envíe el cliente en  `CreatedAt`, `UpdatedAt`, y fuerza `Activo = true` al crear.

La imagen se valida por sus primeros bytes (JPG, PNG o WebP) y no por la extensión ni por el `Content-Type` declarado.

La defensa contra inyección SQL no depende de la sanitización: Entity Framework Core parametriza todas las consultas.

## Base de datos

Tabla principal (`hoteles`, `tb_hotel):

| Columna | Tipo | Notas |
|---|---|---|
| `id` | INT, PK, autoincremental | |
| `nombre`, `ciudad`, `pais` | VARCHAR | Obligatorios |
| `direccion`, `telefono`, `email` | VARCHAR | Opcionales |
| `calificacion` | DECIMAL(2,1) | 0 a 5 |
| `precio_noche` | DECIMAL(10,2) | |
| `descripcion` | TEXT | |
| `imagen`, `imagen_tipo` | VARCHAR, VARCHAR | Imagen guardada en la base de datos (máx. 400 KB) |
| `activo` | BOOLEAN | Borrado lógico |
| `created_at`, `updated_at` | TIMESTAMP | |

Índices en `nombre` y `calificacion`, que son las columnas usadas por los filtros. El listado proyecta solo las columnas necesarias (sin la imagen) para no cargar los binarios.

Para regenerar el modelo a partir de la base de datos:

```bash
cd backend/TechTest
dotnet ef dbcontext scaffold "Server=localhost;Port=3306;Database=hotel;Uid=techtest;Pwd=TechTest;" Pomelo.EntityFrameworkCore.MySql --output-dir Data --context-dir Data --context MiDbContext --force --no-onconfiguring
```

## Autor

`Carlos Duque - obiduque19@hotmail.com`
