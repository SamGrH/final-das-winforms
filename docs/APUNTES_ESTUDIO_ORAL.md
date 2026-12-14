# Apuntes de Estudio para la Defensa Oral — Final DAS 2026 (`InfusionesLitoral`)

Este documento recopila dudas puntuales y conceptos clave explicados en criollo para repasar antes de la defensa oral individual.

---

## 1. Migraciones en EF Core: Crear (`migrations add`) vs. Aplicar (`database update` / `Database.Migrate()`)

### 1.1. Diferencia entre crear una migración y aplicarla
- **Qué es en criollo:**
  - **Crear la migración** (`dotnet ef migrations add ...`) es **escribir la orden / el plano** en archivos C# dentro de `Migrations/` (`Up()` y `Down()`). Todavía no toca SQL Server ni crea ninguna tabla.
  - **Aplicar la migración** (`dotnet ef database update` o `context.Database.Migrate()`) es **ejecutar esa orden** en SQL Server: recién ahí se crean o modifican físicamente las tablas, claves e índices, y EF Core anota en la tabla `__EFMigrationsHistory` qué migraciones ya se corrieron para no repetirlas.
- **Cómo se usa en `InfusionesLitoral`:**
  - La migración inicial (`InitialCreate`) se genera una sola vez en `InfusionesLitoral.DAL/Migrations/` usando `DbContextFactory` (`IDesignTimeDbContextFactory`) y se sube a Git.
  - Al arrancar la app, `DatabaseInitializer.Initialize()` llama a `context.Database.Migrate()`, aplicando automáticamente las migraciones pendientes en `(localdb)\MSSQLLocalDB` (`InfusionesLitoralDB`) sin que el compañero o la docente tengan que correr scripts manuales.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Crear la migración genera el código C# con los cambios de esquema versionados en Git sin tocar la base; aplicarla ejecuta ese `Up()` en SQL Server y lo registra en `__EFMigrationsHistory`. En nuestro proyecto la generamos en `DAL` y se aplica automáticamente al arrancar con `Database.Migrate()`."*

---

### 1.2. ¿Cuándo hay que migrar y aplicar?
- **Qué es en criollo:**
  - Cada vez que agregás una tabla, una columna o cambiás una relación/restricción en el modelo, tenés que hacer **ambos pasos**: primero creás una migración nueva (que anota solo esa diferencia respecto al estado anterior) y después la aplicás para que SQL Server actualice la base sin perder los datos ya cargados.
  - Si no cambiaste el modelo y solo clonaste el repo en otra PC (como el compañero o la docente), **no creás migraciones**: solo aplicás las que ya están en Git.
- **Cómo se usa en `InfusionesLitoral`:**
  - Modelamos las 8 tablas completas de entrada en `Entities` y sus configuraciones Fluent API en `DAL/Configurations/`, por lo que con `InitialCreate` queda cubierto todo el esquema inicial del sistema.
  - Si en el futuro se agregara un campo nuevo, se correría `dotnet ef migrations add <Nombre>` y luego `dotnet ef database update` (o `Database.Migrate()` al iniciar).
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Cada vez que modificamos el modelo o la Fluent API debemos generar una nueva migración y aplicarla para que SQL Server aplique solo el `ALTER` correspondiente sin borrar datos. Quien solo descarga el proyecto únicamente la aplica, porque el plano ya viene versionado en Git."*


---

## 2. Claves e Integridad Referencial en EF Core (`Primary Key`, `Alternate Key`, `Principal Key` y FK Compuesta)

### 2.1. Diferencia entre `Primary Key`, `Alternate Key` y `Principal Key`
- **Qué es en criollo:**
  - **Primary Key (`HasKey`):** es la clave primaria oficial y única de la tabla (por ejemplo `Id` en `Roles`). Cada tabla tiene una sola.
  - **Alternate Key (`HasAlternateKey`):** es otra clave candidata de la misma tabla que SQL Server protege con una restricción `UNIQUE` (por ejemplo el par `(Id, AreaId)` en `Roles`).
  - **Principal Key (`HasPrincipalKey`):** es **la clave de la tabla padre a la que apunta una Foreign Key** en una relación. Por defecto coincide con la Primary Key, pero EF Core te deja apuntarla a una Alternate Key cuando necesitás validar más de una columna junta.
- **Cómo se usa en `InfusionesLitoral`:**
  - En `RolConfiguration` definimos `HasKey(r => r.Id)` como Primary Key y `HasAlternateKey(r => new { r.Id, r.AreaId })` como Alternate Key.
  - En `EmpleadoConfiguration` configuramos `.HasForeignKey(e => new { e.RolId, e.AreaId }).HasPrincipalKey(r => new { r.Id, r.AreaId })`, haciendo que la FK compuesta de `Empleados` apunte a la Alternate Key de `Roles` en vez de solo a `Id`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"La Primary Key es la clave primaria de la tabla, mientras que la Principal Key es a qué clave de la tabla padre apunta una Foreign Key (por defecto la PK, pero puede ser una Alternate Key). En `Roles` creamos la Alternate Key `(Id, AreaId)` y la usamos como Principal Key de la FK compuesta de `Empleados`."*

---

