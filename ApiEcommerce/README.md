# 🛒 Ecommerce REST API — .NET 9

> API REST desarrollada como proyecto académico para demostrar el diseño e implementación de una arquitectura backend moderna en .NET 9.

[![.NET](https://img.shields.io/badge/.NET-9.0-purple?logo=dotnet)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-blue)](https://docs.microsoft.com/ef/)
[![SQLite](https://img.shields.io/badge/SQLite-3-lightblue?logo=sqlite)](https://sqlite.org/)
[![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-orange)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Docs-Swagger%20UI-green?logo=swagger)](https://swagger.io/)

---

## 📌 Descripción

API REST completa que simula el backend de una plataforma de comercio electrónico. Incluye gestión de productos por categorías, autenticación segura con JWT, sistema de roles (Admin/User), paginación, búsqueda de productos y subida de imágenes.

---

## 🏗️ Arquitectura y tecnologías

| Capa | Tecnología | Propósito |
|---|---|---|
| **Framework** | .NET 9 | Base del proyecto |
| **Base de datos** | SQLite + EF Core 9 | Persistencia de datos |
| **ORM** | Entity Framework Core | Migraciones y acceso a datos |
| **Identidad** | ASP.NET Core Identity | Gestión de usuarios y roles |
| **Autenticación** | JWT Bearer | Tokens de acceso seguros |
| **Mapeo de objetos** | Mapster | Transformación DTO ↔ Model |
| **Documentación** | Swagger / OpenAPI | Exploración interactiva de la API |
| **Versionado** | Asp.Versioning | Soporte para v1 y v2 de la API |
| **Arquitectura** | Repository Pattern | Separación de responsabilidades |

---

## 📁 Estructura del proyecto

```
ApiEcommerce/
├── Controllers/
│   ├── ProductsController.cs     # CRUD de productos
│   ├── UsersController.cs        # Gestión de usuarios
│   └── V1/
│       └── CatregoriesController.cs  # CRUD de categorías (v1)
├── Data/
│   ├── AplicationDbContext.cs    # Contexto de EF Core
│   └── DataSeeder.cs             # Datos iniciales de prueba
├── Mapping/
│   ├── CategoryProfile.cs        # Mapeos de Category con Mapster
│   ├── ProductProfile.cs         # Mapeos de Product con Mapster
│   └── UserProfile.cs            # Mapeos de User con Mapster
├── Migrations/                   # Migraciones de EF Core
├── Models/
│   ├── ApplicationUser.cs        # Entidad de usuario (Identity)
│   ├── Category.cs               # Entidad de categoría
│   ├── Product.cs                # Entidad de producto
│   └── Dtos/                     # DTOs de entrada/salida
├── Repository/
│   ├── IRepository/              # Interfaces del patrón Repository
│   ├── CategoryRepository.cs
│   ├── ProductRepository.cs
│   └── UserRepository.cs
├── Program.cs                    # Configuración y DI
├── docker-compose.yaml           # Orquestación original con SQL Server
└── README.md
```

---

## ▶️ Cómo ejecutar el proyecto

### Requisitos
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Pasos

```bash
# 1. Clona el repositorio
git clone https://github.com/TU_USUARIO/TU_REPO.git
cd ApiEcommerce

# 2. Aplica las migraciones (crea el archivo ecommerce.db)
dotnet ef database update

# 3. Arranca la API
dotnet run
```

Abre en el navegador: **http://localhost:5041/swagger**

> Al arrancar, el `DataSeeder` detecta que la base de datos está vacía y la puebla automáticamente con categorías, productos y usuarios de ejemplo. No necesitas hacer nada más.

---

## 🔐 Autenticación y credenciales de prueba

La API usa **JWT Bearer Token**. Ya hay usuarios de prueba creados automáticamente por el DataSeeder:

| Rol | Email | Contraseña |
|---|---|---|
| 🔴 Admin | `admin@admin.com` | `Admin123!` |
| 🔵 User | `user@user.com` | `User123!` |

### ¿Cómo autenticarse en Swagger?

1. Llama a **`POST /api/v1/Users/Login`** con las credenciales del Admin.
2. Copia el valor del campo `token` de la respuesta.
3. Haz clic en el botón **Authorize 🔒** (esquina superior derecha de Swagger).
4. Escribe: `Bearer <pega_aquí_el_token>` y haz clic en **Authorize**.

A partir de ese momento, todas las peticiones incluirán el token y podrás acceder a los endpoints protegidos.

> **Nota de seguridad:** Las credenciales y la `SecretKey` JWT se encuentran en `appsettings.json` directamente en el repositorio. Esto se ha hecho **intencionalmente por motivos académicos**, para que cualquier persona pueda clonar y ejecutar el proyecto sin ninguna configuración adicional. **En un entorno de producción real, este archivo nunca debe estar versionado** — las credenciales se gestionarían mediante variables de entorno, Azure Key Vault u otro sistema de secretos externos.

---

## 📋 Endpoints

### 👤 Usuarios — `/api/v1/Users`
| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| `POST` | `/api/v1/Users` | 🌍 Público | Registrar nuevo usuario |
| `POST` | `/api/v1/Users/Login` | 🌍 Público | Login y obtención de token JWT |
| `GET` | `/api/v1/Users` | 🔴 Admin | Listar todos los usuarios |
| `GET` | `/api/v1/Users/{id}` | 🔴 Admin | Obtener usuario por ID |

### 📦 Categorías — `/api/v1/Catregories`
| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| `GET` | `/api/v1/Catregories` | 🌍 Público | Listar todas las categorías |
| `GET` | `/api/v1/Catregories/{id}` | 🌍 Público | Obtener categoría por ID |
| `POST` | `/api/v1/Catregories` | 🔴 Admin | Crear categoría |
| `PATCH` | `/api/v1/Catregories/{id}` | 🔴 Admin | Actualizar categoría |
| `DELETE` | `/api/v1/Catregories/{id}` | 🔴 Admin | Eliminar categoría |

### 🛍️ Productos — `/api/v1/Products`
| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| `GET` | `/api/v1/Products` | 🌍 Público | Listar todos los productos |
| `GET` | `/api/v1/Products/{id}` | 🌍 Público | Obtener producto por ID |
| `GET` | `/api/v1/Products/Paged` | 🌍 Público | Productos paginados (`?pageNumber=1&pageSize=5`) |
| `GET` | `/api/v1/Products/searchProductByCategory/{id}` | 🌍 Público | Filtrar por categoría |
| `GET` | `/api/v1/Products/searchProductByNameDescription/{term}` | 🌍 Público | Buscar por nombre/descripción |
| `PATCH` | `/api/v1/Products/buyProduct/{name}/{qty}` | 🔴 Admin | Comprar (reduce stock) |
| `POST` | `/api/v1/Products` | 🔴 Admin | Crear producto (con imagen) |
| `PUT` | `/api/v1/Products/{id}` | 🔴 Admin | Actualizar producto |
| `DELETE` | `/api/v1/Products/{id}` | 🔴 Admin | Eliminar producto |

---

## 🗃️ Sobre la base de datos

El proyecto se desarrolló originalmente con **SQL Server 2022** en un contenedor Docker (puedes ver la configuración en `docker-compose.yaml` y las credenciales comentadas en `Program.cs`). Para facilitar que cualquier desarrollador pueda ejecutar la API sin necesidad de instalar Docker ni SQL Server, se migró a **SQLite**.

SQLite es una base de datos basada en un único archivo (`ecommerce.db`) que se genera automáticamente al ejecutar las migraciones. No requiere servidor ni configuración.

> En un proyecto real de producción se utilizaría **SQL Server** o **PostgreSQL**. El cambio entre motores de BD en EF Core es trivial: afecta únicamente al paquete NuGet y a una línea en `Program.cs`.

---

## 🐳 Docker (configuración original)

Aunque el proyecto ahora usa SQLite, el `docker-compose.yaml` permanece en el repositorio como referencia de la configuración original con SQL Server 2022:

```bash
# Levantar solo SQL Server con Docker
docker-compose up -d

# Ver logs
docker logs sqlserver2022 -f

# Apagar
docker-compose down
```

---

## 👤 Autor

**Juan Carlos** — Desarrollador .NET Junior  
🔗 [LinkedIn](https://www.linkedin.com/in/juan-carlos-rojas-jaimes-889a24357/) · 🐙 [GitHub](https://github.com/juancarlosr9907/Ecommerce-API-NET8)
