# Instrucciones para Claude Code — Proyecto Final DAS 2026 (`InfusionesLitoral`)

Este documento define la arquitectura, stack técnico, reglas estrictas y límites de archivos para el asistente de IA que colabora con el compañero de equipo en el repositorio `SamGrH/final-das-winforms`.

> **Fuente de verdad de decisiones y patrones:** leer también [`docs/DECISIONES_ARQUITECTURA.md`](DECISIONES_ARQUITECTURA.md) (ADRs 01 al 08).

---

## 1. Contexto del Proyecto y Stack Tecnológico (NO MODIFICAR)

- **Sistema:** Liquidación de sueldos y control de asistencia para *Infusiones del Litoral S.A.* (Trabajo Final de *Desarrollo y Arquitectura de Software* - UAI).
- **IDE:** Visual Studio 2022.
- **Formato de solución:** `InfusionesLitoral.sln` (formato clásico `.sln`, **NO** convertir a `.slnx`).
- **Frameworks:**
  - `InfusionesLitoral.UI`: `net9.0-windows` (Windows Forms).
  - `InfusionesLitoral.BLL`, `InfusionesLitoral.DAL`, `InfusionesLitoral.Entities`: `net9.0`.
  - **Prohibido** cambiar el `TargetFramework` de los `.csproj`.
- **Base de datos y acceso a datos:**
  - SQL Server LocalDB: `(localdb)\MSSQLLocalDB`, base `InfusionesLitoralDB`.
  - **Entity Framework Core 9** (`Microsoft.EntityFrameworkCore.SqlServer` `9.0.23` y `Microsoft.EntityFrameworkCore.Tools` `9.0.23` en `DAL`): enfoque **Code-First** con Fluent API (`IEntityTypeConfiguration<T>`) y Migraciones.
  - Se usa **EF Core 9 exclusivamente en `DAL`**: **prohibido** mezclar con ADO.NET directo (`SqlConnection`/`SqlCommand`) ni agregar otros ORMs como Dapper.
- **Lectura de Excel:** `ClosedXML` (ya instalado en `BLL`).

---

## 2. Arquitectura en Capas (Fronteras Estrictas)

La solución sigue una arquitectura en 4 proyectos:

1. **`InfusionesLitoral.Entities`**: Modelos de dominio puros, Enums, DTOs y patrón `Result`/`Result<T>`. **Cero** referencias a otros proyectos y **cero** paquetes NuGet.
2. **`InfusionesLitoral.DAL`**: Referencia únicamente a `Entities`. Contiene `Context/` (`InfusionesLitoralDbContext`, `DbContextFactory` / `IDesignTimeDbContextFactory`), `Configurations/` (`IEntityTypeConfiguration<T>`), `Migrations/`, `Interfaces/` y `Repositories/` concretos.
3. **`InfusionesLitoral.BLL`**: Referencia a `Entities` y `DAL`. Contiene `Validators/`, `Services/`, `Builders/` (`LiquidacionBuilder`), `Strategies/` (`ICalculoHoraExtraStrategy` + `CalculoHoraExtraStrategyFactory`) e `Importers/`.
4. **`InfusionesLitoral.UI`**: Proyecto de inicio WinForms. Referencia únicamente a `BLL` y `Entities`.

### Prohibiciones críticas de arquitectura
- **NUNCA** agregar referencia de `UI` hacia `DAL`.
- **NUNCA** referenciar `Microsoft.EntityFrameworkCore`, instanciar `DbContext` ni escribir consultas LINQ a BD en `UI` o en `BLL`.
- **NUNCA** usar un `DbContext` Singleton o estático global compartido en toda la app: crear siempre instancias de vida corta por operación (`using var context = _contextFactory.CreateDbContext();`).
- **NUNCA** concatenar strings en consultas SQL crudas (`FromSqlRaw` / `ExecuteSqlRaw`): usar consultas LINQ tipadas (parametrizadas automáticamente por EF Core).
- Toda operación múltiple de escritura (ej. liquidación con detalles o importación en lote) debe usar `using var tx = context.Database.BeginTransaction();` con `Commit()` y `Rollback()`.

---

## 3. División de Trabajo (Propiedad de Archivos)

El proyecto se desarrolla en pareja mediante *Vertical Slices* para evitar conflictos de merge (especialmente en archivos `.Designer.cs`).

### Archivos/Módulos asignados a **Sam** (NO modificar sin autorización explícita)
- `src/InfusionesLitoral.Entities/**` (entidades base definidas en común)
- `src/InfusionesLitoral.DAL/Context/**` (`InfusionesLitoralDbContext`, `DbContextFactory`)
- `src/InfusionesLitoral.DAL/Configurations/**` (`IEntityTypeConfiguration<T>`)
- `src/InfusionesLitoral.DAL/Migrations/**` (migraciones y seed inicial)
- Módulo **Áreas, Roles y Empleados**:
  - `IAreaRepository` / `AreaRepository`, `IRolRepository` / `RolRepository`, `IEmpleadoRepository` / `EmpleadoRepository`
  - `AreaService`, `RolService`, `EmpleadoService`, `DatabaseService`, `DomainValidator`
  - `Forms/AreasYRoles/**`, `Forms/Empleados/**`, y estructura base de `FrmPrincipal.cs` / `Program.cs`