### 2.2. Cómo quedan linkeadas `Areas`, `Roles` y `Empleados` en SQL Server
- **Qué es en criollo:**
  - `Roles` apunta a `Areas` por `AreaId`, y además tiene índice único `(AreaId, Nombre)` para permitir roles con el mismo nombre en áreas distintas (ej. *Operario* en *Producción* y en *Empaque*), pero nunca repetidos dentro de la misma área.
  - `Empleados` apunta a `Areas` por `AreaId` y **además** tiene una FK compuesta `(RolId, AreaId)` que apunta a `Roles(Id, AreaId)`. Así, si un rol pertenece a *Producción* `(Id=10, AreaId=1)` y alguien intenta guardar un empleado de *Administración* `(AreaId=2, RolId=10)`, SQL Server rechaza el registro porque el par `(10, 2)` no existe en `Roles`.
  - Todas las FKs usan `DeleteBehavior.Restrict` para evitar borrados en cascada accidentales y el error de SQL Server de múltiples caminos de cascada (*multiple cascade paths*).
- **Cómo se usa en `InfusionesLitoral`:**
  - Implementa la doble barrera de **ADR-03**: `BLL` (`DomainValidator`) valida primero `rol.AreaId == empleado.AreaId` para devolver un `Result.Fail(...)` amigable al usuario, y SQL Server lo refuerza a nivel motor relacional mediante `AreaConfiguration`, `RolConfiguration` y `EmpleadoConfiguration`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Vinculamos `Empleados` con `Roles` usando una clave foránea compuesta `(RolId, AreaId)` hacia la clave alternativa `Roles(Id, AreaId)` con `DeleteBehavior.Restrict`. De esa forma, además de validar en `BLL`, el propio SQL Server impide asignar a un empleado un rol que pertenezca a otra área."*

---

### 2.3. `Alternate Key` (`HasAlternateKey`) vs. Índice Único (`HasIndex(...).IsUnique()`)
- **Qué es en criollo:**
  - Un **índice único** (`HasIndex(...).IsUnique()`) solo evita valores duplicados y acelera búsquedas en la tabla.
  - Una **Alternate Key** (`HasAlternateKey(...)`) crea en SQL Server una restricción **`UNIQUE CONSTRAINT`** que, además de impedir duplicados, **habilita que esa columna o par de columnas sea destino de una Foreign Key** desde otra tabla (SQL Server solo permite que una FK apunte a una Primary Key o a un `UNIQUE CONSTRAINT`).
- **Cómo se usa en `InfusionesLitoral`:**
  - En `RolConfiguration` usamos **ambos** según su propósito: `HasIndex(r => new { r.AreaId, r.Nombre }).IsUnique()` solo para evitar nombres de rol duplicados dentro de la misma área, y `HasAlternateKey(r => new { r.Id, r.AreaId })` específicamente para que `Empleados` pueda apuntarle con la FK compuesta `(RolId, AreaId)`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Un índice único solo evita duplicados y acelera consultas, mientras que una Alternate Key crea un `UNIQUE CONSTRAINT` que puede ser referenciado por una Foreign Key. Por eso en `Roles` usamos índice único para `(AreaId, Nombre)` y Alternate Key para `(Id, AreaId)`."*


---

## 3. Modelado y Reglas de Integridad en Fluent API (EF Core)

### 3.1. Propiedades ignoradas (`builder.Ignore`) vs. Snapshot histórico (`SueldoBase`)
- **Qué es en criollo:**
  - `builder.Ignore(...)` le dice a EF Core que una propiedad C# **no se convierta en columna de SQL Server** porque se calcula en memoria a partir de otros datos.
  - Si un dato puede cambiar en el tiempo (como el sueldo de un `Rol`), guardarlo repetido en `Empleados` genera duplicación y desincronización. En cambio, en un recibo ya cerrado (`Liquidacion`) sí se guarda como foto fija (*snapshot*) para que futuros aumentos no alteren recibos pasados.
- **Cómo se usa en `InfusionesLitoral`:**
  - En `EmpleadoConfiguration`, ignoramos `NombreCompleto` (se arma con `Apellido` + `Nombre`) y `SueldoBase` (se deriva al vuelo desde `Rol?.SueldoBase ?? 0m`). Si aumenta el sueldo de un rol, todos los empleados de ese rol lo reflejan automáticamente.
  - En `Liquidacion`, `SueldoBase` **sí es una columna persistida** en SQL Server para congelar el valor vigente al momento de liquidar ese mes.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"En `Empleado` ignoramos `SueldoBase` porque es una propiedad derivada del `Rol` actual y así evitamos duplicar datos; si el rol cambia, se actualiza automáticamente. En `Liquidacion` sí lo persistimos como snapshot histórico para que un aumento futuro no modifique recibos de meses anteriores."*

---

### 3.2. `DeleteBehavior.Restrict` vs. `Cascade` (y *multiple cascade paths* en SQL Server)
- **Qué es en criollo:**
  - En EF Core, toda FK obligatoria viene por defecto en **`Cascade`**: si borrás el padre, SQL Server borra en cadena a todos los hijos.
  - **`Restrict`** bloquea el borrado si existe al menos una fila dependiente en otra tabla, protegiendo la integridad referencial. Además, en SQL Server, si una tabla llega a otra por dos caminos distintos con `Cascade`, el motor directamente rechaza la migración (*"multiple cascade paths"*).
