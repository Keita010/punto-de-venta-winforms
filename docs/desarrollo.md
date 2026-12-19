# Guía de desarrollo

Esta guía es para quien va a compilar, probar o publicar el proyecto. Si solo quieres usar la aplicación, consulta el [README](../README.md) y descarga el ejecutable desde Releases.

## Estructura

- `src/PuntoDeVenta`: aplicación WinForms (`net10.0-windows`).
- `src/PuntoDeVenta.Core`: biblioteca de datos, seguridad, configuración y respaldo (`net10.0`).
- `tests/PuntoDeVenta.Tests`: pruebas unitarias xUnit (`net10.0`).
- `database/schema.sql`: esquema y datos ficticios de demostración.
- `PuntoDeVenta.slnx`: solución de .NET 10 que agrupa los tres proyectos.

## Requisitos de desarrollo

- .NET SDK 10.0 o superior.
- MySQL 8.0+ o MariaDB 10.5+ para las pruebas de integración manuales.
- Cliente de MySQL/MariaDB con `mysqldump` y `mysql` en el `PATH` para probar respaldo y restauración.
- Para ejecutar la interfaz en Windows: Windows 10/11 x64. Las pruebas unitarias corren en Windows, Linux o macOS porque solo referencian `PuntoDeVenta.Core`.

## Base de datos local

Con Docker, una opción rápida para las pruebas:

```bash
docker run -d --name pos-dev-db \
  -e MARIADB_ROOT_PASSWORD=rootpw \
  -p 127.0.0.1:3307:3306 \
  mariadb:11.8

docker exec -i pos-dev-db mariadb -uroot -prootpw < database/schema.sql

docker exec pos-dev-db mariadb -uroot -prootpw -e "
  CREATE USER 'pos_user'@'%' IDENTIFIED BY 'pos_demo';
  GRANT ALL PRIVILEGES ON bdpymes.* TO 'pos_user'@'%';
  FLUSH PRIVILEGES;"
```

Después configura las variables en la terminal donde ejecutes la aplicación:

```powershell
$env:POS_DB_HOST = "127.0.0.1"
$env:POS_DB_PORT = "3307"
$env:POS_DB_USER = "pos_user"
$env:POS_DB_PASSWORD = "pos_demo"
$env:POS_DB_NAME = "bdpymes"
$env:POS_PRINTER = "Microsoft Print to PDF" # opcional
```

El script `database/schema.sql` crea el usuario de demostración `admin` con la contraseña `admin123`. Ese hash se usa también en las pruebas unitarias para comprobar que el formato del esquema coincide con `PasswordHasher`.

## Compilar y probar

```bash
dotnet restore PuntoDeVenta.slnx
dotnet build PuntoDeVenta.slnx -c Release --nologo
dotnet test tests/PuntoDeVenta.Tests/PuntoDeVenta.Tests.csproj -c Release --no-build --nologo
```

En Linux o macOS el proyecto WinForms no se puede ejecutar, pero sí compilar y publicar si se define `EnableWindowsTargeting` (el proyecto ya lo incluye). Las pruebas unitarias no necesitan base de datos ni interfaz gráfica.

## Publicar el ejecutable

La publicación que se usa en las versiones es autocontenida, de un solo archivo y para Windows x64. No requiere que el equipo destino tenga instalado .NET.

```powershell
dotnet publish src/PuntoDeVenta/PuntoDeVenta.csproj -c Release -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -p:DebugType=none `
  -p:DebugSymbols=false `
  -o publish/win-x64
```

Calcula el checksum del archivo generado:

```powershell
$hash = (Get-FileHash .\publish\win-x64\PuntoDeVenta.exe -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  PuntoDeVenta.exe" | Set-Content .\publish\win-x64\PuntoDeVenta.exe.sha256 -Encoding ascii
```

El flujo de `.github/workflows/ci.yml` hace estos mismos pasos en `windows-latest` y sube el ejecutable como artefacto temporal de CI.

## Pruebas manuales recomendadas antes de publicar

1. **Acceso**: credenciales incorrectas muestran un aviso; `admin` / `admin123` entra al menú.
2. **Catálogos**: crear, consultar por código, modificar y eliminar en clientes, proveedores y artículos. En usuarios, crear un usuario y verificar que la contraseña no se guarda en texto plano.
3. **Permisos**: con un usuario `SUPERVISOR` u `OPERADOR`, el catálogo de usuarios no aparece y respaldo/restauración están deshabilitados.
4. **Venta de contado**: cliente `1`, artículo `1`, cantidad `3`, Escape, pago `200`. Se muestra el cambio y, si hay impresora configurada, se imprime el ticket y el folio avanza.
5. **Venta a crédito**: cliente `2`, artículo `5`, cantidad `4`, pago menor al total. Al cargar el crédito aumenta `deudores.deuda` una sola vez.
6. **Validaciones**: cantidad mayor a la existencia, pago insuficiente con cliente `0`, campos vacíos y stock máximo menor al mínimo.
7. **Protección de datos**: intentar eliminar un cliente con adeudo; intentar eliminar el usuario de la sesión y el último administrador.
8. **Respaldo y restauración**: desde una cuenta administradora, respaldar a un archivo `.sql`, borrar un registro y restaurar para comprobar que vuelve.

## Consideraciones de estilo

- El código escrito a mano usa llaves en línea nueva, nombres descriptivos en español y líneas de hasta 100 columnas.
- Los archivos `*.Designer.cs` los genera Visual Studio; se permite que sus líneas sean más largas, pero se limpian eventos y controles sin uso.
- Las consultas usan parámetros (`@nombre`) y las conexiones se abren con `DatabaseConnection.Open()` dentro de `using`.
- No se versionan credenciales, respaldos `.sql` reales, capturas de negocios reales ni archivos de configuración local de Visual Studio.

## Publicar una versión

1. Actualiza `CHANGELOG.md` y la versión en `src/PuntoDeVenta/PuntoDeVenta.csproj` si cambia.
2. Ejecuta compilación, pruebas y publicación.
3. Crea el tag y la release en GitHub con el ejecutable renombrado como `PuntoDeVenta-v1.0.0-win-x64.exe` y su archivo `.sha256`.
4. Verifica que el flujo de CI en `windows-latest` termine en verde.
