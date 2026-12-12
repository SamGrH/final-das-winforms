# Decisiones de Arquitectura (ADRs) — Infusiones del Litoral S.A.

Este documento registra las decisiones arquitectónicas (**Architecture Decision Records**) del Trabajo Final de *Desarrollo y Arquitectura de Software (UAI) — 2026*.

**¿Qué es un ADR y para qué nos sirve?**
Un ADR deja por escrito *qué* decidimos, *por qué* lo elegimos frente a otras alternativas y *qué impacto* tiene. En la defensa oral individual, cada ADR te da la respuesta estructurada para justificar el diseño frente al docente.

---

## ADR-01: Arquitectura en 4 capas estrictas

- **Estado:** Aceptada
- **Contexto:** La consigna exige una arquitectura en al menos 3 capas, con proyecto de inicio WinForms, entidades de dominio y acceso a datos desacoplado.
- **Decisión:** Dividir la solución `InfusionesLitoral.sln` en 4 proyectos sobre `.NET 9`:
  1. `InfusionesLitoral.Entities` (`net9.0`): Modelos de dominio, Enums, DTOs y `Result`/`Result<T>`. Cero dependencias externas.
  2. `InfusionesLitoral.DAL` (`net9.0`): Acceso a datos con EF Core 9 (`Context`, `Configurations`, `Migrations`, `Interfaces`, `Repositories`). Referencia solo a `Entities`.
  3. `InfusionesLitoral.BLL` (`net9.0`): Reglas de negocio, validaciones, importación de Excel (`ClosedXML`), `Builder`, `Strategy` y servicios. Referencia a `Entities` y `DAL`.
  4. `InfusionesLitoral.UI` (`net9.0-windows`): Formularios WinForms delgados (*Thin UI*). Referencia únicamente a `BLL` y `Entities`.
- **Alternativas descartadas:**
  - *3 capas sin proyecto `Entities` separado:* acoplaría modelos a `DAL` o `BLL` generando referencias circulares.
  - *Lógica en formularios (`Code-Behind`):* viola la separación de responsabilidades e impide reutilizar o testear reglas de negocio.
- **Consecuencias:** `UI` nunca instancia `DbContext` ni escribe LINQ/SQL; toda regla de negocio vive en `BLL`.
- **Cómo defenderlo en el oral:** *"Separamos en 4 proyectos para cumplir el Principio de Responsabilidad Única (SRP) e Inversión de Dependencias: `UI` solo presenta datos y llama a `BLL`; `BLL` no sabe cómo se persisten los datos porque habla con interfaces de `DAL`."*

---

## ADR-02: EF Core 9 Code-First, Repositorios concretos y `DbContextFactory`

- **Estado:** Aceptada
- **Contexto:** La consigna permite ADO.NET o Entity Framework. Se eligió **EF Core 9 (`9.0.23`)** sobre SQL Server LocalDB (`InfusionesLitoralDB`). En WinForms, un error clásico es mantener un `DbContext` Singleton global que genera fugas de memoria del *Change Tracker* y errores de concurrencia.
- **Decisión:**
  - Usar enfoque **Code-First** con Fluent API (`IEntityTypeConfiguration<T>`) y Migraciones.
  - Implementar **Patrón Factory** en `DAL`:
    - `DbContextFactory` para runtime: cada método de repositorio crea y dispone un `DbContext` de vida corta (`using var context = _contextFactory.CreateDbContext();`) usando `.AsNoTracking()` en lecturas.
    - `IDesignTimeDbContextFactory<InfusionesLitoralDbContext>` para ejecutar `dotnet ef migrations` sin depender del proyecto WinForms.
  - Implementar **repositorios concretos** por entidad/agregado (`IEmpleadoRepository`, `ILiquidacionRepository`, etc.) devolviendo colecciones materializadas (`List<T>`, `T?`).
- **Alternativas descartadas:**
  - *`DbContext` Singleton:* peligroso en desktop (el tracker crece indefinidamente y no es thread-safe).
  - *`Repository<T>` genérico exponiendo `IQueryable<T>`:* filtra EF Core hacia `BLL`, rompiendo el desacople.
  - *`IUnitOfWork` adicional sobre EF Core:* redundante, ya que `DbContext` y `DbSet<T>` ya implementan Unit of Work y Repository internamente.
- **Consecuencias:** Código limpio en `DAL`, migraciones reproducibles y cero `DbContext` colgados en memoria.
- **Cómo defenderlo en el oral:** *"Encapsulamos EF Core en `DAL` detrás de interfaces concretas para no filtrar `IQueryable` ni `DbContext` a `BLL`. Usamos `DbContextFactory` para abrir contextos de vida corta por operación y evitar que el Change Tracker acumule entidades en una app de escritorio."*