- **Cómo se usa en `InfusionesLitoral`:**
  - Usamos `DeleteBehavior.Restrict` en `Areas → Roles`, `Areas → Empleados` y `Roles → Empleados` para evitar borrados accidentales en cadena y resolver el doble camino `Empleados → Areas` / `Empleados → Roles → Areas`.
  - Reservamos `DeleteBehavior.Cascade` solo para relaciones de composición estricta como `Liquidacion → LiquidacionDetalles`, donde un renglón de detalle no tiene sentido sin su liquidación padre.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Por defecto EF Core usa `Cascade` en FKs obligatorias, lo cual en SQL Server genera conflictos de múltiples caminos de cascada entre `Areas`, `Roles` y `Empleados` y arriesga borrar datos históricos. Configuramos `DeleteBehavior.Restrict` para frenar borrados con dependencias y dejamos `Cascade` solo para `Liquidacion → LiquidacionDetalles`."*

---

### 3.3. Baja lógica (`Activo = false`) vs. Baja física (`DELETE`)
- **Qué es en criollo:**
  - La **baja física** ejecuta `DELETE` y elimina la fila para siempre, lo que rompe FKs o hace perder historial contable.
  - La **baja lógica** (*soft delete*) hace un `UPDATE` cambiando `Activo = false`: el registro deja de aparecer en pantallas y liquidaciones nuevas (filtrando `.Where(x => x.Activo)`), pero permanece en la base para mantener intactos los recibos viejos y permitir reactivarlo si hubo un error.
- **Cómo se usa en `InfusionesLitoral`:**
  - Aplicamos **baja lógica** (`Activo = true` por defecto) en las entidades maestras con historial: `Area`, `Rol`, `Empleado` y `ConceptoSalarial`.
  - Aplicamos **baja física** (`DELETE`) en `Feriado`, ya que ninguna tabla tiene FK hacia `Feriados` y si se carga una fecha errónea simplemente se elimina.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Usamos baja lógica (`Activo = false`) en `Area`, `Rol`, `Empleado` y `ConceptoSalarial` para preservar la integridad referencial y la auditoría de liquidaciones históricas cuando alguien egresa o un concepto deja de usarse. Solo hacemos baja física en `Feriado` porque no tiene dependencias relacionales."*


---

## 4. EF Core como ORM, Traducción a SQL y Clases `*Configuration` (Fluent API)

### 4.1. Qué hacen las clases `*Configuration.cs` (Fluent API)
- **Qué es en criollo:**
  - Cada clase `*Configuration.cs` es el **plano de mapeo** entre una clase C# de `Entities` y su tabla en SQL Server: ahí definimos nombre de tabla (`ToTable`), claves (`HasKey`, `HasAlternateKey`), reglas de columnas (`IsRequired`, `HasMaxLength`, `HasPrecision`, `HasColumnType`, `HasDefaultValue`), índices únicos (`HasIndex(...).IsUnique()`), propiedades ignoradas (`Ignore`) y relaciones (`HasOne`/`WithMany`/`HasForeignKey`/`OnDelete`).
  - Separar ese mapeo en `DAL` evita ensuciar las clases de `Entities` con atributos de base de datos (`[Required]`, `[MaxLength]`).
- **Cómo se usa en `InfusionesLitoral`:**
  - En `InfusionesLitoral.DAL/Configurations/` creamos una clase `IEntityTypeConfiguration<T>` por entidad (`AreaConfiguration`, `RolConfiguration`, `EmpleadoConfiguration`, etc.).
  - En `InfusionesLitoralDbContext.OnModelCreating` llamamos a `modelBuilder.ApplyConfigurationsFromAssembly(...)`, que descubre y aplica todas esas configuraciones automáticamente al generar las migraciones.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Las clases `*Configuration` implementan `IEntityTypeConfiguration<T>` con Fluent API para definir cómo se mapea cada entidad a tablas, columnas, índices y claves foráneas en SQL Server. Las ubicamos en `DAL` para mantener `Entities` completamente desacoplado de EF Core y aplicar el Principio de Responsabilidad Única."*

---

### 4.2. Qué es EF Core como ORM (*Object-Relational Mapper*)
- **Qué es en criollo:**
  - Un **ORM** (*Mapeador Objeto-Relacional*) es un traductor automático entre el mundo de los **objetos en C#** (`Empleado`, `Rol`, listas, referencias) y el mundo de las **tablas y filas en SQL Server**.
  - En lugar de abrir conexiones y escribir `SqlCommand` + `SqlDataReader` a mano para mapear columna por columna (como en ADO.NET puro), EF Core hace ese trabajo automáticamente y además permite versionar la base de datos con **Code-First + Migraciones**.
- **Cómo se usa en `InfusionesLitoral`:**
  - Usamos **Entity Framework Core 9** exclusivamente dentro de la capa `InfusionesLitoral.DAL` (detrás de repositorios concretos e interfaces), de modo que ni `BLL` ni `UI` saben que existe EF Core ni SQL Server.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"EF Core es el ORM oficial de .NET que mapea nuestras clases de dominio a tablas relacionales de SQL Server y nos permite trabajar con Code-First y migraciones. En `InfusionesLitoral` lo encapsulamos exclusivamente en `DAL` detrás de repositorios para mantener desacopladas las capas superiores."*

---

