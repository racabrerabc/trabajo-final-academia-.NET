# Tracklog - Importador de movimientos

Registro de avance por fase (etapas de la skill `batch-dotnet-academia`).

## Entorno de trabajo (comun a todas las fases)
- SDK instalado: .NET 10 (sin runtime ni plantillas de .NET 8). Las fases 1 a 3 se hicieron apuntando a `net8.0` y ejecutando con `DOTNET_ROLL_FORWARD=Major`; la fase 4 migro el proyecto a `net10.0` y ya no hace falta roll-forward.
- NuGet por el proxy del banco devolvia 407; se restauro con `HTTP_PROXY/HTTPS_PROXY=http://127.0.0.1:9` y `NO_PROXY=*` (solo en la consola de pruebas, no queda en el repo).
- SQL Server: LocalDB `(localdb)\MSSQLLocalDB` disponible, scripts ejecutados con `sqlcmd`.
- Modelo: Database First con entidades y contexto escritos a mano, equivalentes al scaffold (no hay `dotnet-ef` instalado).

## Fase 1 - Datos y configuracion
**Que se hizo**
- Proyecto de consola `net8.0` en la raiz del repo, `.gitignore`, carpetas por capa.
- `Scripts/01_CrearTablas.sql` y `Scripts/02_DatosIniciales.sql` (3 clientes, 2 tipos).
- `Data/Entidades/*`, `MovimientosDbContext`, `MovimientosDbContextFactory`.
- `appsettings.json`, `ConfiguracionBatch`, `Program` leyendo configuracion (sin DI).

**Que se probo / resultado real**
- `dotnet build`: 0 errores, 0 advertencias.
- Scripts ejecutados en LocalDB: `Clientes` = 3 filas, `TiposMovimiento` = 2 filas.
- `dotnet run` (pista de la consigna: el contexto consulta Clientes y TiposMovimiento): `Clientes: 3`, `Tipos de movimiento: 2`, exit code 0.

**Problemas encontrados**
- No hay plantilla/runtime .NET 8 -> csproj escrito a mano y roll-forward para ejecutar.
- Proxy 407 en NuGet -> restore con bypass de proxy por variables de entorno.

**Commits**
- `chore: crea proyecto de consola y estructura de carpetas`
- `feat: agrega scripts de creacion y datos iniciales`
- `feat: agrega contexto EF Core y fabrica`
- `feat: agrega configuracion del batch`

**Proximos pasos**: fase 2 (parser y validador).

## Fase 2 - Lectura y reglas
**Que se hizo**
- `DTO/MovimientoArchivoDto`, `Negocio/IMovimientoParser` + `MovimientoCsvParser` (solo formato: 4 columnas, fecha `yyyy-MM-dd`, importe invariante).
- `Negocio/IValidadorMovimiento` + `ValidadorMovimiento` (reglas: importe > 0, DNI existente, tipo existente).
- `Archivos/movimientos.csv` con 3 filas validas, 1 valida en minusculas y 8 invalidas.

**Que se probo / resultado real**
- Programa de prueba descartable (fuera del repo) que corre parser + validador sobre el CSV con catalogos en memoria: lineas 2, 3, 4 y 13 OK; 5 columnas, 6 DNI inexistente, 7 tipo inexistente, 8 fecha invalida, 9 importe no numerico, 10 importe cero, 11 linea vacia, 12 importe negativo -> todas rechazadas con el motivo correcto.

**Problemas encontrados**
- La primera corrida fallo porque el CSV no se habia creado (error al crear el directorio); se creo y se repitio la prueba.
- La app genero un commit automatico ("Save uncommitted changes") con la config; se corrigio el mensaje a `feat: agrega configuracion del batch`.

**Commits**
- `feat: agrega parser de movimientos csv`
- `feat: agrega validador de movimientos`

## Fase 3 - Coordinacion, Program y reporte
**Que se hizo**
- `Aplicacion/ImportadorMovimientosService`: verifica archivo, precarga catalogos, `File.ReadLines` en streaming, crea `Movimiento` con Ids, guarda por lotes y al final.
- `Aplicacion/ReporteClientesService`: contexto nuevo, `Include/ThenInclude`, `Where + Sum`, formato `es-AR`.
- `Program` completo: configuracion, armado manual, comprobacion de Clientes/Tipos, importacion, resultado y resumen; `ExitCode = 1` ante errores.
- `README.md` con seccion "Como probarlo".

