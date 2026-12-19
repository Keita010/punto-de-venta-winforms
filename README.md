![Punto de Venta](docs/banner.png)

# Punto de Venta

[![Última versión](https://img.shields.io/github/v/release/Keita010/punto-de-venta-winforms?display_name=tag&style=for-the-badge&label=Release)](https://github.com/Keita010/punto-de-venta-winforms/releases/latest)
[![.NET 10](https://img.shields.io/badge/.NET-10%20LTS-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)](#requisitos)
[![MySQL / MariaDB](https://img.shields.io/badge/MySQL%208%20%7C%20MariaDB%2010.5%2B-4479A1?style=for-the-badge&logo=mysql&logoColor=white)](#requisitos)
[![Licencia MIT](https://img.shields.io/badge/Licencia-MIT-2ea44f?style=for-the-badge)](LICENSE)
[![CI](https://github.com/Keita010/punto-de-venta-winforms/actions/workflows/ci.yml/badge.svg)](https://github.com/Keita010/punto-de-venta-winforms/actions/workflows/ci.yml)

Punto de Venta es una aplicación de escritorio para Windows pensada para negocios pequeños. Reúne el catálogo de clientes, proveedores y artículos, la captura de ventas con impresión de ticket y el control de compras a crédito. La interfaz está hecha con Windows Forms sobre .NET 10 y la información se guarda en MySQL o MariaDB.

El proyecto empezó como práctica individual de Tercer semestre. Esta versión 1.0.0 reúne la corrección de seguridad, la migración a .NET 10 y la documentación necesaria para publicarlo con licencia MIT.

## Capturas

| | |
| :---: | :---: |
| <img src="screenshots/login.png" width="420" alt="Pantalla de inicio de sesión"> <br> **Inicio de sesión** | <img src="screenshots/menu.png" width="420" alt="Menú principal"> <br> **Menú principal** |
| <img src="screenshots/ventas.png" width="420" alt="Venta en curso"> <br> **Venta en curso** | <img src="screenshots/ventas-totales.png" width="420" alt="Pago y totales"> <br> **Pago y totales** |
| <img src="screenshots/ventas-credito.png" width="420" alt="Cargo a crédito"> <br> **Cargo a crédito** | <img src="screenshots/articulos.png" width="420" alt="Catálogo de artículos"> <br> **Catálogo de artículos** |
| <img src="screenshots/clientes.png" width="420" alt="Catálogo de clientes"> <br> **Catálogo de clientes** | <img src="screenshots/proveedores.png" width="420" alt="Catálogo de proveedores"> <br> **Catálogo de proveedores** |

## Características

- **Acceso con roles.** El inicio de sesión valida usuario y contraseña contra la base de datos. Las contraseñas se guardan con PBKDF2-SHA256 (600 000 iteraciones y sal aleatoria). Los roles disponibles son `ADMINISTRADOR`, `SUPERVISOR` y `OPERADOR`.
- **Catálogos completos.** Clientes, proveedores, artículos y usuarios permiten alta, consulta por código, modificación y eliminación, con validaciones antes de guardar.
- **Ventas de contado y a crédito.** Se valida la existencia del artículo, se calcula el cambio y, cuando el pago no cubre el total, se puede cargar la diferencia al saldo del cliente.
- **Ticket impreso.** El ticket incluye datos del negocio, artículos, subtotal, IVA, total, pago y cambio. La impresora se toma de `POS_PRINTER` o de la impresora predeterminada de Windows.
- **Respaldo y restauración.** Desde el menú de Utilidades, solo para administradores, se puede generar un respaldo `.sql` o restaurar uno existente con `mysqldump` y `mysql`.
- **Configuración por variables de entorno.** La conexión a la base de datos no tiene credenciales escritas en el código.
- **Pruebas y CI.** Las pruebas unitarias usan xUnit y GitHub Actions compila, ejecuta las pruebas y publica el ejecutable en un runner de Windows.

## Requisitos

- Windows 10 u 11 de 64 bits.
- MySQL 8.0 o MariaDB 10.5 en adelante.
- Para respaldar y restaurar desde la aplicación: `mysqldump` y `mysql` disponibles en el `PATH` (vienen con el cliente de MySQL/MariaDB).
- Una impresora instalada en Windows si vas a imprimir tickets.
- El ejecutable de Releases es autocontenido; no necesitas instalar .NET por separado.

## Descarga

La versión más reciente está en [GitHub Releases](https://github.com/Keita010/punto-de-venta-winforms/releases/latest). Cada versión publica:

- `PuntoDeVenta-v1.0.0-win-x64.exe`: aplicación completa para Windows x64.
- `PuntoDeVenta-v1.0.0-win-x64.exe.sha256`: suma de comprobación SHA-256.

Para verificar la descarga en PowerShell:

```powershell
Get-FileHash .\PuntoDeVenta-v1.0.0-win-x64.exe -Algorithm SHA256
```

El resultado debe coincidir con el hash del archivo `.sha256`. El ejecutable no está firmado con un certificado de código, así que Windows SmartScreen puede mostrar un aviso la primera vez que se abre.

## Puesta en marcha

### 1. Crear la base de datos

Importa el esquema incluido en `database/schema.sql`:

```bash
mysql -u root -p < database/schema.sql
```

El script crea la base `bdpymes`, las tablas `usuarios`, `clientes`, `proveedores`, `articulos` y `deudores`, y carga datos de ejemplo ficticios. Después crea un usuario para la aplicación:

```sql
CREATE USER 'pos_user'@'localhost' IDENTIFIED BY 'cambia-esta-clave';
GRANT ALL PRIVILEGES ON bdpymes.* TO 'pos_user'@'localhost';
FLUSH PRIVILEGES;
```

Puedes usar otro usuario siempre que tenga permisos para leer y escribir en `bdpymes`.

### 2. Configurar las variables de entorno

En PowerShell, antes de abrir el ejecutable:

```powershell
$env:POS_DB_HOST = "127.0.0.1"
$env:POS_DB_PORT = "3306"
$env:POS_DB_USER = "pos_user"
$env:POS_DB_PASSWORD = "cambia-esta-clave"
$env:POS_DB_NAME = "bdpymes"
```

| Variable | Valor predeterminado | Descripción |
| -------- | -------------------- | ----------- |
| `POS_DB_HOST` | `127.0.0.1` | Servidor de MySQL o MariaDB. |
| `POS_DB_PORT` | `3306` | Puerto del servidor. |
| `POS_DB_USER` | `pos_user` | Usuario de la base de datos. |
| `POS_DB_PASSWORD` | vacío | Contraseña del usuario. |
| `POS_DB_NAME` | `bdpymes` | Nombre de la base de datos. |
| `POS_PRINTER` | impresora predeterminada | Nombre exacto de la impresora para tickets. |

### 3. Iniciar sesión

La base de ejemplo incluye el usuario `admin` con la contraseña `admin123` y rol `ADMINISTRADOR`. Esa contraseña es pública; antes de usar datos reales crea otro administrador en el catálogo de Usuarios, inicia sesión con él y elimina la cuenta de ejemplo.

### 4. Abrir la aplicación

Ejecuta `PuntoDeVenta.exe`. La aplicación abre la pantalla de acceso; si la conexión falla, revisa que MySQL/MariaDB esté activo y que las variables `POS_DB_*` correspondan a tu servidor.

## Uso

### Catálogos

En el menú **Catálogos** están Clientes, Proveedores, Artículos y Usuarios. En cada pantalla puedes escribir un código y presionar Enter para consultarlo. Si el registro no existe, la aplicación propone el siguiente folio y habilita **Guardar**. Al seleccionar una fila de la tabla se cargan sus datos y se habilitan **Modificar** y **Eliminar**.

Los teléfonos aceptan solo dígitos. En artículos, los precios y existencias no pueden ser negativos y el stock máximo debe ser mayor o igual al stock mínimo.

### Ventas

1. Escribe el código del cliente y presiona Enter. El código `0` corresponde a público general.
2. Captura el código del artículo y Enter; después la cantidad y Enter. La cantidad no puede superar la existencia disponible.
3. Con Escape en el campo de artículo se pasa al panel de totales.
4. Si el pago cubre el total, se muestra el cambio, se imprime el ticket y se abre una venta nueva automáticamente.
5. Si el pago es menor y el cliente no es público general, aparecen los botones **Cargar ... al cliente** y **No Crédito**. El primero suma la diferencia al saldo del cliente en `deudores`.
6. Escape en el campo de pago regresa a la captura de artículos. Escape en el campo de cliente cierra la ventana de ventas y vuelve al menú.

### Roles y usuarios

<img src="screenshots/usuarios.png" width="420" alt="Catálogo de usuarios">

El rol `ADMINISTRADOR` ve el catálogo de Usuarios y tiene habilitados Respaldar BD y Restaurar BD. Los roles `SUPERVISOR` y `OPERADOR` pueden usar los catálogos y Ventas, pero no administrar usuarios ni respaldos. La aplicación impide eliminar al usuario con la sesión activa y al último administrador.

### Respaldo y restauración

En **Utilidades → Respaldar BD** se elige la ruta del archivo `.sql`. **Restaurar BD** pide confirmación porque reemplaza los datos actuales. Ambas opciones requieren que `mysqldump` y `mysql` estén en el `PATH` y que el usuario de base de datos tenga permisos suficientes sobre `bdpymes`.

## Datos de demostración

| Elemento | Contenido |
| -------- | --------- |
| Base de datos | `bdpymes` |
| Usuario inicial | `admin` / `admin123` (`ADMINISTRADOR`) |
| Clientes | 2 registros ficticios: María López Mendoza y Carlos Ramírez Soto |
| Proveedores | 2 registros ficticios |
| Artículos | 5 productos de ejemplo con precios y existencias |
| Deudores | El cliente 2 tiene un saldo inicial de `$150.00` |

Todos los nombres, correos, teléfonos y direcciones son ficticios y usan dominios reservados (`example.com` y `.test`). El encabezado del ticket también usa datos de ejemplo (`Sucursal Centro - Av. Ejemplo 123`, teléfono `555-0100`).

## Estructura del proyecto

```text
.
├── database/
│   └── schema.sql               # Esquema y datos ficticios de demostración
├── docs/
│   ├── arquitectura.md          # Diseño, flujos y decisiones técnicas
│   ├── banner.png               # Banner del README
│   └── desarrollo.md            # Compilación, pruebas y publicación
├── screenshots/                 # Capturas de la aplicación (datos ficticios)
├── src/
│   ├── PuntoDeVenta/            # Aplicación WinForms (.NET 10)
│   │   ├── Forms/
│   │   ├── Printing/
│   │   ├── Properties/
│   │   ├── Resources/
│   │   └── Program.cs
│   └── PuntoDeVenta.Core/       # Datos, seguridad, configuración y respaldo
│       ├── Data/
│       ├── Database/
│       └── Security/
├── tests/
│   └── PuntoDeVenta.Tests/      # Pruebas unitarias xUnit
├── .github/workflows/ci.yml     # Integración continua en Windows
├── CHANGELOG.md
├── LICENSE
├── PuntoDeVenta.slnx
└── README.md
```

## Documentación

- [Arquitectura](docs/arquitectura.md): capas, modelo de datos, flujos de venta, ticket y respaldo.
- [Guía de desarrollo](docs/desarrollo.md): requisitos para programar, compilar, probar y publicar.
- [Historial de cambios](CHANGELOG.md): qué cambió en la versión 1.0.0.
- [Política de seguridad](SECURITY.md): cómo reportar una vulnerabilidad.

## Seguridad

El repositorio no incluye credenciales reales, respaldos de producción ni fotografías de negocios. Las capturas y los datos de ejemplo se prepararon con información ficticia.

- Las contraseñas se almacenan como hash PBKDF2-SHA256; nunca en texto plano.
- La conexión se configura con variables de entorno y las consultas usan parámetros.
- Las conexiones, comandos y lectores se liberan con `using`.
- El respaldo y la restauración están limitados al rol administrador; el proceso usa `ArgumentList`, no abre una consola de `cmd.exe` y pasa la contraseña por `MYSQL_PWD`.
- Si encuentras un problema de seguridad, sigue las indicaciones de [SECURITY.md](SECURITY.md) y evita publicar datos sensibles en un issue.

## Alcance y limitaciones

- Las ventas no se guardan en una tabla de historial. Cuando se elige crédito, el saldo queda en `deudores`; en contado, el comprobante es el ticket impreso.
- El IVA se muestra en `0.00` y los precios capturados se tratan como importe total, igual que en el proyecto original.
- No incluye módulos de compras, devoluciones, reportes, facturación electrónica ni control de múltiples sucursales.
- La base de datos se consulta de forma síncrona; está pensada para una caja o equipo local.
- Si la impresora no está disponible al cobrar, la aplicación muestra el error y la venta en pantalla no se conserva; conviene verificar `POS_PRINTER` antes de vender.
- El respaldo y la restauración dependen de las herramientas de línea de comandos de MySQL/MariaDB instaladas en el equipo.

## Autor

Código y mantenimiento: [Keita010](https://github.com/Keita010).

Desarrollado de forma individual como proyecto de Tercer semestre y actualizado para su publicación como código abierto.

## Licencia

Este proyecto se distribuye bajo la licencia [MIT](LICENSE). Copyright © 2026 Keita010.

Las dependencias de terceros conservan sus propias licencias: MySqlConnector (MIT), .NET (MIT), xUnit (Apache 2.0), Microsoft.NET.Test.Sdk (MIT) y coverlet (MIT).
