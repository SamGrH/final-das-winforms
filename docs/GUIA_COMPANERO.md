# Guía de Trabajo en Equipo — Final DAS 2026 (Infusiones del Litoral S.A.)

¡Buenas! Esta guía explica **en criollo y paso a paso** cómo está armado el proyecto, qué parte hace cada uno para no pisarnos los archivos, cómo usar Git/GitHub sin romper nada y qué conceptos tenés que tener claros para la **defensa individual** en la mesa.

---

## 1. ¿De qué trata el sistema y cómo está organizado?

El sistema gestiona los empleados, sus asistencias (desde el Excel `Registros.xlsx`) y la liquidación mensual de sueldos de **Infusiones del Litoral S.A.**

En vez de meter todo el código mezclado dentro de los botones de las ventanas, el proyecto está dividido en **4 carpetas (capas)**. Pensalo como un restaurante:

| Proyecto / Capa | Analogía | ¿Qué va adentro? |
|---|---|---|
| **1. `Entities`** | Los ingredientes y platos | Las clases simples con datos (`Empleado`, `Area`, `Rol`, `ConceptoSalarial`, `Liquidacion`, etc.) y el patrón `Result`/`Result<T>`. **No tiene lógica ni base de datos.** |
| **2. `DAL`** *(Data Access Layer)* | El depósito / heladera | Todo lo que habla con **SQL Server LocalDB** usando **Entity Framework Core 9** (`DbContext`, `DbContextFactory`, Fluent API, Migraciones y Repositorios concretos). |
| **3. `BLL`** *(Business Logic Layer)* | La cocina | Las reglas del negocio: validaciones, cálculo de demoras, horas extras (`Strategy` + `Factory`), armado de recibos (`LiquidacionBuilder`) y lectura del Excel. |
| **4. `UI`** *(Windows Forms)* | El salón / mozos | Las pantallas, botones y grillas que ve el usuario. **Nunca habla directo con la base de datos**, solo le pide cosas a `BLL`. |

> **Regla de oro de la arquitectura:** `UI` solo llama a `BLL`. `BLL` llama a `DAL`. Ningún formulario de WinForms puede tener SQL adentro.

---

## 2. ¿Cómo nos dividimos el trabajo sin pisarnos?

En vez de que *"uno haga toda la base de datos y otro todas las pantallas"* (que cuando se junta al final no compila y además te deja flojo en el final si te preguntan de la otra mitad), nos dividimos por **módulos completos** (*Vertical Slices*). Así **los dos tocamos un poco de cada capa** y nunca editamos los mismos archivos.

### Primero: Base común (la arma Sam en `main`)
Antes de empezar en paralelo, Sam deja subida la base:
- Las entidades en `Entities`.
- El `DbContext`, las configuraciones Fluent API y la migración inicial de EF Core + carga de datos iniciales (seed).
- El esqueleto del menú principal (`FrmPrincipal`).

### Después: División en paralelo

| Qué le toca a **Sam** (lógica más pesada) | Qué te toca a **vos** (módulos completos DAL + BLL + UI) |
|---|---|
| **Áreas, Roles y Empleados:** repositorios, servicios, `FrmAreasYRoles`, `FrmEmpleados`. | **Conceptos Salariales (Adicionales y Deducciones):** `ConceptoRepository`, `ConceptoService` y `FrmConceptos` (alta, baja, modificación, fijo o porcentaje). |
| **Importador de Excel:** lectura de `Registros.xlsx` (`ClosedXML`) y guardado en lote de asistencias. | **Feriados:** `FeriadoRepository`, `FeriadoService` y pantalla/pestaña de Feriados (clave para que las horas extras de feriados paguen 100%). |
| **Motor de Liquidación:** cálculo automático de demoras (>= 15 min), horas extras (50% y 100%), sueldo neto y transacciones de EF Core (`BeginTransaction()`). | **Pantalla de Asistencia (`FrmAsistencia`):** filtros por Año/Mes/Empleado, grilla y botón *"Importar desde Excel"* (que llama al importador de Sam). |
| | **Pantalla de Liquidaciones (`FrmLiquidaciones`):** selector de Año/Mes, botón *"Procesar Liquidación"* (que llama al motor de Sam), grilla de sueldos netos y grilla inferior con el detalle de cada recibo. |

---

## 3. Paso a paso para arrancar en tu PC (una sola vez)

1. **Aceptar la invitación de GitHub:** revisá tu mail / notificaciones de GitHub y aceptá la invitación al repositorio `SamGrH/final-das-winforms` y al tablero **Final DAS 2026 - Infusiones del Litoral**.
2. **Clonar el proyecto:** abrí PowerShell o la terminal de Windows en la carpeta donde guardás tus proyectos y ejecutá:
   ```powershell
   git clone https://github.com/SamGrH/final-das-winforms.git
   cd final-das-winforms
   ```