### 4.3. Cómo traduce EF Core el código C# a SQL (y prevención de SQL Injection)
- **Qué es en criollo:**
  - EF Core literalmente **traduce tus operaciones en C# a sentencias SQL** y, a la vuelta, convierte las filas que devuelve SQL Server en objetos C#.
  - Una consulta LINQ como `.Where(e => e.AreaId == 1).ToList()` se traduce a `SELECT ... FROM Empleados WHERE AreaId = @__p_0`; `Add(...)` + `SaveChanges()` genera `INSERT`; editar genera `UPDATE`; `Remove(...)` genera `DELETE`; y las migraciones generan `CREATE TABLE` / `ALTER TABLE`.
  - Como EF Core siempre envía los valores como **parámetros SQL** (`@__p_0`) y nunca concatenando strings, previene **SQL Injection** de fábrica.
- **Cómo se usa en `InfusionesLitoral`:**
  - Todos los repositorios de `DAL` usan consultas LINQ tipadas sobre `DbSet<T>` (con `.AsNoTracking()` en lecturas) y nunca concatenan SQL crudo, garantizando seguridad contra SQL Injection y chequeo de tipos en tiempo de compilación.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"EF Core traduce nuestras consultas LINQ y cambios de entidades a sentencias SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) y materializa los resultados de vuelta en objetos C#. Al parametrizar automáticamente cada consulta en lugar de concatenar strings, previene SQL Injection de forma nativa."*


---

## 3. `DbSet<T>` en EF Core y Cuándo SÍ / NO Hace Falta Migrar

### 3.1. Qué es `DbSet<T>` y qué clases llevan (y cuáles no)
- **Qué es en criollo:**
  - Cada `DbSet<T>` dentro del `DbContext` representa una **tabla** en SQL Server (una colección de entidades de ese tipo mapeada a la base).
  - Cumple dos roles: en tiempo de diseño le avisa a EF Core qué entidades deben convertirse en tablas al generar migraciones, y en tiempo de ejecución es el punto de entrada en los repositorios para consultar con LINQ (`AsNoTracking().ToList()`) o modificar datos (`Add(...)` + `SaveChanges()`).
  - Las clases que no son tablas (como DTOs o `Result`) **no** tienen `DbSet<T>`.
- **Cómo se usa en `InfusionesLitoral`:**
  - `InfusionesLitoralDbContext` declara exactamente 8 `DbSet<T>` (`Areas`, `Roles`, `Empleados`, `ConceptosSalariales`, `Feriados`, `RegistrosAsistencia`, `Liquidaciones` y `LiquidacionDetalles`) usando la forma recomendada `=> Set<T>()` para evitar warnings con `<Nullable>enable</Nullable>`.
  - `ImportacionResultado` (en `Entities/DTOs/`) y `Result`/`Result<T>` (en `Entities/Common/`) **no** están en el `DbContext` porque solo transportan datos en memoria entre capas.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"El `DbContext` representa la sesión con la base de datos y cada `DbSet<T>` representa una tabla mapeada sobre la cual ejecutamos consultas LINQ y operaciones CRUD. En nuestro proyecto declaramos 8 `DbSet<T>` para las entidades persistidas y dejamos afuera los DTOs como `ImportacionResultado`."*

---

### 3.2. Cuándo SÍ y cuándo NO hace falta crear una migración
- **Qué es en criollo:**
  - Una migración funciona como un **commit de Git pero para la estructura de la base de datos** (esquema), no para los datos.
  - **SÍ** hace falta crear y aplicar una migración cuando cambiás el esquema: agregás o borrás una tabla (`DbSet<T>`), agregás/modificás/borrás columnas, o cambiás claves foráneas, longitudes o índices únicos.
  - **NO** hace falta migrar cuando solo insertás/editás/borrás filas desde la app, cuando agregás propiedades calculadas solo lectura (`=>`) o métodos, ni cuando cambiás código en `BLL`, repositorios o pantallas de `UI`.
- **Cómo se usa en `InfusionesLitoral`:**
  - Como diseñamos las 8 tablas y sus configuraciones Fluent API de entrada en los Issues #1 y #2, generamos una sola migración inicial (`InitialCreate`) que crea toda la base `InfusionesLitoralDB`.
  - Durante el desarrollo de los ABMs, el importador de Excel y el motor de liquidación no necesitamos nuevas migraciones salvo que decidamos alterar alguna tabla o columna.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Solo se genera una nueva migración cuando cambia la estructura de la base de datos (tablas, columnas, índices o claves foráneas), nunca por cargar datos o cambiar lógica en `BLL`/`UI`. Al modelar las 8 entidades completas al inicio, con `InitialCreate` cubrimos todo el esquema sin tocar migraciones durante los ABMs."*


---

## 4. Diseño de Entidades, Connection String y Proyectos SDK-Style (.NET 9)

### 4.1. Entidades POCO vs. Constructor `private` sin parámetros en EF Core (DDD)
- **Qué es en criollo:**
  - Si no escribís ningún constructor en una clase C#, el compilador crea automáticamente uno público sin parámetros (`public Empleado() { }`), que EF Core usa para materializar filas de SQL Server y nos permite instanciar con inicializadores (`new Empleado { Legajo = "L001", ... }`).
  - EF Core **sí soporta** un constructor `private` o `protected` sin parámetros (vía reflexión), típico de *Rich Domain Models* (DDD). Sin embargo, el consenso pragmático en `.NET` es no forzar DDD pesado en ABMs simples porque agrega fricción con formularios/importadores, y reservar la construcción controlada solo para agregados críticos.
