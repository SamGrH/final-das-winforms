# Guía de Estudio y Defensa Oral — `InfusionesLitoral` (Final DAS 2026)

Esta guía está pensada para **ambos integrantes** del equipo. Como la defensa oral es **individual**, cada uno tiene que poder explicar tanto la parte que programó como la de su compañero.

> **Cómo usarla:** cada parte tiene una **mini-teoría** (el concepto general de arquitectura/diseño), **dónde está en nuestro código** (clases reales del proyecto) y **cómo responderlo en 2–3 líneas** frente al docente.

---

## Parte 1 — Arquitectura en 4 Capas, DIP, Thin UI, DTOs y Patrón `Result<T>`

### Mini-teoría
1. **Arquitectura en Capas (Separation of Concerns / SRP):** dividir el sistema en capas con una única responsabilidad evita el código espagueti donde un botón de WinForms abre conexiones SQL, valida reglas de negocio y calcula sueldos todo junto.
2. **Inversión de Dependencias (DIP — la "D" de SOLID):** las capas de alto nivel (`BLL`) no deben depender de detalles de implementación concretos (`DbContext`, EF Core), sino de **abstracciones (interfaces)**.
3. **Thin UI (Capa de presentación delgada):** los formularios solo muestran datos, capturan eventos del usuario y delegan todo a `BLL`.
4. **DTOs (Data Transfer Objects):** objetos planos para transportar datos entre capas sin exponer las entidades de base de datos ni sus colecciones de navegación.
5. **Patrón `Result` / `Result<T>`:** representar errores esperados del negocio (legajo duplicado, período ya liquidado, rol de otra área) como un valor de retorno (`IsSuccess`, `Error`, `Value`), reservando `throw` / `try-catch` únicamente para fallos inesperados de infraestructura (BD caída, archivo bloqueado).

### Dónde está en nuestro código
- **`InfusionesLitoral.Entities` (`net9.0`):**
  - Modelos de dominio (`Models/`), `Enums/` (arrancando en `= 1`), `Common/Result.cs`, y `DTOs/` (`AreaDto`, `RolDto`, `EmpleadoDto`, `ImportacionResultado`, `EstadoPeriodoLiquidacionDto`).
  - **Cero** referencias a otros proyectos y **cero** paquetes NuGet.
- **`InfusionesLitoral.DAL` (`net9.0`):**
  - Referencia únicamente a `Entities`. Contiene `Context/`, `Configurations/`, `Migrations/`, `Interfaces/` y `Repositories/` concretos.
- **`InfusionesLitoral.BLL` (`net9.0`):**
  - Referencia a `Entities` y `DAL`. Contiene `Validators/`, `Services/`, `Builders/`, `Strategies/` e `Importers/`.
  - Cada servicio recibe sus repositorios por interfaz en el constructor principal (ej. `EmpleadoService(IEmpleadoRepository, IAreaRepository, IRolRepository)`), y ofrece un constructor sin parámetros para que `UI` lo instancie sin referenciar `DAL`.
- **`InfusionesLitoral.UI` (`net9.0-windows`):**
  - Referencia únicamente a `BLL` y `Entities`. **Nunca** referencia `DAL` ni `Microsoft.EntityFrameworkCore`.
  - Los formularios de Áreas, Roles y Empleados consumen `AreaDto`, `RolDto` y `EmpleadoDto` proyectados con `.Select(...)` desde `DAL`.

### Respuesta modelo para el oral
> *"Separamos la solución en 4 proyectos (`Entities`, `DAL`, `BLL`, `UI`) para respetar SRP e Inversión de Dependencias. `UI` solo habla con `BLL` y nunca conoce `DbContext` ni EF Core. `BLL` depende de interfaces de `DAL` y devuelve `Result`/`Result<T>` para validaciones de negocio esperadas, dejando las excepciones solo para fallos técnicos."*

---

## Parte 2 — Base de Datos, EF Core 9 Code-First, `DbContextFactory`, Baja Lógica y Transacciones