3. **Abrir en Visual Studio 2022:** hacé doble clic en `InfusionesLitoral.sln`.
4. **Probar que compila:** arriba tocá **Compilar -> Compilar solución** (o `Ctrl + Shift + B`) y después **F5** para verificar que abre sin errores.

---

## 4. Cómo trabajar con Git y GitHub sin pisarnos (Paso a Paso)

### Reglas de oro
- **NUNCA trabajes ni hagas `git push` directo a `main`.** La rama `main` siempre tiene que compilar y andar bien.
- Cada tarea del tablero Kanban se hace en **una rama nueva** con nombre corto (ej: `feature/conceptos-salariales`).
- Cuando terminás una tarea, abrís un **Pull Request (PR)** en GitHub para que el otro lo revise y se fusione (*Merge*) con `main`.

### Comandos del día a día (copiar y pegar)

**1. Antes de empezar una tarea nueva (traer lo último de `main`):**
```powershell
git checkout main
git pull origin main
```

**2. Crear tu rama nueva para esa tarea:**
```powershell
git checkout -b feature/nombre-de-tu-tarea
```
*(Ejemplo: `git checkout -b feature/conceptos-salariales`)*

**3. Mientras trabajás, ver qué archivos tocaste:**
```powershell
git status
```

**4. Guardar y subir tus cambios a GitHub (después de verificar que compila con `Ctrl + Shift + B`):**
```powershell
git add .
git commit -m "feat: agregar ABM de conceptos salariales"
git push -u origin feature/nombre-de-tu-tarea
```

**5. Abrir el Pull Request:**
1. Entrá al repo en GitHub: te va a aparecer un botón verde **"Compare & pull request"**.
2. Ponele un título claro (ej: *"ABM de Conceptos Salariales"*), creá el PR y avisame para que lo revisemos juntos y le demos **Merge**.
3. Una vez mergeado en GitHub, volvé al paso 1 (`git checkout main` + `git pull origin main`) para empezar la siguiente tarea.

---

## 5. Cómo usar tu IA (Claude Code) para programar y aprender

En esta misma carpeta tenés el archivo **`docs/INSTRUCCIONES_CLAUDE_CODE.md`**.
Cuando abras Claude Code en la carpeta del proyecto:
1. Decile: *"Leé `docs/INSTRUCCIONES_CLAUDE_CODE.md` y seguí todas esas reglas al pie de la letra."*
2. Pedile que trabajen **de a una tarjeta por vez** y que **te explique cada clase que hacen**, porque después en el examen final tenés que defenderlo solo.

---

## 6. Los puntos clave que tenés que saber defender en la mesa

*(Para el detalle completo con alternativas y respuestas modelo, repasá [`docs/DECISIONES_ARQUITECTURA.md`](DECISIONES_ARQUITECTURA.md).)*

1. **¿Por qué hay 4 proyectos (`Entities`, `DAL`, `BLL`, `UI`)?**
   Para separar responsabilidades (arquitectura en capas): si mañana cambiamos SQL Server por otro motor, solo tocamos `DAL`; la `UI` no sabe ni le importa dónde se guardan los datos.
2. **¿Por qué `SueldoBase` está en `Rol` y no en `Empleado`?**
   Porque lo pide la consigna: todos los empleados con el mismo rol comparten el sueldo base del rol, evitando duplicar datos o errores de carga manual.
3. **¿Cómo se garantiza que un empleado tenga un rol que pertenezca a su área?**
   En dos lugares: en `BLL` (validando `rol.AreaId == empleado.AreaId` antes de guardar) y en la base de datos con una clave foránea compuesta `(RolId, AreaId)` contra `Roles(Id, AreaId)`.
4. **¿Cómo evita SQL Injection EF Core y por qué usamos `DbContext` de vida corta?**
   EF Core parametriza automáticamente todas las consultas LINQ antes de enviarlas a SQL Server (evitando SQL Injection). Además, usamos un `DbContext` de vida corta por operación (`using var context = _contextFactory.CreateDbContext();`) para evitar problemas de concurrencia, fugas de memoria del change tracker o entidades desincronizadas en WinForms.
5. **¿Para qué se usa `Database.BeginTransaction()` en la liquidación e importación?**
   Para garantizar **atomicidad** (todo o nada): si al liquidar un empleado falla la inserción de un detalle, se hace `Rollback()` y no queda una liquidación a medias en la base de datos.