---

## ADR-03: Integridad referencial en Base de Datos y en `BLL`

- **Estado:** Aceptada
- **Contexto:** La consigna exige garantizar que cada empleado tenga un rol perteneciente a su área, evitar liquidaciones duplicadas por período y permitir roles con el mismo nombre en distintas áreas (en `Registros.xlsx` existen `Operario` y `Supervisora` en más de un área).
- **Decisión:** Doble barrera de validación (`BLL` + SQL Server via Fluent API):
  - En `Roles`: índice único compuesto `(AreaId, Nombre)` en lugar de único por `Nombre`.
  - En `Roles` + `Empleados`: clave alternativa `(Id, AreaId)` en `Roles` y clave foránea compuesta `(RolId, AreaId)` en `Empleados`.
  - En `Liquidaciones`: índice único compuesto `(EmpleadoId, Anio, Mes)`.
  - En `BLL`: `DomainValidator` valida `rol.AreaId == empleado.AreaId`, `SueldoBase > 0`, `Legajo` y `DNI` únicos antes de llegar a la BD.
- **Alternativas descartadas:**
  - *Validar solo en UI o solo en BLL:* un bug o carga directa podría dejar datos corruptos en SQL Server.
- **Consecuencias:** Integridad garantizada tanto por reglas de negocio (feedback amigable) como a nivel motor relacional.
- **Cómo defenderlo en el oral:** *"Validamos en `BLL` para dar mensajes claros al usuario, y además reforzamos la regla en SQL Server con una FK compuesta `(RolId, AreaId)` hacia `Roles(Id, AreaId)` y un índice único `(EmpleadoId, Anio, Mes)`."*

---

## ADR-04: Patrón `Result` / `Result<T>` propio para errores de negocio

- **Estado:** Aceptada
- **Contexto:** Las validaciones de negocio (legajo duplicado, rol de otra área, período ya liquidado, Excel con formato inválido) son flujos esperados, no fallos catastróficos. Lanzar excepciones para controlar flujo acopla y ensucia el código.
- **Decisión:** Crear clases propias y livianas `Result` y `Result<T>` en `InfusionesLitoral.Entities` (`IsSuccess`, `Error`, `Value`, `Ok()`, `Fail(string)`), sin dependencias externas.
  - Los servicios de `BLL` devuelven `Result` o `Result<T>` para errores de validación/negocio esperados.
  - Los fallos de infraestructura inesperados (ej. SQL Server caído, archivo bloqueado) **siguen lanzando excepciones**, capturadas en el borde de `UI`.
- **Alternativas descartadas:**
  - *Librerías externas (`FluentResults`, `LanguageExt`):* agregan curva de aprendizaje o paradigma funcional pesado innecesario para el alcance del TP.
  - *Usar `throw new ArgumentException(...)` para todo:* confunde errores esperados del usuario con bugs o fallos técnicos.
- **Consecuencias:** La UI queda muy legible (`if (!res.IsSuccess) { MessageBox.Show(res.Error); return; }`).
- **Cómo defenderlo en el oral:** *"Aplicamos el patrón `Result` para distinguir errores de negocio esperados de excepciones técnicas de infraestructura. Así `BLL` comunica explícitamente en su firma que una operación puede fallar por reglas del dominio."*

---

## ADR-05: Modelado de Conceptos Salariales (Globales, Fijo o Porcentaje)

- **Estado:** Aceptada
- **Contexto:** La consigna pide administrar Adicionales y Deducciones e incorporarlos en la liquidación, pero no exige asignación individual por empleado ni fórmulas complejas.
- **Decisión:**
  - Cada `ConceptoSalarial` aplica globalmente si está `Activo = true`.
  - Tiene `TipoConcepto` (`Adicional = 1`, `Deduccion = 2`), `TipoCalculoConcepto` (`Fijo = 1`, `Porcentaje = 2`) y `Valor` (`decimal`).
  - Si es `Porcentaje`, se calcula como `sueldoBase * (Valor / 100m)`. Se resuelve con un `switch` / `if` simple en `BLL`.
- **Alternativas descartadas:**
  - *Tabla intermedia `EmpleadoConcepto`:* agrega complejidad de UI/BD no pedida en la consigna.
  - *Patrón Strategy para `Fijo` vs `Porcentaje`:* sería sobreingeniería para dos operaciones aritméticas triviales.
- **Consecuencias:** Cubre casos reales (ej. Jubilación 11%, Obra Social 3%, Bono Presentismo fijo) manteniendo el código simple.
- **Cómo defenderlo en el oral:** *"Elegimos conceptos globales activos con cálculo `Fijo` o `Porcentaje` mediante un `switch` simple, reservando el patrón Strategy donde realmente aporta extensibilidad (horas extras)."*