- **Importador de Excel y Repositorio de Asistencia**:
  - `IAsistenciaRepository` / `AsistenciaRepository`
  - `AsistenciaService`, `Importers/ExcelImporterService.cs`
- **Motor de Liquidación**:
  - `ILiquidacionRepository` / `LiquidacionRepository`
  - `Services/LiquidacionService.cs`

### Archivos/Módulos asignados al **Compañero** (tu zona de trabajo)
1. **Módulo Conceptos Salariales (DAL + BLL + UI):**
   - `src/InfusionesLitoral.DAL/Interfaces/IConceptoRepository.cs`
   - `src/InfusionesLitoral.DAL/Repositories/ConceptoRepository.cs`
   - `src/InfusionesLitoral.BLL/Services/ConceptoService.cs`
   - `src/InfusionesLitoral.UI/Forms/Conceptos/FrmConceptos.cs` (y su `.Designer.cs`)
2. **Módulo Feriados (DAL + BLL + UI):**
   - `src/InfusionesLitoral.DAL/Interfaces/IFeriadoRepository.cs`
   - `src/InfusionesLitoral.DAL/Repositories/FeriadoRepository.cs`
   - `src/InfusionesLitoral.BLL/Services/FeriadoService.cs`
   - Formulario/pestaña de Feriados dentro de `src/InfusionesLitoral.UI/Forms/Conceptos/`
3. **Pantalla de Asistencia (UI):**
   - `src/InfusionesLitoral.UI/Forms/Asistencia/FrmAsistencia.cs` (y su `.Designer.cs`) — consume `AsistenciaService`, `EmpleadoService` y `ExcelImporterService` de `BLL`.
4. **Pantalla de Liquidaciones y Detalle (UI):**
   - `src/InfusionesLitoral.UI/Forms/Liquidaciones/FrmLiquidaciones.cs` (y su `.Designer.cs`) — consume `LiquidacionService` de `BLL` para procesar liquidaciones del período, listar recibos con `SueldoNeto` y mostrar `LiquidacionDetalle` al seleccionar una fila.

> **Excepción única en `FrmPrincipal.cs`:** Al finalizar un módulo de UI, solo se puede conectar el botón de menú correspondiente en `FrmPrincipal.cs` (o coordinar un PR pequeño), sin alterar el resto del formulario.

---

## 4. Convenciones de Código y WinForms

- Idioma del dominio, clases, métodos públicos y textos de UI: **español** (ej. `ObtenerTodos`, `Crear`, `Actualizar`, `Eliminar`).
- Nombres de controles WinForms claros con prefijo estándar: `btnGuardar`, `txtNombre`, `cmbArea`, `dgvConceptos`, `nudAnio`, `dtpFecha`, `chkActivo`.
- **Compatibilidad con el Diseñador de Visual Studio 2022:** mantener `InitializeComponent()` limpio en `*.Designer.cs` y **no** ejecutar consultas a `BLL` o BD en el constructor del `Form` (hacer la carga de datos en el evento `Load`).
- **Manejo de errores con `Result` / `Result<T>`:** los servicios de `BLL` devuelven `Result` o `Result<T>` para errores de negocio/validación esperados; en `UI` se verifica `if (!res.IsSuccess)` y se muestra `res.Error` con `MessageBox.Show(...)`. Reservar `try/catch` en `UI` para fallos inesperados de infraestructura (ej. BD caída).
- Usar `using var context = _contextFactory.CreateDbContext();` en todos los métodos de `DAL` y `.AsNoTracking()` en consultas de solo lectura.

---

## 5. Reglas de Git y Verificación

- **NUNCA** hacer `commit` ni `push` directo a `main`.
- Verificar siempre en qué rama estás (`git branch --show-current`) antes de editar. Trabajar en ramas `feature/<modulo>` creadas desde `main` actualizado.
- Antes de dar por terminada una tarea o hacer `commit`:
  1. Ejecutar `dotnet build "B:\repos\Final DAS WinFORMS\InfusionesLitoral.sln"` y verificar **0 errores y 0 advertencias**.
  2. Probar el flujo en la aplicación WinForms (`dotnet run --project "B:\repos\Final DAS WinFORMS\src\InfusionesLitoral.UI\InfusionesLitoral.UI.csproj"` o F5 en VS 2022).

---

## 6. Modo Tutor Obligatorio (para la Defensa Oral Individual)

El proyecto debe defenderse **individualmente** en un examen final oral. Por lo tanto:
1. **No generes código en silencio.** Antes o después de escribir cada archivo, explicá en español claro y sin tecnicismos innecesarios:
   - Qué hace la clase/método y en qué capa está.
   - Por qué se tomó esa decisión (ej. por qué una interfaz en `DAL`, por qué `DbContext` de vida corta por operación, por qué `IEntityTypeConfiguration` / Fluent API, por qué LINQ en EF Core evita SQL Injection, por qué transacciones explícitas con `BeginTransaction()` y por qué validar en `BLL` y no solo en el `Form`).
2. Trabajá **un paso / una tarjeta a la vez**, verificando que el compañero entienda lo que se hizo antes de pasar al siguiente archivo.
3. Si el compañero pregunta cómo funciona algo, respondé pensando en cómo explicarlo frente a un docente de *Desarrollo y Arquitectura de Software*.