### Mini-teoría
1. **Code-First + Fluent API:** definimos las clases en C# y configuramos tablas, tipos, longitudes, índices y claves foráneas mediante `IEntityTypeConfiguration<T>`, manteniendo las entidades limpias de atributos de BD.
2. **Ciclo de vida del `DbContext` en WinForms:** en web (ASP.NET Core) cada HTTP request abre y cierra un `DbContext` (`Scoped`). En WinForms no hay requests: un `DbContext` Singleton o Scoped viviría horas, acumulando entidades en el *Change Tracker* (fuga de memoria, caché vieja y errores de concurrencia). Por eso se usa un **Factory** que crea contextos de vida corta por operación (`using var context = ...CreateDbContext()`).
3. **`.AsNoTracking()`:** en consultas de solo lectura, evita que EF Core registre las entidades en su *Change Tracker*, mejorando rendimiento.
4. **Repositorios concretos vs. `Repository<T>` genérico:** un `Repository<T>` que devuelve `IQueryable<T>` filtra EF Core hacia `BLL`. Con repositorios concretos devolvemos colecciones ya materializadas (`List<T>`, `List<TDto>`, `T?`). Tampoco agregamos un `IUnitOfWork` extra porque `DbContext` ya implementa Unit of Work.
5. **Baja lógica (`Activo = false`) vs. Baja física (`Remove`):** en sistemas con historial (recibos de sueldo, asistencias), borrar físicamente un empleado rompería la integridad referencial o borraría liquidaciones pasadas.
6. **Transacciones explícitas (ACID):** cuando una operación graba múltiples filas o tablas relacionadas (ej. importación de Excel o liquidación mensual con detalles), `BeginTransaction()` garantiza atomicidad: o se guarda todo (`Commit`), o ante cualquier error se revierte todo (`Rollback`).

### Dónde está en nuestro código
- `DAL/Context/InfusionesLitoralDbContext.cs` y `DAL/Context/DbContextFactory.cs` (implementa `IDesignTimeDbContextFactory` para poder correr `dotnet ef migrations` desde `DAL`, con fallback a `(localdb)\MSSQLLocalDB` y soporte para variable de entorno `INFUSIONES_LITORAL_CS`).
- `DAL/Context/DatabaseInitializer.cs`: corre `context.Database.Migrate()` y el seed inicial de 5 Áreas y 8 Roles que coinciden con `Registros.xlsx`. Invocado desde `UI/Program.cs` a través de `BLL/Services/DatabaseService.cs`.
- **Doble barrera de integridad (ADR-03):**
  - `RolConfiguration`: índice único compuesto `(AreaId, Nombre)` (permite `"Operario"` en distintas áreas sin repetir dentro de la misma) + clave alternativa `(Id, AreaId)`.
  - `EmpleadoConfiguration`: FK compuesta `(RolId, AreaId) -> Roles(Id, AreaId)` con `DeleteBehavior.Restrict` e índices únicos en `Legajo` y `Dni`.
  - `LiquidacionConfiguration`: índice único compuesto `(EmpleadoId, Anio, Mes)`.

### Respuesta modelo para el oral
> *"Usamos EF Core 9 Code-First con `IEntityTypeConfiguration<T>` y `DbContextFactory` para abrir un `DbContext` de vida corta por cada operación de repositorio, con `.AsNoTracking()` en lecturas. Reforzamos las reglas críticas en SQL Server (FK compuesta `(RolId, AreaId)` e índice único `(EmpleadoId, Anio, Mes)`) y protegemos las escrituras compuestas con `Database.BeginTransaction()`."*

---

## Parte 3 — Módulo Áreas, Roles y Empleados

### Mini-teoría
- **Validación en capas (`BLL` + `UI`):** la `UI` ayuda al usuario (ej. filtrando combos en cascada y bloqueando controles en edición), pero las reglas reales viven en `BLL` (`DomainValidator` + servicios) para garantizar consistencia sin importar quién llame al servicio.
- **UX Alta vs. Edición explícita:** nunca autoseleccionar la primera fila al cargar o guardar; pasar a edición solo con clic explícito (`CellClick`), cambiar el texto del botón (`"Crear"` vs. `"Guardar cambios"`) y bloquear identificadores inmutables (`Legajo` con `Enabled = false` en UI + validación en `EmpleadoService.Actualizar`).

