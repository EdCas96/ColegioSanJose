# 🎓 Sistema de Gestión de Expedientes Académicos - Colegio San José

Proyecto desarrollado en **ASP.NET Core MVC** con **Entity Framework Core** para la gestión integral de alumnos, materias y expedientes académicos del *Colegio San José*.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?style=flat-square&logo=.net)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoft-sql-server)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=flat-square&logo=bootstrap)

---

## Descripción general

El sistema permite administrar la información de los alumnos y las materias que ofrece la institución, además de mantener un registro digital de las calificaciones obtenidas en cada asignatura.

A través de una interfaz web intuitiva y responsiva, se pueden realizar operaciones **CRUD (Crear, Leer, Actualizar, Eliminar)** sobre:

- **Alumnos**  
- **Materias**  
- **Expedientes** (relación muchos a muchos entre Alumnos y Materias)

El sistema incluye una sección adicional de **Promedios**, con gráficos estadísticos que muestran el rendimiento promedio por alumno.

---

## Tecnologías utilizadas

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **ASP.NET Core MVC** | 8.0 | Framework web principal |
| **Entity Framework Core** | Latest | ORM para acceso a datos |
| **SQL Server** | - | Base de datos relacional |
| **Bootstrap** | 5 | Framework CSS para interfaz responsiva |
| **Chart.js** | Latest | Visualización de gráficos estadísticos |
| **Visual Studio** | 2022 | IDE de desarrollo |
| **SSMS** | 21 | Administración de base de datos |

---

## Estructura de la Base de Datos

### Modelo Entidad-Relación

```
┌─────────────┐         ┌──────────────┐         ┌─────────────┐
│   Alumnos   │────────<│  Expedientes │>────────│   Materias  │
└─────────────┘         └──────────────┘         └─────────────┘
```

### Tablas Principales

#### **Tabla: Alumnos**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `AlumnoId` | `int` | Identificador único (PK) |
| `Nombre` | `string` | Nombre del estudiante |
| `Apellido` | `string` | Apellido del estudiante |
| `FechaNacimiento` | `DateTime` | Fecha de nacimiento |
| `Grado` | `string` | Grado o nivel académico |

#### **Tabla: Materias**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `MateriaId` | `int` | Identificador único (PK) |
| `NombreMateria` | `string` | Nombre de la asignatura |
| `Docente` | `string` | Profesor responsable |

#### **Tabla: Expedientes**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `ExpedienteId` | `int` | Identificador único (PK) |
| `AlumnoId` | `int` | Referencia al alumno (FK) |
| `MateriaId` | `int` | Referencia a la materia (FK) |
| `NotaFinal` | `decimal` | Calificación obtenida |
| `Observaciones` | `string` | Comentarios del docente |

### Relaciones

- Un alumno puede tener **muchos expedientes**
- Una materia puede tener **muchos expedientes**
- La tabla **Expedientes** actúa como entidad intermedia (relación muchos a muchos)
- **Eliminación en cascada**: Al eliminar un alumno o materia, se eliminan sus expedientes relacionados

---

## Funcionalidades Implementadas

### Gestión de Alumnos
- Registrar nuevos alumnos
- Editar información de alumnos existentes
- Eliminar alumnos
- Consultar y listar todos los alumnos
- Ver detalles individuales

### Gestión de Materias
- Crear nuevas materias
- Modificar materias existentes
- Eliminar materias
- Asignar docente responsable
- Listar todas las materias disponibles

### Gestión de Expedientes
- Asociar alumnos con materias
- Registrar notas finales
- Agregar observaciones del docente
- Editar registros académicos
- Eliminar expedientes

### Reportes de Promedios
- Promedio general por alumno (agrupando expedientes)
- Tabla comparativa de rendimiento estudiantil
- Gráficos estadísticos interactivos con **Chart.js**:
  - **Gráfico de Barras**: Promedio de notas por alumno
  - **Gráfico de Pastel**: Distribución porcentual de promedios
  - **Gráfico de Línea**: Promedios ordenados de mayor a menor

---

## Instrucciones de ejecución

### Requisitos Previos

- .NET 8.0 SDK o superior
- SQL Server (LocalDB o instancia completa)
- Visual Studio 2022 (recomendado) o VS Code
- SQL Server Management Studio (opcional)

### Pasos para Ejecutar

#### Clonar el repositorio

```bash
git clone https://github.com/tu-usuario/colegio-sanjose.git
cd colegio-sanjose
```

#### Configurar la Cadena de Conexión

Edita el archivo `appsettings.json` y ajusta la cadena de conexión según el entorno:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GestionExpedientesDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

#### Aplicar migraciones y crear la Base de datos

**Desde la Consola del Administrador de Paquetes en Visual Studio:**

```powershell
Add-Migration InitialCreate
Update-Database
```

**Desde la terminal:**

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### Ejecutar el Proyecto

**Desde Visual Studio:**
- Presiona `F5` (con depuración) o `Ctrl + F5` (sin depuración)

**Desde la terminal:**

```bash
dotnet run
```

####  Abrir en el Navegador

El proyecto se abrirá automáticamente en:
- **HTTPS**: `https://localhost:xxxx`

---

## Licencia

Este proyecto se distribuye bajo la licencia **MIT**, por lo que puede ser utilizado con fines educativos o de práctica profesional.