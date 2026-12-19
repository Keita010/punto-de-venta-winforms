# Historial de cambios

Todos los cambios relevantes de este proyecto se documentan en este archivo. El formato sigue las recomendaciones de [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto usa [Versionado Semántico](https://semver.org/lang/es/).

## [1.0.0] - 2026-12-18

Primera versión pública del sistema, modernizada y saneada.

### Añadido

- Inicio de sesión con contraseñas cifradas mediante PBKDF2-SHA256 (600 000 iteraciones, sal aleatoria y comparación en tiempo constante).
- Control de acceso por rol: los catálogos de usuarios y las funciones de respaldo y restauración quedan reservados para `ADMINISTRADOR`.
- Proyecto `PuntoDeVenta.Core` con la capa de datos, configuración, seguridad y respaldo, separado de la aplicación WinForms.
- Configuración de la conexión a MySQL/MariaDB mediante variables de entorno `POS_DB_HOST`, `POS_DB_PORT`, `POS_DB_USER`, `POS_DB_PASSWORD` y `POS_DB_NAME`.
- Selección de impresora para tickets con la variable `POS_PRINTER` o la impresora predeterminada de Windows.
- Esquema SQL en `database/schema.sql` con las tablas `usuarios`, `clientes`, `proveedores`, `articulos` y `deudores`, además de datos de demostración ficticios.
- Respaldo y restauración de la base de datos con `mysqldump` y `mysql`, usando `ProcessStartInfo.ArgumentList` y `MYSQL_PWD` sin involucrar `cmd.exe`.
- Validaciones en formularios: campos obligatorios, teléfonos numéricos, precios y existencias no negativos, stock máximo mayor o igual al mínimo y existencia suficiente al vender.
- Bloqueo para eliminar clientes con saldo pendiente, al usuario con la sesión activa y al último administrador.
- Pruebas unitarias con xUnit para el hash de contraseñas, la configuración de entorno, los argumentos de respaldo/restauración y validaciones de datos.
- Flujo de integración continua en GitHub Actions sobre Windows que compila, ejecuta las pruebas y publica el ejecutable.
- Documentación de arquitectura y desarrollo, capturas de la aplicación, banner del proyecto, plantillas de issues y política de seguridad.
- Recursos gráficos propios para el icono, la pantalla de acceso y el panel lateral de ventas.

### Cambiado

- Migración de .NET Framework 4.0 a .NET 10 LTS (`net10.0-windows` para la aplicación y `net10.0` para la biblioteca Core).
- Sustitución de `MySql.Data` y la referencia externa `lib01.dll` por `MySqlConnector` 3.0.0 con consultas parametrizadas.
- Migración a proyectos con formato SDK, con publicación autocontenida de un solo archivo para `win-x64`.
- Capa de datos reescrita con `using` para liberar conexiones, lectores y comandos.
- Importes y existencias manejados con `decimal` en lugar de `float`.
- Uso de `DatabaseConnection.Open()` y nombres descriptivos en formularios y clases (`LoginForm`, `MenuForm`, `ArticulosForm`, `ClientesForm`, `ProveedoresForm`, `UsuariosForm`, `VentasForm`, `PasswordHasher`, `Articulo`, `Cliente`, etc.).
- Menú principal y pantalla de acceso con mejor jerarquía visual y mensajes de estado de sesión.
- Tablas de catálogos con encabezados en español, formato numérico y selección de fila completa.

### Corregido

- El inicio de sesión ahora valida usuario y contraseña contra la base de datos; antes el botón de acceso abría el menú sin autenticar.
- Las ventas a crédito registran el cargo con `INSERT ... ON DUPLICATE KEY UPDATE`; antes se insertaba un parámetro `@deu` inexistente y fallaba al crear un deudor nuevo.
- El ticket a crédito ya no falla por `lblcambio` sin inicializar.
- La eliminación de artículos compara correctamente el resultado y funciona.
- Los catálogos normalizan las columnas `direccion` y `email` de `proveedores` (el esquema anterior usaba `dirección` y `e-mail`).
- La consulta y los formularios de catálogos llenan las celdas por nombre de columna y respetan el orden real de los datos.
- Las conexiones, adaptadores y documentos de impresión se liberan correctamente.
- La impresora del ticket dejó de estar fija en `Microsoft Print to PDF`.
- Se corrigió el foco inicial de los formularios y el ciclo de venta para permitir ventas consecutivas sin reiniciar la aplicación.
- Se eliminaron referencias a controles y eventos inexistentes en los archivos de diseñador.

### Seguridad

- Se eliminaron credenciales de MySQL escritas en el código y en el archivo de proyecto.
- Se eliminó el SQL construido por concatenación de `lib01` y de los métodos antiguos.
- Las contraseñas de usuarios dejaron de guardarse en texto plano; los hashes usan `varchar(255)`.
- Se retiraron del repositorio los respaldos SQL, imágenes del local real, datos personales y el número telefónico del negocio original.
- Todos los datos de demostración y las imágenes del proyecto son ficticios o propios.

### Eliminado

- Dependencia de `Microsoft.VisualBasic.PowerPacks`, `MySql.Data 6.5.4` y `lib01.dll`.
- Formulario duplicado de usuarios sin uso, código muerto, comentarios que repetían la línea siguiente y líneas sobreextendidas en el código propio.
- Archivos de Visual Studio (`bin`, `obj`, `.vs`, `.suo`) de la copia de trabajo.

[1.0.0]: https://github.com/Keita010/punto-de-venta-winforms/releases/tag/v1.0.0