### Dónde está en nuestro código
- `DAL`: `AreaRepository`, `RolRepository` (incluye `ObtenerPorAreaId` y `ObtenerDtosPorAreaId`), `EmpleadoRepository` (incluye `ObtenerPorLegajo` y proyecciones `ObtenerDtos`).
- `BLL`: `DomainValidator` (valida `SueldoBase > 0`, `rol.AreaId == empleado.AreaId`, áreas/roles activos), `AreaService`, `RolService`, `EmpleadoService`.
  - `AreaService` y `RolService` impiden dar de baja (`Activo = false`) si tienen dependencias activas (`TieneDependenciasActivas` / `TieneEmpleadosActivos`).
  - `EmpleadoService.Eliminar` permite la baja lógica incluso si el empleado tiene asistencias o liquidaciones históricas.
- `UI`:
  - `FrmPrincipal`: menú lateral + `pnlContenido` con `DoubleBuffered` y `WM_SETREDRAW` para evitar parpadeo al cambiar de pantalla.
  - `FrmAreasYRoles`: Maestro–Detalle Área → Roles, sin columnas de `Id` interno.
  - `FrmEmpleados`: cascada `Área → Rol → SueldoBase` en solo lectura, `Legajo` bloqueado en edición.

### Respuesta modelo para el oral
> *"Al seleccionar un Área en `FrmEmpleados`, recargamos solo los Roles de esa área y mostramos el `SueldoBase` en solo lectura. Antes de persistir, `DomainValidator` y `EmpleadoService` validan unicidad de `Legajo`/`DNI`, inmutabilidad de `Legajo` en edición y pertenencia del rol al área."*

---

## Parte 4 — Módulo Conceptos Salariales y Feriados

### Mini-teoría
- **Modelado pragmático (evitar sobreingeniería):** los conceptos salariales (`Adicional` o `Deduccion`) tienen solo dos formas de cálculo: `Fijo` (monto directo en pesos) o `Porcentaje` (`SueldoBase * Valor / 100`). Resolverlo con un `switch` simple en `BLL` es mucho más limpio que crear un patrón `Strategy` para dos cuentas triviales.
- **Feriados:** se administran en una tabla propia (`Feriados`, fecha única) para que el motor de liquidación sepa cuándo aplicar el recargo del **+100%** en horas extras de días hábiles que caen feriado.

### Dónde está en nuestro código
- `Entities/Models/ConceptoSalarial.cs` y `Feriado.cs`, con enums `TipoConcepto` (`Adicional = 1`, `Deduccion = 2`) y `TipoCalculoConcepto` (`Fijo = 1`, `Porcentaje = 2`).
- `DAL`: `ConceptoRepository` (baja lógica `Activo = false`) y `FeriadoRepository` (baja física porque un feriado mal cargado se elimina).
- `BLL`: `ConceptoService` (valida nombre único, `Valor > 0`, y si es `Porcentaje` exige `<= 100`) y `FeriadoService` (fecha única, descripción obligatoria).
- `UI`: `FrmConceptos` con dos pestañas (*Conceptos salariales* y *Feriados*), etiqueta dinámica (`Monto ($):` vs. `Porcentaje (%):`) y valores formateados en grilla (`$` / `%`).

### Respuesta modelo para el oral
> *"Modelamos los conceptos salariales como globales activos con `TipoConcepto` (Adicional/Deducción) y `TipoCalculoConcepto` (Fijo/Porcentaje), resueltos con un `switch` simple en `BLL` sin sobreingenierizar un Strategy. Los feriados se consultan como un `HashSet<DateTime>` al liquidar para aplicar el recargo del 100%."*

---

## Parte 5 — Importador de Excel y Control de Asistencia

### Mini-teoría
- **Idempotencia / Anti-duplicación:** importar el mismo archivo Excel dos veces no debe duplicar empleados ni registros de asistencia.
- **Cálculo en dominio vs. en UI:** la interpretación de horarios (`08:00` entrada, `17:00` salida) se centraliza en `BLL` para que tanto el importador como el motor de liquidación compartan la misma regla.

