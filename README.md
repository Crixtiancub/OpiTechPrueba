# EduApoyos 🎓

**Sistema de Gestión de Apoyos Económicos Estudiantiles**  
Prueba Técnica — Desarrollador .NET Full Stack Senior/Semi Senior

---

## 🏗️ Arquitectura

Este proyecto implementa **Clean Architecture** con separación estricta de capas:

```
EduApoyos/
├── src/
│   ├── EduApoyos.Domain/          # Entidades, Enums, Interfaces de repositorios (sin dependencias)
│   ├── EduApoyos.Application/     # CQRS con MediatR, DTOs, Validaciones, Interfaces de servicios
│   ├── EduApoyos.Infrastructure/  # EF Core, Repositorios, Identity, JWT, Migrations, Seed
│   └── EduApoyos.Api/             # Controladores REST, Swagger, Middleware global de errores
├── tests/
│   ├── EduApoyos.Tests.Unit/      # xUnit + Moq — Handlers y Validadores
│   └── EduApoyos.Tests.Integration/ # xUnit + WebApplicationFactory — Endpoints
├── sql/
│   └── consultas_avanzadas.sql    # Consultas SQL avanzadas (CTEs, Window Functions, ROLLUP)
├── Dockerfile                     # Multi-stage build para producción
├── docker-compose.yml             # API + SQL Server
└── .github/workflows/ci.yml       # GitHub Actions CI/CD
```

---

## 🎯 Patrones de Diseño Implementados

| Patrón | Capa | Justificación |
|--------|------|---------------|
| **CQRS + MediatR** | Application | Separa escritura y lectura. Favorece SRP y extensibilidad (Open/Closed) |
| **Repository + Unit of Work** | Infrastructure/Domain | Desacopla persistencia del dominio. Facilita pruebas unitarias con Moq |
| **Pipeline Behavior (Decorator)** | Application | ValidationBehavior intercepta cada Command/Query antes del Handler para ejecutar FluentValidation automáticamente |
| **Factory Method (implícito en Seed)** | Infrastructure | Creación de datos de prueba consistentes |

---

## ✅ Requisitos Funcionales Cubiertos

- **RF-01** Autenticación JWT con roles (`Asesor` / `Estudiante`)
- **RF-02** Gestión de estudiantes (crear, listar paginado)
- **RF-03** Gestión de solicitudes (crear, listar con filtros, ver detalle)
- **RF-04** Cambio de estado con flujo controlado: `Pendiente → En Revisión → Aprobada/Rechazada`
- **RF-05** Historial de estado completo por solicitud
- **RF-06** Autorización por recurso (estudiantes solo ven sus propias solicitudes)

---

## 🔐 Seguridad

- Contraseñas hasheadas con **ASP.NET Core Identity `PasswordHasher`** (PBKDF2 + sal aleatoria)
- Tokens **JWT firmados** con `HmacSha256` con expiración configurable
- Middleware **ProblemDetails (RFC 7807)** para respuestas de error estandarizadas
- **Resource-Based Authorization**: validación programática en Application layer para acceso entre roles

---

## 🚀 Ejecución Local

### Requisitos previos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Opción A — Con Docker Compose (recomendado)

```bash
# Levantar API + SQL Server
docker-compose up -d

# La API estará disponible en:
# http://localhost:5000/swagger
```

### Opción B — Local con SQL Server existente

1. Actualizar la cadena de conexión en `src/EduApoyos.Api/appsettings.Development.json`

2. Aplicar migraciones:
```bash
dotnet ef database update \
  --project src/EduApoyos.Infrastructure \
  --startup-project src/EduApoyos.Api
```

3. Iniciar la API:
```bash
dotnet run --project src/EduApoyos.Api
```

4. Acceder a Swagger: `https://localhost:5001/swagger`

---

## 🧪 Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Solo pruebas unitarias con reporte de cobertura
dotnet test tests/EduApoyos.Tests.Unit \
  --collect:"XPlat Code Coverage"

# Solo pruebas de integración
dotnet test tests/EduApoyos.Tests.Integration
```

**Cobertura objetivo:** ≥ 70% en la capa `Application`

---

## 📝 Datos de Prueba (Seed)

Al iniciar la aplicación, se crean automáticamente:

| Tipo | Email | Contraseña |
|------|-------|------------|
| **Asesor** | `asesor@eduapoyos.com` | `Password123` |
| **Estudiante** | `estudiante@eduapoyos.com` | `Password123` |

---

## 🔌 Endpoints de la API

| Método | Ruta | Rol | Descripción |
|--------|------|-----|-------------|
| `POST` | `/api/auth/login` | Público | Autenticación, retorna JWT |
| `POST` | `/api/auth/register` | Público | Registro de usuario |
| `GET` | `/api/estudiantes` | Asesor | Listar estudiantes (paginado) |
| `POST` | `/api/estudiantes` | Asesor | Crear estudiante |
| `GET` | `/api/estudiantes/{id}/solicitudes` | Estudiante | Ver mis solicitudes |
| `GET` | `/api/solicitudes` | Asesor | Listar solicitudes con filtros |
| `POST` | `/api/solicitudes` | Asesor/Estudiante | Crear solicitud |
| `GET` | `/api/solicitudes/{id}` | Asesor/Estudiante | Detalle con historial |
| `PATCH` | `/api/solicitudes/{id}/estado` | Asesor | Cambiar estado |

---

## 🛠️ Stack Tecnológico

| Tecnología | Versión | Uso |
|------------|---------|-----|
| **.NET** | 10 | Runtime y SDK |
| **ASP.NET Core** | 10 | API REST |
| **Entity Framework Core** | 10 | ORM + Migraciones |
| **SQL Server** | 2022 | Base de datos relacional |
| **MediatR** | Latest | CQRS pipeline |
| **FluentValidation** | Latest | Validaciones de Commands |
| **JWT Bearer** | Latest | Autenticación stateless |
| **Swashbuckle** | 10 | Swagger UI |
| **xUnit** | Latest | Framework de pruebas |
| **Moq** | Latest | Mocking para pruebas unitarias |
| **Docker** | Latest | Contenerización |
| **GitHub Actions** | — | CI/CD pipeline |

---

## 💡 Decisiones de Arquitectura

### Por qué Clean Architecture
Permite que el **Dominio** y la **Aplicación** no dependan de ningún framework externo (EF Core, ASP.NET Identity, etc.). Esto garantiza que las reglas de negocio sean testeables de forma pura, sin necesidad de base de datos ni servidor HTTP.

### Por qué CQRS con MediatR
Simplifica el mantenimiento al separar la escritura (Commands) de la lectura (Queries). Permite aplicar cross-cutting concerns (logging, validación, caching) de forma transversal sin contaminar los handlers con lógica repetitiva.

### Por qué Repository + Unit of Work
El patrón de Repositorio abstrae el ORM y permite mockear el acceso a datos en pruebas unitarias. El Unit of Work agrupa operaciones en una sola transacción, garantizando consistencia (ej: crear Usuario + Estudiante en una sola operación).

### Por qué no usar ASP.NET Core Identity completo
Se optó por usar únicamente **IPasswordHasher** de Identity (para hashing seguro de contraseñas) y generar los tokens JWT manualmente. Esto evita la dependencia de las tablas de ASP.NET Identity (`AspNetUsers`, `AspNetRoles`, etc.) que no son necesarias dado el modelo de datos propio del dominio.