- **Cómo se usa en `InfusionesLitoral`:**
  - Usamos un enfoque **híbrido**: entidades de ABM como **POCO** (`Area`, `Rol`, `Empleado`, `ConceptoSalarial`, `Feriado`) con validaciones centralizadas en `BLL` (`DomainValidator` + `Result`), y construcción restringida donde realmente protege invariantes (`Result`/`Result<T>` con constructor `protected`/`private` y `Liquidacion` armada por `LiquidacionBuilder`).
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"EF Core soporta constructores privados sin parámetros por reflexión, pero elegimos un enfoque híbrido: entidades POCO para simplificar los ABMs de WinForms y el importador, y construcción encapsulada solo donde evita estados inválidos (`Result` y `LiquidacionBuilder`). Las reglas de negocio las validamos en `BLL`."*

---

### 4.2. Connection String en `DbContextFactory` y entrega con LocalDB
- **Qué es en criollo:**
  - Hardcodear credenciales reales de producción en el código es mala práctica, pero dejar `(localdb)\MSSQLLocalDB` con `Trusted_Connection=True` como **fallback local** no expone usuarios ni contraseñas y permite que cualquiera clone el proyecto y apriete **F5** sin configurar nada.
  - Además, en Visual Studio 2022 `MSSQLLocalDB` viene preinstalado y se puede inspeccionar desde *Explorador de objetos de SQL Server* (*SQL Server Object Explorer*).
- **Cómo se usa en `InfusionesLitoral`:**
  - `DbContextFactory` acepta un *connection string* por constructor (útil para tests o configuración externa), lee primero la variable de entorno `INFUSIONES_LITORAL_CS` y solo si no existe usa `(localdb)\MSSQLLocalDB` (`InfusionesLitoralDB`).
  - Combinado con `context.Database.Migrate()` en `DatabaseInitializer`, al abrir la solución y dar **F5** se crea sola la base con las 8 tablas y los datos semilla.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"No atamos el sistema a un servidor fijo: `DbContextFactory` recibe el connection string por constructor o desde la variable de entorno `INFUSIONES_LITORAL_CS`, y solo usa `(localdb)\MSSQLLocalDB` como fallback de desarrollo sin credenciales. Al iniciar, `Database.Migrate()` crea y actualiza la base automáticamente."*

---

### 4.3. Carpetas en proyectos `.csproj` SDK-style (`<Folder Include="..." />`) vs. carpetas en disco
- **Qué es en criollo:**
  - En `.NET 9` (proyectos SDK-style), el compilador incluye automáticamente todos los archivos `.cs` que existan en disco dentro del proyecto; **no** hace falta listar cada archivo ni cada carpeta en el `.csproj`.
  - Las etiquetas `<Folder Include="Configurations\" />` solo existen para que Visual Studio muestre una carpeta vacía en el *Solution Explorer*. Si la etiqueta está en el `.csproj` pero la carpeta física todavía no se creó en Windows, Visual Studio avisa que falta en disco hasta que la creás o guardás el primer `.cs` adentro.
- **Cómo se usa en `InfusionesLitoral`:**
  - En `InfusionesLitoral.DAL.csproj` se pre-declararon `Context/`, `Configurations/`, `Interfaces/` y `Repositories/` para marcar la estructura de capas del proyecto. Apenas se guardan los archivos `.cs` dentro de cada carpeta, el proyecto las toma automáticamente y la etiqueta vacía deja de ser necesaria.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"En proyectos SDK-style de .NET 9 los archivos `.cs` se descubren automáticamente por directorio; `<Folder Include=... />` en el `.csproj` es solo un marcador visual para carpetas vacías en Visual Studio y no afecta la compilación una vez que la carpeta tiene archivos en disco."*


---

## 5. Patrón Factory en `DAL`: `DbContextFactory` y ciclo de vida del `DbContext` en WinForms

### 5.1. ¿Por qué el `DbContext` usa un Factory en vez de instanciarse una sola vez?
- **Qué es en criollo:**
  - En una app web (ASP.NET Core), cada petición HTTP dura milisegundos, por lo que el framework crea un `DbContext` nuevo por request y lo destruye al terminar. En **WinForms**, la aplicación y sus formularios/repositorios quedan abiertos durante horas.
  - Si dejás un único `DbContext` vivo todo el tiempo (Singleton), su **Change Tracker** acumula en memoria cada entidad que leés o modificás (fuga de memoria y datos viejos cacheados), no es *thread-safe*, y si un `SaveChanges()` falla deja la entidad rota enganchada y contamina los guardados siguientes.
  - Con un **Factory** (`DbContextFactory`), cada método del repositorio abre un `DbContext` limpio de vida corta (`using var context = _contextFactory.CreateDbContext();`) y lo destruye al terminar (`Dispose`). Además, centraliza la cadena de conexión y `.UseSqlServer(...)` en un solo lugar.