### Dónde está en nuestro código
- `BLL/Importers/ExcelImporterService.cs` (usa `ClosedXML`):
  - Lee la hoja `Empleados` (da de alta los legajos nuevos resolviendo Área/Rol por nombre) y la hoja `Ingreso` (registra fecha, entrada y salida).
  - Calcula `MinutosDemora` (minutos después de las `08:00`) y `HorasExtras` (después de las `17:00` lun–vie; todas las horas trabajadas en sábados/domingos).
  - Devuelve `Result<ImportacionResultado>` (DTO con contadores de empleados creados/existentes, registros importados/duplicados omitidos y advertencias).
- `DAL/Repositories/AsistenciaRepository.cs`: `GuardarImportacion(...)` inserta empleados nuevos y registros dentro de una única transacción `Database.BeginTransaction()`.
- `UI/Forms/Asistencia/FrmAsistencia.cs`: al abrir o importar salta al último período con datos, filtra por Año/Mes/Empleado, muestra un *Empty State* contextual si no hay filas, y resume registros, demoras ≥ 15 min y horas extras.

### Respuesta modelo para el oral
> *"`ExcelImporterService` usa `ClosedXML` en `BLL` para leer las hojas `Empleados` e `Ingreso`, omitir legajos y asistencias ya existentes y persistir todo en `AsistenciaRepository.GuardarImportacion` dentro de una transacción `BeginTransaction()` para garantizar atomicidad."*

---

## Parte 6 — Motor de Liquidación (`Builder` + `Strategy` + `Factory`) y Recibos

### Mini-teoría
1. **Patrón `Builder` (`LiquidacionBuilder`):** separa la construcción paso a paso de un objeto complejo (`Liquidacion` + su lista de `LiquidacionDetalle`) de su representación final. Garantiza que `SueldoNeto` y los totales siempre coincidan con la suma de sus detalles (`Build()`).
2. **Patrón `Strategy` + `Factory`:**
   - **Strategy (`ICalculoHoraExtraStrategy`):** encapsula el algoritmo de cálculo de cada tipo de hora extra (`+50%` vs `+100%`) detrás de una interfaz común.
   - **Factory (`CalculoHoraExtraStrategyFactory`):** encapsula el `if` de decisión (¿es sábado, domingo o feriado?) y devuelve la estrategia correcta.
   - Cumple **Open/Closed (OCP)**: agregar un nuevo recargo (ej. hora nocturna) implica crear una clase estrategia nueva sin tocar `LiquidacionService`.
3. **Snapshot histórico (Maestro–Detalle 1:N):** `LiquidacionDetalle` guarda `Descripcion` y `Monto` congelados en ese mes (sin FK a `ConceptosSalariales`), para que editar o desactivar un concepto o sueldo base en el futuro no altere recibos históricos.

### Fórmulas exactas del negocio (según `FINAL 2026 DAS.pdf`)
- **Valor hora normal:** `SueldoBase / 200`
  - Día hábil (lun–vie, no feriado) después de `17:00`: `ValorHoraNormal * 1.5m` (**+50%**).
  - Sábado, domingo o feriado: `ValorHoraNormal * 2.0m` (**+100%**).
- **Descuento por demora:** `SueldoDiario = SueldoBase / 30`. Por cada día hábil con demora `>= 15` minutos (después de `08:00`), se descuenta `10%` de `SueldoDiario`.
- **Sueldo Neto:**
  $$\text{SueldoNeto} = \text{SueldoBase} + \text{Adicionales} + \text{HorasExtras} - \text{Deducciones} - \text{DescuentosDemora}$$

### Dónde está en nuestro código
- `BLL/Strategies/`: `ICalculoHoraExtraStrategy`, `HoraExtraDiaHabilStrategy`, `HoraExtraNoHabilStrategy`, `CalculoHoraExtraStrategyFactory`.
- `BLL/Builders/LiquidacionBuilder.cs`: interfaz fluida `ConSueldoBase` → `AgregarAdicionales` → `AgregarHorasExtras` → `AgregarDeducciones` → `AgregarDescuentosPorDemora` → `Build()`.
- `BLL/Services/LiquidacionService.cs`: valida período válido/no futuro, filtra empleados activos con `FechaIngreso <= finDelPeriodo`, evita re-liquidar empleados ya liquidados en ese mes, valida `SueldoNeto >= 0`, y persiste vía `LiquidacionRepository.GuardarLiquidaciones` con `BeginTransaction()`.
- `UI/Forms/Liquidaciones/FrmLiquidaciones.cs`: permite consultar el estado del período, procesar la liquidación, ver la grilla de recibos y al hacer clic en un empleado ver su detalle renglón por renglón.