---

## ADR-06: Patrón `Builder` para construir Liquidaciones (`LiquidacionBuilder`)

- **Estado:** Aceptada
- **Contexto:** Una `Liquidacion` es un agregado complejo: requiere `SueldoBase`, `Adicionales`, `HorasExtras` (al 50% y 100%), `Deducciones`, `DescuentosPorDemora`, su lista de `LiquidacionDetalle` y el cálculo final de `SueldoNeto`.
- **Decisión:** Implementar `LiquidacionBuilder` en `InfusionesLitoral.BLL` con interfaz fluida (`ConSueldoBase`, `AgregarAdicionales`, `AgregarHorasExtras`, `AgregarDeducciones`, `AgregarDescuentosPorDemora`, `Build()`).
  - `Build()` calcula el `SueldoNeto` (`Base + Adicionales + HorasExtras - Deducciones - Demoras`), arma la lista cerrada de `LiquidacionDetalle` y devuelve una `Liquidacion` consistente.
- **Alternativas descartadas:**
  - *Construir la `Liquidacion` y sumar totales sueltos dentro de `LiquidacionService`:* genera un método gigante difícil de leer y propenso a desincronizar los totales respecto a los detalles.
- **Consecuencias:** Separa la **construcción paso a paso** del recibo (`LiquidacionBuilder`) de la **orquestación y persistencia** (`LiquidacionService`).
- **Cómo defenderlo en el oral:** *"El patrón Builder encapsula el ensamblado paso a paso del recibo y sus detalles, garantizando que nunca exista una `Liquidacion` con un `SueldoNeto` inconsistente respecto a sus `LiquidacionDetalle`."*

---

## ADR-07: Patrones `Strategy` + `Factory` para Horas Extras

- **Estado:** Aceptada
- **Contexto:** Las horas trabajadas después de las `17:00 hs` se pagan distinto según el día: Lunes a Viernes con **+50%** (`HoraNormal * 1.5m`) y Sábados, Domingos o Feriados con **+100%** (`HoraNormal * 2.0m`), siendo `HoraNormal = SueldoBase / 200m`.
- **Decisión:**
  - Definir `ICalculoHoraExtraStrategy` en `BLL` (`decimal Calcular(decimal valorHoraNormal, decimal cantidadHoras)` y `TipoDetalleLiquidacion TipoDetalle`).
  - Implementaciones: `HoraExtraDiaHabilStrategy` (+50%) y `HoraExtraNoHabilStrategy` (+100%).
  - Crear `CalculoHoraExtraStrategyFactory`: recibe `(DateTime fecha, IReadOnlySet<DateTime> feriados)` y devuelve la estrategia correspondiente (si es sábado, domingo o está en `feriados`, devuelve `HoraExtraNoHabilStrategy`; caso contrario `HoraExtraDiaHabilStrategy`).
- **Alternativas descartadas:**
  - *`if/else` anidados dentro de `LiquidacionService`:* mezcla la regla de negocio de recargos con el bucle de liquidación y viola Open/Closed.
- **Consecuencias:** Cumple el principio **Open/Closed (OCP)**: agregar un nuevo tipo de recargo (ej. hora nocturna) implica crear una nueva clase estrategia sin modificar el motor de liquidación.
- **Cómo defenderlo en el oral:** *"Usamos Strategy para encapsular el algoritmo de cálculo de cada tipo de hora extra y Factory para decidir cuál instanciar según fecha y feriados. Así el motor de liquidación no tiene `if` de negocio y queda abierto a extensión."*

---

## ADR-08: Transacciones explícitas en operaciones compuestas

- **Estado:** Aceptada
- **Contexto:** La liquidación mensual inserta múltiples `Liquidacion` con sus `LiquidacionDetalle`, y la importación de `Registros.xlsx` inserta empleados faltantes y registros de asistencia en lote.
- **Decisión:** En `DAL`, las operaciones compuestas abren una transacción explícita con `using var tx = context.Database.BeginTransaction();`, hacen `SaveChanges()` y `tx.Commit()`, o `tx.Rollback()` ante cualquier error.
- **Alternativas descartadas:**
  - *Guardar registro por registro en `SaveChanges()` independientes:* si falla a mitad de camino, deja la base de datos en estado inconsistente.
- **Consecuencias:** Atomicidad garantizada (todo o nada) en importación y liquidación.
- **Cómo defenderlo en el oral:** *"Usamos `Database.BeginTransaction()` en `DAL` para asegurar atomicidad ACID en operaciones de múltiples tablas o lotes: si falla un detalle o una fila, se revierte todo sin dejar liquidaciones a medias."*