- **Cómo se usa en `InfusionesLitoral`:**
  - En `src/InfusionesLitoral.DAL/Context/DbContextFactory.cs` implementamos la fábrica de runtime (`CreateDbContext()`) y también `IDesignTimeDbContextFactory<InfusionesLitoralDbContext>` (`CreateDbContext(string[] args)`).
  - Todos los repositorios de `DAL` reciben `DbContextFactory` y abren contextos efímeros con `using var context = _contextFactory.CreateDbContext();` (sumando `.AsNoTracking()` en lecturas). Gracias a `IDesignTimeDbContextFactory`, `dotnet ef migrations` puede instanciar el contexto desde `DAL` sin necesitar arrancar `InfusionesLitoral.UI` (ADR-02).
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Usamos `DbContextFactory` porque en WinForms no existe un ciclo por request como en web: así cada operación de repositorio crea y descarta un `DbContext` de vida corta, evitando fugas de memoria en el Change Tracker y errores de estado o concurrencia. Además, al implementar `IDesignTimeDbContextFactory`, podemos generar migraciones desde `DAL` sin acoplar `UI` a EF Core."*

---

### 5.2. ¿Por qué no usamos `Scoped` para el `DbContext` en WinForms?
- **Qué es en criollo:**
  - `Scoped` en un contenedor de DI significa *"una instancia por cada scope abierto"*. En **ASP.NET Core**, el servidor abre y cierra un scope automáticamente en cada petición HTTP (dura milisegundos).
  - En **WinForms** no existe el concepto de HTTP request: si registrás `DbContext` como `Scoped` sin abrir y cerrar `IServiceScope` manualmente en cada acción o ventana, termina viviendo igual que un **Singleton** (atado a toda la vida del formulario principal, acumulando entidades en el Change Tracker y sin ser *thread-safe*). Además, obligaría a que la capa `UI` maneje scopes de EF Core.
- **Cómo se usa en `InfusionesLitoral`:**
  - En lugar de `Scoped` (y sin exponer `IServiceScope` ni EF Core hacia `UI`, respetando ADR-01 y ADR-02), cada repositorio en `DAL` recibe `DbContextFactory` y crea un contexto descartable por operación (`using var context = _contextFactory.CreateDbContext();`).
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"El ciclo `Scoped` está pensado para aplicaciones web donde cada HTTP request delimita automáticamente un scope corto; en WinForms no hay requests y un `DbContext` scoped viviría tanto como el formulario, generando fugas en el Change Tracker y problemas de concurrencia. Por eso Microsoft y la comunidad recomiendan `DbContextFactory` para crear contextos de vida corta por operación en `DAL`."*


---

## 5. Patrones Strategy y Factory para Horas Extras (ADR-07)

### 5.1. Diferencia entre `Strategy` y `Strategy Factory`
- **Qué es en criollo:**
  - **Strategy (*cómo* se hace):** define una interfaz común para distintos algoritmos intercambiables. Cada clase estrategia sabe **ejecutar su cálculo**, pero **no decide** cuándo aplicarse.
  - **Strategy Factory (*cuál* se elige):** es una fábrica que encapsula la lógica de decisión (`if` de negocio) y te devuelve la `Strategy` correcta según los datos de entrada.
  - Usar ambos juntos evita llenar el servicio principal (`LiquidacionService`) de `if/else` anidados y acoplado a las clases concretas: si mañana agregás un nuevo recargo (ej. hora nocturna), creás una nueva estrategia y la sumás en la fábrica sin tocar el motor de liquidación (principio **Open/Closed**).
- **Cómo se usa en `InfusionesLitoral`:**
  - En `InfusionesLitoral.BLL/Strategies/` definimos la interfaz `ICalculoHoraExtraStrategy` y dos implementaciones: `HoraExtraDiaHabilStrategy` (+50%, `valorHora * 1.5m`) y `HoraExtraNoHabilStrategy` (+100%, `valorHora * 2.0m`).
  - `CalculoHoraExtraStrategyFactory` recibe `(DateTime fecha, IReadOnlySet<DateTime> feriados)`, evalúa si es sábado, domingo o feriado y devuelve la estrategia correspondiente para que `LiquidacionService` solo invoque `Calcular(...)`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Strategy encapsula el algoritmo de cálculo de cada recargo (+50% o +100%) detrás de una interfaz común, mientras que la Factory encapsula la decisión de qué estrategia instanciar según fecha y feriados. Así `LiquidacionService` queda limpio de `if` de negocio y cumple el principio Open/Closed."*


---

## 6. Entidades de Dominio, Snapshot en Liquidación, Patrón `Result` y DTOs

### 6.1. Snapshot histórico en `Liquidaciones` y `LiquidacionDetalle` (1:N vs. tabla intermedia N:M)
- **Qué es en criollo:**
  - Un **snapshot** (foto fija) no es una tabla aparte ni un archivo separado: significa **guardar los montos calculados en ese momento como columnas propias** dentro de la tabla histórica, igual que una factura guarda el `PrecioUnitario` de cada ítem en vez de releerlo siempre de `Productos`.
  - **`LiquidacionDetalle` NO es una tabla intermedia (N:M)** (que une dos tablas con dos FKs, como `EmpleadoConcepto`). Es una **tabla de detalle (relación 1:N Maestro–Detalle)** que depende únicamente de `Liquidacion` por `LiquidacionId`. No apunta por FK a `ConceptosSalariales` porque también guarda renglones que no son conceptos salariales (`SueldoBase`, `HoraExtra50`, `HoraExtra100`, `DescuentoDemora`) y porque los recibos viejos no deben cambiar si mañana editás o desactivás un concepto o el sueldo de un rol.