### Respuesta modelo para el oral
> *"Combinamos Builder para ensamblar cada recibo y calcular su `SueldoNeto` a partir de sus `LiquidacionDetalle`, con Strategy + Factory para calcular horas extras al 50% o 100% según fecha y feriados (cumpliendo Open/Closed). Todo el lote mensual se guarda en una transacción y queda protegido contra duplicados por `BLL` y por el índice único `(EmpleadoId, Anio, Mes)`."*

---

## Parte 7 — Guión de Demo (5 min) y Preguntas Trampa de Examen

### Guión sugerido para mostrar la app en vivo
1. **Inicio:** abrir la app → mencionar que `Program.cs` llama a `DatabaseService.Inicializar()` (migraciones + seed automático).
2. **Áreas y Roles:** mostrar las 5 áreas y sus roles; probar dar de baja un área con roles activos para mostrar el `Result.Fail`.
3. **Empleados:** cambiar de Área y mostrar cómo filtra Roles y completa `SueldoBase` solo; hacer clic en un empleado para mostrar que `Legajo` queda bloqueado.
4. **Conceptos y Feriados:** mostrar un Adicional fijo, una Deducción porcentual (ej. Jubilación 11%) y un Feriado.
5. **Asistencia (Excel):** importar `Registros.xlsx` (o mostrar Noviembre 2026 ya importado) y reimportar para mostrar que omite duplicados; filtrar por un empleado sin registros para mostrar el *Empty State*.
6. **Liquidaciones:** procesar **Noviembre 2026**, seleccionar un empleado y mostrar el detalle de `SueldoBase`, adicionales, horas extras, deducciones, demoras y `SueldoNeto`; luego intentar liquidar Noviembre 2026 otra vez para mostrar el rechazo.

### 8 preguntas trampa típicas del docente
1. *¿Por qué `UI` no referencia a `DAL`?* → Para evitar que alguien instancie `DbContext` o escriba LINQ/SQL desde un `Form` (frontera estricta de capas).
2. *¿Por qué no usaron un `Repository<T>` genérico con `IQueryable<T>`?* → Porque `IQueryable<T>` filtra EF Core hacia `BLL`; con repositorios concretos devolvemos listas materializadas.
3. *¿Por qué `DbContextFactory` y no `Singleton` o `Scoped`?* → Porque en WinForms no hay HTTP requests; un `DbContext` largo acumula tracking, da caché vieja y falla en concurrencia.
4. *¿Cómo garantizan en BD (no solo en código) que un empleado no tenga un rol de otra área?* → Con clave alternativa `(Id, AreaId)` en `Roles` y FK compuesta `(RolId, AreaId)` en `Empleados`.
5. *¿Cómo evitan SQL Injection si usan EF Core?* → Con consultas LINQ tipadas que EF Core traduce a SQL parametrizado (nunca concatenamos strings SQL).
6. *¿Por qué `Result<T>` en vez de `throw`?* → Para separar errores de negocio esperados de fallos técnicos de infraestructura.
7. *¿Por qué no usaron `Strategy` para Fijo vs. Porcentaje en Conceptos?* → Porque son dos cuentas aritméticas simples (sería sobreingeniería); reservamos `Strategy + Factory` para horas extras donde sí aplica Open/Closed.
8. *¿Qué pasa si mañana cambia el sueldo de un rol o se desactiva un concepto respecto a liquidaciones viejas?* → Nada, porque `Liquidaciones` y `LiquidacionDetalles` guardan un snapshot con los montos calculados en ese momento.

### Checklist de entrega (24 hs antes)
- Verificar `dotnet build` con **0 errores y 0 advertencias**.
- Comprimir el código fuente en `ApellidoNombreFinalDAS.zip` **excluyendo** `.git/`, `.vs/`, `bin/` y `obj/` (o usando `git archive --format=zip HEAD -o ApellidoNombreFinalDAS.zip` para generar un ZIP 100% limpio).
