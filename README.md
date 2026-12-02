# ImportadorMovimientos

Trabajo final de la Academia de Modernización .NET. Programa batch de consola en .NET 8 que lee `movimientos.csv`, valida cada fila, guarda los movimientos válidos en SQL Server con EF Core y, al terminar, **consulta de nuevo la base** para mostrar un resumen por cliente. Sin API ni web.

## Requisitos
- .NET 8 SDK
- SQL Server Express o LocalDB (se probó con `(localdb)\MSSQLLocalDB`)
- `sqlcmd` o SSMS / Azure Data Studio para ejecutar los scripts

## Estructura
```
Program.cs                  Entrada: arma los objetos con new y ejecuta importación + reporte
appsettings.json            Cadena de conexión y opciones del batch
Archivos/movimientos.csv    CSV de ejemplo (con filas válidas e inválidas)
Scripts/                    01_CrearTablas.sql, 02_DatosIniciales.sql
Configuracion/              ConfiguracionBatch
Aplicacion/                 ImportadorMovimientosService, ReporteClientesService
Negocio/                    Parser (formato) y Validador (reglas)
Data/                       DbContext, fábrica y Entidades (Cliente, TipoMovimiento, Movimiento)
DTO/                        MovimientoArchivoDto, ResultadoImportacionDto, ResumenClienteDto
tracklog.md                 Registro del avance por fase
```

## Preparar la base
1. Ejecutar `Scripts/01_CrearTablas.sql` (crea `MovimientosDb` y las tablas).
2. Ejecutar `Scripts/02_DatosIniciales.sql` (tipos INGRESO/EGRESO y 3 clientes; `36777888` no tiene movimientos en el CSV).

Con `sqlcmd`:
```
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -C -i Scripts\01_CrearTablas.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -C -i Scripts\02_DatosIniciales.sql
```

## Configurar la conexión
Editar `appsettings.json` si el servidor es distinto de LocalDB:
```json
"ConnectionStrings": {
  "MovimientosDb": "Server=(localdb)\\MSSQLLocalDB;Database=MovimientosDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```
Se usa autenticación integrada de Windows: el repositorio **no contiene contraseñas**.
Opciones del batch (`Importacion`): `RutaArchivo` (por defecto `Archivos/movimientos.csv`, copiado a la carpeta de salida), `CantidadPorLote` (cada cuántas filas se hace `SaveChangesAsync`) y `MostrarDetalleEnConsola`.

## Ejecutar
```
dotnet restore
dotnet run
```
El código de salida es 0 si terminó bien y 1 si hubo un error (archivo inexistente, base inaccesible, etc.).

## Formato del archivo
`Dni;Fecha;Tipo;Importe` — separador `;`, fecha `yyyy-MM-dd`, importe con punto decimal y sin separador de miles. La primera línea es la cabecera.

## Cómo probarlo
1. Crear la base con los dos scripts (sección *Preparar la base*).
2. Revisar la cadena de conexión en `appsettings.json`.
3. Ejecutar `dotnet run` desde la carpeta del proyecto.
4. Resultado esperado con el CSV de ejemplo y la tabla `Movimientos` vacía:

```
Base accesible: 3 clientes, 2 tipos de movimiento.
Procesando archivo: ...\Archivos/movimientos.csv
OK linea 2: 30111222 INGRESO 1500,50
OK linea 3: 30111222 EGRESO 250,00
OK linea 4: 33444555 INGRESO 800,00
ERROR linea 5: Cantidad de columnas incorrecta (se esperaban 4 y llegaron 3)
ERROR linea 6: No existe un cliente con DNI 99999999
ERROR linea 7: Tipo de movimiento inexistente: TRANSFERENCIA
ERROR linea 8: Fecha invalida: '2026-13-01' (formato esperado yyyy-MM-dd)
ERROR linea 9: Importe no numerico: 'abc'
ERROR linea 10: El importe debe ser mayor a cero
ERROR linea 11: Linea vacia
ERROR linea 12: El importe debe ser mayor a cero
OK linea 13: 33444555 EGRESO 120,25

----------Resultado de la importacion----------
Filas guardadas: 4
Filas rechazadas: 8
Rechazada -> Linea 5: ... (una línea por cada rechazo, con el motivo y el texto original)

----------Resumen por cliente----------
DNI: 30111222 | Nombre: Ana Gomez | Movimientos: 2 | Ingresos: 1500,50 | Egresos: 250,00 | Saldo neto: 1250,50
DNI: 33444555 | Nombre: Bruno Perez | Movimientos: 2 | Ingresos: 800,00 | Egresos: 120,25 | Saldo neto: 679,75
```
`36777888` (Carla Diaz) no aparece porque no tiene movimientos.

### Casos de prueba incluidos en el CSV
| Línea | Caso | Resultado |
|---|---|---|
| 2, 3, 4 | Filas válidas | Guardadas |
| 5 | Faltan columnas | Rechazada |
| 6 | DNI inexistente | Rechazada |
| 7 | Tipo inexistente | Rechazada |
| 8 | Fecha inválida (`2026-13-01`) | Rechazada |
| 9 | Importe no numérico | Rechazada |
| 10 | Importe 0 | Rechazada |
| 11 | Línea vacía | Rechazada |
| 12 | Importe negativo | Rechazada |
| 13 | Tipo en minúsculas (`egreso`) | Guardada (se normaliza a mayúsculas) |

Para probar también: renombrar el CSV de la carpeta de salida y ejecutar de nuevo (mensaje de archivo inexistente y código de salida 1).

## Notas
- Cada ejecución agrega los movimientos válidos del archivo; ejecutar dos veces el mismo CSV los duplica y el resumen incluye los previos. Para reiniciar: `DELETE FROM Movimientos;`.
- Modelo Database First: las tablas se crean con los scripts SQL y las entidades/contexto de `Data/` son equivalentes a las que genera `dotnet ef dbcontext scaffold`.
- Si solo tenés un SDK/runtime más nuevo que .NET 8, para ejecutar podés usar `set DOTNET_ROLL_FORWARD=Major` (con .NET 8 instalado no hace falta).