- **Cómo se usa en `InfusionesLitoral`:**
  - La consigna (`FINAL 2026 DAS.pdf`, sección 6) exige *"conservar el detalle de los conceptos aplicados en cada liquidación"*. Para cumplirlo, `Liquidaciones` persiste `SueldoBase`, `TotalAdicionales`, `TotalHorasExtras`, `TotalDeducciones`, `TotalDescuentosDemora` y `SueldoNeto`, y `LiquidacionDetalles` persiste `Tipo`, `Descripcion`, `Cantidad` y `Monto` de cada renglón.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"El snapshot histórico se guarda directamente en las columnas de montos de `Liquidaciones` y `LiquidacionDetalles` para congelar la foto de lo que se pagó en ese período. `LiquidacionDetalles` es una tabla de detalle 1:N Maestro–Detalle (como `Factura → FacturaDetalle`) y no una tabla intermedia N:M, por lo que no depende de `ConceptosSalariales` y preserva el historial ante cambios futuros."*

---

### 6.2. Patrón `Result` / `Result<T>` vs. Excepciones (`throw`)
- **Qué es en criollo:**
  - Cuando un usuario intenta cargar un legajo duplicado o elegir un rol de otra área, **no es un error técnico del programa**: es una validación esperada del negocio. Usar `throw new Exception(...)` para controlar flujo normal ensucia el código y confunde validaciones con fallos graves.
  - Con **`Result`** (para operaciones sin valor de retorno) y **`Result<T>`** (cuando además devuelve un objeto), el servicio devuelve un sobrecito con `IsSuccess`, `Error` y `Value`. Las excepciones (`try/catch`) quedan reservadas solo para fallos inesperados de infraestructura (ej. se cayó SQL Server o el Excel está bloqueado).
- **Cómo se usa en `InfusionesLitoral`:**
  - En `src/InfusionesLitoral.Entities/Common/Result.cs` implementamos `Result` y `Result<T>` propios (~40 líneas, 0 dependencias externas) con constructores `protected`/`private` y métodos fábrica `Ok(...)` / `Fail(...)` para garantizar estados siempre consistentes.
  - Todos los servicios de `BLL` devuelven `Result` o `Result<T>` (ADR-04) y en `UI` solo chequeamos `if (!res.IsSuccess) { MessageBox.Show(res.Error); return; }`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Aplicamos el patrón `Result` / `Result<T>` propio en `Entities` para separar errores de negocio esperados (legajo duplicado, período ya liquidado) de excepciones técnicas de infraestructura. Así la firma del servicio en `BLL` comunica explícitamente que puede fallar por reglas del dominio y la `UI` solo muestra `res.Error`."*

---