**Que se probo / resultado real** (LocalDB, tabla `Movimientos` vacia)
- `dotnet build`: 0 errores, 0 advertencias.
- Importacion sola: 4 guardadas, 8 rechazadas; `SELECT` en la base confirma las 4 filas.
- Ejecucion completa tras vaciar `Movimientos`: 4 guardadas / 8 rechazadas; resumen: `30111222` 2 mov., ingresos 1500,50, egresos 250,00, saldo 1250,50; `33444555` 2 mov., ingresos 800,00, egresos 120,25, saldo 679,75; `36777888` no aparece. Coincide con lo esperado.
- Archivo inexistente: mensaje claro y exit code 1.
- Base final dejada sin movimientos (`DELETE FROM Movimientos`) para que quien pruebe parta de cero.

**Commits**
- `feat: importa movimientos validos con EF Core`
- `feat: agrega resumen por cliente desde la base`
- `docs: agrega README y csv de ejemplo`

**Pendiente / notas**
- Re-ejecutar con el mismo CSV duplica movimientos (documentado en el README; la consigna no pide evitarlo).
- No se pudo probar con un runtime .NET 8 real (solo hay .NET 10): se ejecuto con roll-forward. -> Resuelto en la fase 4.

## Fase 4 - Actualizacion a .NET 10
**Que se hizo**
- `ImportadorMovimientos.csproj`: `TargetFramework` `net10.0` y paquetes `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.Extensions.Configuration.Json` y `.Binder` en `10.0.*`.
- README y tracklog: se quitaron las referencias a .NET 8 y a roll-forward.
- Sin cambios de codigo C#.

**Que se probo / resultado real**
- `dotnet build` (sin roll-forward): 0 errores, 0 advertencias.
- `dotnet run` con `Movimientos` vacia: 4 guardadas, 8 rechazadas; resumen `30111222` ingresos 1500,50 / egresos 250,00 / saldo 1250,50 y `33444555` ingresos 800,00 / egresos 120,25 / saldo 679,75; exit code 0. Igual que en .NET 8.
- Al final se vacio `Movimientos` (0 filas).

**Repositorio**: solo commits locales, no hay remotos configurados y no se hizo push.

**Commit**
- `chore: actualiza el proyecto a .NET 10`

## Verificacion final (contra la consigna)
Prueba desde cero en .NET 10: se borro y recreo `MovimientosDb` con los dos scripts, `dotnet build --no-incremental` (0 errores, 0 advertencias) y `dotnet run`. Resultado: 4 guardadas, 8 rechazadas, exit code 0. Al final se vacio `Movimientos` (0 filas).

| Requisito | Resultado |
|---|---|
| Modelo: 3 tablas, PK, FK, unicos en `Dni` y `Codigo`, importe > 0 | OK (9 constraints verificadas en `sys.objects`) |
| Datos iniciales: 3 clientes y 2 tipos antes de ejecutar; un cliente sin movimientos | OK (`36777888`) |
| Pista: el contexto consulta Clientes y TiposMovimiento antes de importar | OK ("Base accesible: 3 clientes, 2 tipos") |
| 1. Verifica que el archivo exista | OK; archivo inexistente -> mensaje claro y exit code 1 |
| 1. Recorre sin cargar todo y omite la cabecera | OK (`File.ReadLines`; sin `ReadAllLines`/`ReadAllText`; linea 1 omitida) |
| 2. Valida columnas, DNI, tipo, fecha, importe numerico y > 0 | OK (los 8 casos invalidos se rechazan) |
| 2. Informa linea y motivo, continua y no guarda | OK (`ERROR linea N: motivo`) |
| 3. Un `Movimiento` por fila valida con EF Core; muestra guardadas y rechazadas | OK (4 y 8; 4 filas en la tabla) |
| 4. Nueva consulta con `Include`/`ThenInclude` (c => c.Movimientos).ThenInclude(m => m.TipoMovimiento) | OK (contexto nuevo) |
| 5. Por cliente: DNI, nombre, cantidad, ingresos, egresos, saldo con `Where` + `Sum` | OK |
| Cliente sin movimientos no aparece | OK (`36777888` ausente) |
| Ejemplo `30111222` con base vacia: 1500,50 / 250,00 / 1250,50 | OK |
| Entregable: script SQL, CSV de ejemplo, README (ejecucion y conexion), sin contrasenas | OK (sin `password`/`User Id`, autenticacion integrada) |
| Repo Git local con commits chicos en espanol por etapa | OK (10 commits, sin remotos, sin push) |

No se encontraron fallas; no hizo falta corregir nada.
