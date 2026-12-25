# MasterLoyalty – Instalación de base de datos

## 1. Descripción

MasterLoyalty es una aplicación web desarrollada con ASP.NET Core y Angular para la administración de tiendas, artículos, clientes y compras.

Este documento describe cómo preparar la base de datos SQL Server y configurar el entorno necesario para ejecutar el proyecto.

## 2. Requisitos previos

- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- .NET SDK 10.
- Node.js 12.22.12 y npm 6.14.16 para el entorno Angular utilizado durante el desarrollo.
- Angular CLI 11.2.19.
- Git para clonar el repositorio.

## 3. Obtener el proyecto

Clonar el repositorio:

```powershell
git clone https://github.com/gabrielestrada1983-arch/MasterLoyalty.git
```

Acceder a la carpeta del proyecto:

```powershell
cd MasterLoyalty
```

## 4. Crear la base de datos

En la raíz del repositorio se incluye el archivo:

`MasterLoyaltyDB.sql`

Este script contiene la estructura de la base de datos, tablas, relaciones, restricciones, índices y la vista de historial de ventas.

Para ejecutarlo:

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server.
3. Abrir el archivo `MasterLoyaltyDB.sql`, ubicado en la carpeta raíz del repositorio.
4. Ejecutar el script.
5. Verificar que se haya creado la base de datos `MasterLoyaltyDB`.

**Importante:** el script incluye únicamente la estructura de la base de datos. No contiene usuarios ni registros de prueba.

## 5. Configuración del backend

Desde la carpeta raíz del repositorio, acceder al proyecto Business:

```powershell
cd Business
```

Configurar la cadena de conexión mediante User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:MasterLoyaltyConnection" "Server=localhost;Database=MasterLoyaltyDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

La cadena de conexión utiliza `localhost` como ejemplo para una instancia predeterminada de SQL Server. Si se utiliza otra instancia, se debe sustituir por el nombre correspondiente.

Generar una clave JWT aleatoria y configurarla mediante User Secrets. No publicar esta clave en GitHub.

```powershell
dotnet user-secrets set "JwtSettings:SecretKey" "REEMPLAZAR_POR_UNA_CLAVE_SEGURA"
```

Sustituir el valor de ejemplo por una clave aleatoria segura de al menos 32 bytes.

## 6. Ejecutar el backend

Desde la carpeta `Business`:

```powershell
dotnet restore
dotnet run --urls http://localhost:5130
```

La API estará disponible en:

`http://localhost:5130`

Mantener esta terminal abierta mientras se utiliza la aplicación.

## 7. Configuración y ejecución del frontend

Abrir otra terminal en la carpeta raíz del repositorio y acceder a la carpeta Front:

```powershell
cd Front
```

Instalar las dependencias:

```powershell
npm install
```

Ejecutar Angular:

```powershell
ng serve
```

La aplicación estará disponible en:

`http://localhost:4200`

Mantener ambas terminales abiertas para utilizar la aplicación.

## 8. Usuarios de prueba

La base de datos se entrega sin registros de usuarios.

Para comenzar las pruebas:

1. Iniciar el backend y el frontend.
2. Registrar un usuario desde el formulario de registro.
3. El sistema asignará automáticamente el rol `Cliente` y almacenará la contraseña mediante `PasswordHasher` de ASP.NET Core.
4. Para habilitar funciones administrativas en un entorno local, se puede actualizar el rol del usuario registrado mediante SQL Server:

```sql
UPDATE dbo.Clientes
SET Rol = 'Administrador'
WHERE Correo = 'correo-del-administrador';
```

5. Verificar que el usuario tenga asignado el rol `Administrador` e iniciar sesión nuevamente para obtener un token con los permisos actualizados.

El registro público siempre asigna el rol `Cliente`. La asignación del rol administrativo debe realizarse únicamente por un administrador autorizado o durante la preparación controlada del entorno de evaluación.

No utilizar credenciales personales ni contraseñas reales en ambientes de evaluación.

## 9. Consideraciones de seguridad

- Las claves JWT se administran mediante User Secrets.
- No publicar archivos de configuración que contengan secretos.
- No incluir contraseñas ni hashes de usuarios de prueba en el repositorio.
- La cadena de conexión debe ajustarse a la instancia SQL Server de cada entorno.
- No utilizar credenciales reales en ambientes de evaluación.

## 10. Repositorio

Código fuente y documentación:

https://github.com/gabrielestrada1983-arch/MasterLoyalty.git
