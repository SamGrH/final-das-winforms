<div align="center">

# 🧉 Infusiones del Litoral S.A.
### Sistema de Liquidación de Sueldos y Control de Asistencia

Trabajo Final de **Desarrollo y Arquitectura de Software (DAS)** — Universidad Abierta Interamericana (UAI), 2026.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![EF Core 9](https://img.shields.io/badge/EF%20Core-9.0.23-512BD4?style=for-the-badge&logo=nuget&logoColor=white)
![SQL Server LocalDB](https://img.shields.io/badge/DB-SQL%20Server%20LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![ClosedXML](https://img.shields.io/badge/Excel-ClosedXML%200.105.1-217346?style=for-the-badge&logo=microsoftexcel&logoColor=white)

</div>

---

Aplicación de escritorio en **.NET 9 (Windows Forms)** para gestionar la estructura organizacional, el control de asistencia desde planillas Excel y la liquidación mensual de sueldos de *Infusiones del Litoral S.A.*

## Tabla de Contenidos

- [Arquitectura en 4 Capas](#arquitectura-en-4-capas)
- [Patrones de Diseño Aplicados](#patrones-de-diseño-aplicados)
- [Módulos y Reglas de Negocio](#módulos-y-reglas-de-negocio)
- [Capturas de Pantalla](#capturas-de-pantalla)
- [Estructura del Repositorio](#estructura-del-repositorio)
- [Requisitos y Ejecución](#requisitos-y-ejecución)
- [Documentación Adicional](#documentación-adicional)
- [Autores](#autores)

---

## Arquitectura en 4 Capas

La solución (`InfusionesLitoral.sln`) separa estrictamente responsabilidades entre proyectos, evitando que la capa de presentación conozca detalles de persistencia:

```mermaid
flowchart TD
    UI["InfusionesLitoral.UI<br/>(WinForms · net9.0-windows)"]
    BLL["InfusionesLitoral.BLL<br/>(Servicios · Builder · Strategy · ClosedXML)"]
    DAL["InfusionesLitoral.DAL<br/>(EF Core 9 · DbContextFactory · Repositorios)"]
    ENT["InfusionesLitoral.Entities<br/>(Modelos · Enums · DTOs · Result)"]
    DB[("SQL Server LocalDB<br/>InfusionesLitoralDB")]
    XLS["Registros.xlsx"]

    UI -->|llama servicios| BLL
    UI -.->|usa DTOs y Result| ENT
    BLL -->|interfaces I*Repository| DAL
    BLL -->|valida y construye| ENT
    BLL -->|lee fichadas| XLS
    DAL -->|mapea entidades| ENT
    DAL -->|EF Core Code-First| DB
```

- **`UI`** solo referencia a `BLL` y `Entities` (no instancia `DbContext` ni usa Entity Framework).
- **`BLL`** encapsula la lógica de negocio, validaciones (`DomainValidator`) y cálculo de asistencia/sueldos, comunicándose con `DAL` a través de interfaces de repositorio.
- **`DAL`** implementa repositorios concretos por agregado con contextos de vida corta (`DbContextFactory`) y `.AsNoTracking()` en lecturas.
- **`Entities`** no posee dependencias externas.

---

## Patrones de Diseño Aplicados

| Patrón | Implementación | Propósito |
|---|---|---|
| **Repository + Factory** | `I*Repository` / `DbContextFactory` | Desacoplar EF Core de `BLL` y crear `DbContext` de vida corta por operación. |
| **Result Pattern** | `Result` / `Result<T>` | Manejar errores de validación y reglas de negocio esperadas sin usar excepciones como control de flujo. |
| **Builder** | `LiquidacionBuilder` | Ensamblar paso a paso cada `Liquidacion` con sus `LiquidacionDetalle` garantizando consistencia del `SueldoNeto`. |
| **Strategy + Factory** | `ICalculoHoraExtraStrategy` + `CalculoHoraExtraStrategyFactory` | Calcular horas extras al **+50%** (días hábiles) o **+100%** (fines de semana y feriados) cumpliendo Open/Closed. |
| **Transacciones explícitas** | `Database.BeginTransaction()` | Garantizar atomicidad en importaciones en lote y generación de liquidaciones mensuales. |

---

## Módulos y Reglas de Negocio

- **Áreas y Roles (`FrmAreasYRoles`):** ABM de áreas y roles con sueldo base, permitiendo roles homónimos en distintas áreas e integridad referencial compuesta `(RolId, AreaId)`.
- **Empleados (`FrmEmpleados`):** Gestión de legajos, DNI, datos personales, área, rol y estado activo/inactivo.
- **Conceptos Salariales y Feriados (`FrmConceptos`):** Administración de adicionales y deducciones (fijos o porcentuales) y calendario de feriados utilizado para el cálculo de horas extras.
- **Control de Asistencia (`FrmAsistencia`):** Importación masiva desde `Registros.xlsx` mediante `ExcelImporterService` (`ClosedXML`), detección de llegadas tarde y cómputo de horas trabajadas y extras.
- **Liquidación de Sueldos (`FrmLiquidaciones`):** Generación mensual por período (año/mes) con validación de duplicados por `(EmpleadoId, Anio, Mes)`, detalle completo de haberes, horas extras, deducciones y descuentos por demora.

<details>
<summary><b>Ver reglas de cálculo y validaciones de dominio</b></summary>

- **Valor hora normal:** `SueldoBase / 200`
- **Horas extras (después de las 17:00 hs):**
  - Lunes a viernes hábiles: **+50%** (`HoraNormal * 1.5`) mediante `HoraExtraDiaHabilStrategy`
  - Sábados, domingos y feriados: **+100%** (`HoraNormal * 2.0`) mediante `HoraExtraNoHabilStrategy`
- **Conceptos salariales:** aplican globalmente si están activos (`Activo = true`), pudiendo ser `Fijo` o `Porcentaje` sobre el `SueldoBase`.
- **Integridad en BD + BLL:**
  - Un rol pertenece a un área y cada empleado tiene clave foránea compuesta `(RolId, AreaId)` hacia `Roles(Id, AreaId)`.
  - Índice único `(EmpleadoId, Anio, Mes)` en `Liquidaciones` para evitar liquidaciones duplicadas en el mismo período.

</details>

---

## Capturas de Pantalla

### Liquidación de Sueldos y Detalle de Recibo
![Liquidaciones](docs/assets/05-liquidaciones.png)

### Control de Asistencia (Importación desde Excel)
![Asistencia](docs/assets/04-asistencia.png)

<details>
<summary><b>Ver el resto de los módulos (Áreas y Roles, Empleados, Conceptos y Feriados)</b></summary>

#### Áreas y Roles
![Áreas y Roles](docs/assets/01-areas-roles.png)

#### Empleados
![Empleados](docs/assets/02-empleados.png)

#### Conceptos Salariales y Feriados
![Conceptos y Feriados](docs/assets/03-conceptos-feriados.png)

</details>

---

## Estructura del Repositorio

```text
├── src/
│   ├── InfusionesLitoral.Entities/   # Modelos, Enums, DTOs y Result
│   ├── InfusionesLitoral.DAL/        # DbContext, Configuraciones Fluent API, Migraciones y Repositorios
│   ├── InfusionesLitoral.BLL/        # Servicios, Builders, Strategies, Importers y Validators
│   └── InfusionesLitoral.UI/         # Formularios WinForms y punto de entrada (Program.cs)
├── docs/                             # ADRs y documentación de arquitectura
├── Registros.xlsx                    # Archivo de ejemplo para importación de asistencia
└── InfusionesLitoral.sln             # Solución clásica de Visual Studio / .NET
```

---

## Requisitos y Ejecución

### Prerrequisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (Windows)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)

### Pasos para ejecutar

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/SamGrH/final-das-winforms.git
   cd final-das-winforms
   ```
2. Compilar la solución:
   ```bash
   dotnet build InfusionesLitoral.sln
   ```
3. Ejecutar la aplicación:
   ```bash
   dotnet run --project src/InfusionesLitoral.UI
   ```

> [!NOTE]
> Al iniciar, `DatabaseService` ejecuta automáticamente `context.Database.Migrate()` sobre `InfusionesLitoralDB` y carga los datos iniciales de Áreas y Roles si la base está vacía.

> [!TIP]
> Podés sobreescribir la cadena de conexión sin modificar código definiendo la variable de entorno `INFUSIONES_LITORAL_CS`.

---

## Documentación Adicional

- [Decisiones de Arquitectura (ADRs)](docs/DECISIONES_ARQUITECTURA.md)

---

## Autores

- **Samuel Abdias Grehuello** — [@SamGrH](https://github.com/SamGrH)
- **Juan Pardel** — [@Pardeljuan](https://github.com/Pardeljuan)
