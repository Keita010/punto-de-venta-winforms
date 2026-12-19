# Arquitectura

## Vista general

El sistema se divide en dos proyectos .NET y una base de datos relacional. La aplicación de escritorio concentra la interfaz WinForms; la biblioteca `PuntoDeVenta.Core` contiene las reglas de acceso a datos, seguridad, configuración y respaldo para que el código de negocio no dependa de los formularios.

```mermaid
flowchart TB
    subgraph App["PuntoDeVenta (WinForms, net10.0-windows)"]
        Forms["Formularios WinForms"]
        Print["TicketPrinter"]
    end
    subgraph Core["PuntoDeVenta.Core (net10.0)"]
        Data["Data: Articulo, Cliente, Proveedor, Usuario, DeudorService, FolioService"]
        Security["Security: PasswordHasher, AppSession"]
        Db["Database: DatabaseConfig, DatabaseConnection, DatabaseBackup"]
    end
    DB[("MySQL / MariaDB")]
    Tools["mysqldump / mysql en PATH"]
    Printer["Impresora de Windows"]

    Forms --> Data
    Forms --> Security
    Forms --> Db
    Forms --> Print
    Data --> Db
    Db --> DB
    Db --> Tools
    Tools --> DB
    Print --> Printer
```

| Proyecto | Framework | Responsabilidad |
| -------- | --------- | --------------- |
| `src/PuntoDeVenta` | `net10.0-windows` | Formularios WinForms, recursos gráficos, impresión de tickets y punto de entrada. |
| `src/PuntoDeVenta.Core` | `net10.0` | Entidades y consultas SQL, cálculo de folios, autenticación, sesión, configuración y respaldo. |
| `tests/PuntoDeVenta.Tests` | `net10.0` | Pruebas unitarias de la biblioteca Core con xUnit. |

## Capas

- **Formularios (`src/PuntoDeVenta/Forms`)**: capturan la entrada, validan campos, muestran mensajes y actualizan las tablas. No construyen SQL; delegan en las clases de Core. `Dialogs` centraliza los cuadros de mensaje y `GridStyle` aplica el formato común a los catálogos.
- **Datos (`src/PuntoDeVenta.Core/Data`)**: `Cliente`, `Proveedor` y `Articulo` implementan operaciones CRUD; `Usuario` autentica y administra cuentas; `DeudorService` registra cargos a crédito; `FolioService` calcula el siguiente código disponible por tabla.
- **Seguridad (`src/PuntoDeVenta.Core/Security`)**: `PasswordHasher` genera y verifica hashes PBKDF2-SHA256 con 600 000 iteraciones, sal aleatoria de 16 bytes y comparación en tiempo constante. `AppSession` conserva usuario y rol de la sesión actual.
- **Base de datos (`src/PuntoDeVenta.Core/Database`)**: `DatabaseConfig` lee las variables `POS_DB_*`; `DatabaseConnection` abre conexiones con `MySqlConnector` y libera la conexión si falla la apertura; `DatabaseBackup` ejecuta `mysqldump` y `mysql`.
- **Impresión (`src/PuntoDeVenta/Printing`)**: `TicketPrinter` compone el ticket en un `PrintDocument` de 72 mm de ancho, con fuente Lucida Console de 6 pt y líneas de hasta 35 caracteres.

## Modelo de datos

El esquema está en `database/schema.sql`. Todas las tablas usan InnoDB y `utf8mb4`.

| Tabla | Clave primaria | Columnas relevantes |
| ----- | -------------- | ------------------- |
| `usuarios` | `usuario` | `clave` (hash PBKDF2, hasta 255 caracteres), `rol` (`ADMINISTRADOR`, `SUPERVISOR`, `OPERADOR`). |
| `clientes` | `codigo` | `rfc`, `nombre`, `direccion`, `telefono` (10 dígitos), `email`. |
| `proveedores` | `codigo` | `rfc`, `nombre`, `direccion`, `telefono`, `email`. |
| `articulos` | `codigo` | `descripcion`, `pcompra`, `pventa`, `existencia`, `stockmin`, `stockmax` (DECIMAL 12,2), `codproveedor`. |
| `deudores` | `codcliente` | `deuda` (DECIMAL 12,2). |

`deudores.codcliente` corresponde a `clientes.codigo` por convención de la aplicación; no hay llave foránea. Para evitar saldos huérfanos, `Cliente.Eliminar` consulta si el cliente tiene `deuda > 0` y lanza una excepción antes de borrar.

## Flujos principales

### Inicio de sesión

`LoginForm` solicita usuario y contraseña y llama a `Usuario.Autenticar`. La consulta busca el hash y el rol del usuario; `PasswordHasher.Verify` reconstruye el hash con la sal guardada y compara con `CryptographicOperations.FixedTimeEquals`. Si coincide, `AppSession.Iniciar` guarda los datos y se abre `MenuForm`. Ante un error de conexión se muestra un mensaje que apunta a las variables `POS_DB_*`.