### 6.3. Enums explícitos desde `1` y DTOs (`ImportacionResultado`) vs. Modelos de BD
- **Qué es en criollo:**
  - Un **`enum`** reemplaza "números mágicos" o textos propensos a errores de tipeo (`"Adicional"` vs `"adicional"`) por opciones fijas chequeadas en compilación. Arrancar en **`= 1`** (en vez del `0` por defecto de C#) sirve para detectar si alguien olvidó asignar el valor y evita que reordenar el `enum` corrompa los números ya guardados en SQL Server.
  - Un **DTO** (*Data Transfer Object*) es una clase liviana que **no representa una tabla** en la base de datos: solo sirve para empaquetar y transportar un resumen de datos en memoria entre capas.
- **Cómo se usa en `InfusionesLitoral`:**
  - En `Entities/Enums/` definimos `TipoConcepto` (`Adicional = 1`, `Deduccion = 2`), `TipoCalculoConcepto` (`Fijo = 1`, `Porcentaje = 2`) y `TipoDetalleLiquidacion` (`1..6`).
  - En `Entities/DTOs/ImportacionResultado.cs` agrupamos `EmpleadosCreados`, `EmpleadosExistentes`, `RegistrosImportados`, `RegistrosDuplicadosOmitidos` y `Advertencias` para que `ExcelImporterService` (`BLL`) se lo devuelva a `FrmAsistencia` (`UI`) dentro de `Result<ImportacionResultado>`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Usamos enums con valores explícitos desde `1` para tener tipado fuerte en dominio, detectar valores sin inicializar (`0`) y no romper datos persistidos si se reordenan; y separamos `ImportacionResultado` en `DTOs/` porque solo transporta el resumen de importación entre `BLL` y `UI` sin mapearse a ninguna tabla."*



---

## 6. Modelado de Conceptos Salariales (`TipoConcepto` y `TipoCalculoConcepto`, ADR-05)

### 6.1. ¿A qué se refiere `TipoCalculoConcepto` y cómo se combina con `TipoConcepto`?
- **Qué es en criollo:**
  - En un concepto salarial (ej. un bono o la jubilación), no alcanza con saber **si suma o resta** al sueldo; también tenés que saber **cómo se interpreta el número `Valor`**.
  - **`TipoConcepto`** define la dirección del concepto: `Adicional = 1` (suma) o `Deduccion = 2` (resta).
  - **`TipoCalculoConcepto`** define la fórmula de cálculo sobre `Valor`:
    - `Fijo = 1`: `Valor` es un monto directo en pesos (ej. Bono Presentismo = `50000` → suma \$50.000 sin importar el sueldo).
    - `Porcentaje = 2`: `Valor` es un porcentaje sobre el `SueldoBase` del rol (`sueldoBase * (Valor / 100m)`, ej. Jubilación = `11` → descuenta el 11% del sueldo base).
- **Cómo se usa en `InfusionesLitoral`:**
  - En `Entities/Enums/` definimos ambos `enum` arrancando en `1` (para evitar que el valor por defecto `0` pase desapercibido) y los usamos en la entidad `ConceptoSalarial` junto con `Valor` (`decimal`) y `Activo` (`bool`).
  - En `BLL` (`LiquidacionService`), para cada `ConceptoSalarial` activo resolvemos el monto con un `switch` simple sobre `TipoCalculo` (sin sobreingeniar un `Strategy` para dos cuentas triviales, según ADR-05) y lo pasamos al `LiquidacionBuilder` como adicional o deducción según `Tipo`.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"`TipoConcepto` indica si el concepto suma (`Adicional`) o resta (`Deduccion`), mientras que `TipoCalculoConcepto` indica si `Valor` se aplica como un monto `Fijo` en pesos o como un `Porcentaje` sobre el `SueldoBase` del rol. Los resolvemos con un `switch` simple en `BLL`, reservando Strategy solo para las horas extras."*

---

## 7. Testing sin UI: Compilación vs. Unit Tests vs. Integration Tests

### 7.1. ¿Cómo se prueba `BLL` y `DAL` cuando todavía no existe la `UI`?
- **Qué es en criollo:**
  - **Compilar (`dotnet build`)** solo verifica que la sintaxis y los tipos cierren; no ejecuta nada ni garantiza que la lógica funcione.
  - Un **Unit Test** (con xUnit, por ejemplo) prueba una regla de `BLL` en memoria y de forma aislada, pasándole **repositorios falsos (mocks/fakes)** por constructor en lugar de ir a SQL Server. Eso es posible gracias a que `BLL` depende de interfaces (`IEmpleadoRepository`, `IAreaRepository`, `IRolRepository`) y no de clases concretas de `DAL`.
  - Un **Integration / Smoke Test** (como una consola temporal o test de integración) ejecuta `BLL` + `DAL` reales contra `(localdb)\MSSQLLocalDB` para validar que las consultas EF Core, los `Include(...)`, los índices únicos y las transacciones funcionen de punta a punta antes de armar los formularios WinForms.
- **Cómo se usa en `InfusionesLitoral`:**
  - Nuestros servicios en `BLL` (`AreaService`, `RolService`, `EmpleadoService`) tienen doble constructor: uno con interfaces para poder inyectar mocks en Unit Tests sin tocar la base de datos, y otro sin parámetros para que `UI` los instancie sin referenciar `DAL`.
  - Mientras desarrollamos los módulos de backend antes de tener `FrmPrincipal` y los ABMs, verificamos `BLL + DAL` con compilación limpia (`dotnet build`) más pruebas de ejecución reales contra LocalDB.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Compilar solo valida tipos y sintaxis, no comportamiento. Como `BLL` depende de interfaces de `DAL` (DIP), podemos probar las reglas de negocio en Unit Tests usando repositorios falsos sin base de datos, y validar el flujo completo contra LocalDB mediante pruebas de integración antes de construir la `UI`."*

---

### 7.2. ¿Por qué usar DTOs proyectados con `.Select(...)` en lugar de exponer entidades de EF Core a la `UI`?
- **Qué es en criollo:**
  - Las entidades (`Area`, `Rol`, `Empleado`) representan las tablas de la base de datos y traen colecciones de navegación (`Empleados`, `Liquidaciones`, etc.). Si se las pasás directo a la `UI`, la pantalla queda acoplada al esquema de BD, muestra columnas de más en los `DataGridView` y expone todo el grafo del dominio.
  - Con **DTOs** (`AreaDto`, `RolDto`, `EmpleadoDto`) proyectados directo en EF Core mediante `.Select(e => new EmpleadoDto { ... })`, SQL Server trae solo las columnas necesarias (sin `Include` innecesarios ni riesgo de tracking/lazy loading), `BLL` hace el mapeo al persistir y `UI` nunca toca `Entities.Models`.
- **Cómo se usa en `InfusionesLitoral`:**
  - Definimos `AreaDto`, `RolDto` y `EmpleadoDto` en `InfusionesLitoral.Entities/DTOs/`.
  - Los repositorios de `DAL` proyectan directo en `ObtenerDtos(...)` con `.AsNoTracking().Select(...)`, los servicios de `BLL` (`AreaService`, `RolService`, `EmpleadoService`) exponen operaciones sobre esos DTOs validando con `DomainValidator`, y los formularios (`FrmAreasYRoles`, `FrmEmpleados`) solo consumen DTOs.
- **Cómo responderlo en 2 líneas si me lo pregunta el docente:**
  > *"Usamos DTOs proyectados con `.Select(...)` en `DAL` para no exponer entidades de EF Core a la `UI`: así SQL Server solo devuelve las columnas necesarias, evitamos acoplar la pantalla al esquema de BD o sus navegaciones, y mantenemos un contrato plano y estable entre `BLL` y `UI`."*