### Catálogos

Los formularios de catálogos cargan `Reporte()` en un `DataGridView`. Al capturar un código y presionar Enter se ejecuta `Consulta`, que llena los campos o prepara un registro nuevo con el folio siguiente. Guardar, modificar y eliminar usan comandos parametrizados y actualizan la tabla. Las excepciones de base de datos se presentan mediante `Dialogs.Error`.

### Ventas

`VentasForm` mantiene la venta actual en memoria en una lista de `LineaVenta`. El flujo es:

1. Se captura el código de cliente (`0` equivale a público general).
2. Se capturan código de artículo y cantidad; se valida que la cantidad no supere la existencia y se agrega el importe a la venta.
3. Con Escape en el campo de artículo se muestran subtotal, IVA (0.00) y total.
4. Si el pago es menor al total y el cliente no es público general, se ofrecen los botones para cargar la diferencia a crédito o rechazarla. El cargo se guarda con `INSERT ... ON DUPLICATE KEY UPDATE deuda = deuda + @cantidad` en `deudores`.
5. Si el pago cubre el total, se calcula el cambio, se imprime el ticket y se reinicia el formulario para la siguiente venta. Escape en el campo de pago regresa a la captura de artículos; Escape en el campo de cliente cierra la ventana.

Las ventas no se guardan en una tabla histórica. El único dato persistente de una venta es el adeudo cuando se elige crédito; el ticket impreso es el comprobante.

### Ticket

`VentasForm.ImprimirTicket` obtiene el nombre de la impresora desde `POS_PRINTER` o desde `PrinterSettings.PrinterName`. Si no hay una impresora válida, muestra el error y no imprime. El encabezado del ticket usa datos ficticios de ejemplo (`Sucursal Centro - Av. Ejemplo 123`, `Tel: 555-0100`). `TicketPrinter` dibuja encabezado, artículos, totales y pie con ajuste de línea.

### Respaldo y restauración

Solo están disponibles para el rol `ADMINISTRADOR`, tanto en el menú como en `MenuForm.ExigirAdministrador`. `DatabaseBackup`:

- Usa `ProcessStartInfo.ArgumentList` en lugar de concatenar una cadena de comandos.
- No invoca `cmd.exe` (`UseShellExecute = false`, `CreateNoWindow = true`).
- Pasa la contraseña mediante la variable de entorno `MYSQL_PWD` del proceso hijo, nunca como argumento.
- Ejecuta `mysqldump --single-transaction --no-tablespaces --result-file=...` para respaldar y `mysql` con la entrada estándar redirigida desde el archivo para restaurar.
- Revisa el código de salida y el error estándar para informar fallos.

## Decisiones de diseño y compromisos

- **Acceso síncrono a datos**: la aplicación es de escritorio y de un solo usuario por equipo; se prefirió mantener llamadas síncronas con `using` para no reescribir los eventos de WinForms a `async/await`.
- **Contraseñas**: PBKDF2-SHA256 con 600 000 iteraciones es adecuado para una aplicación local sin dependencias adicionales; el formato guardado es `PBKDF2-SHA256$iteraciones$sal$hash` en Base64.
- **Configuración por entorno**: evita credenciales en el código y facilita usar otra instancia de MySQL/MariaDB sin recompilar.
- **Datos numéricos**: precios, existencias y deudas usan `decimal` en C# y `DECIMAL(12,2)` en SQL para evitar errores de redondeo de punto flotante.
- **Errores**: los manejadores de eventos atrapan excepciones y muestran mensajes; además `Program` registra `Application.ThreadException` para errores no controlados.
- **Diseñadores WinForms**: los archivos `.Designer.cs` conservan el estilo generado por Visual Studio; el código escrito a mano sigue un límite de 100 columnas, nombres descriptivos y sin comentarios que repitan la línea siguiente.
- **Limitaciones conocidas**: no hay historial de ventas, IVA distinto de cero, compras, devoluciones, reportes ni facturación electrónica; el respaldo depende de que `mysqldump` y `mysql` estén en el `PATH`; el ejecutable no está firmado digitalmente.

## Pruebas

Las pruebas unitarias cubren el hash y verificación de contraseñas (incluido el hash de ejemplo del esquema), la lectura y validación de variables de entorno, la construcción segura de argumentos para respaldo/restauración y las validaciones de `FolioService` y `DeudorService`. Durante la preparación de la versión 1.0.0 también se verificaron manualmente los flujos de inicio de sesión, catálogos, venta de contado, venta a crédito, bloqueo de eliminación con saldo pendiente y respaldo/restauración ejecutando el binario `win-x64` con Wine contra MariaDB 11.8. La compilación y las pruebas unitarias se ejecutan en Windows mediante GitHub Actions.
