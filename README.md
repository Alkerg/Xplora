# Xplora

Catálogo de productos con autenticación por roles.

- **backend**: API REST en ASP.NET Core (.NET 10), Dapper y SQL Server, con autenticación JWT
- **frontend**: Angular 22, Angular Material y Tailwind CSS.

**Requisitos:** .NET SDK 10, Node.js 22 o superior y acceso a SQL Server.

## Base de datos

Crea una base de datos vacía en SQL Server y ejecuta sobre ella el script `DatabaseQueries.sql`, que está en la raíz del proyecto. El script crea las tablas y los procedimientos almacenados, e inserta categorías y marcas de ejemplo.

```bash
sqlcmd -S <servidor> -d <base-de-datos> -U <usuario> -P <contraseña> -i DatabaseQueries.sql
```

## Backend

### Variables de entorno

| Clave | Variable de entorno | Obligatoria | Descripción |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | Sí | Cadena de conexión a SQL Server |
| `Jwt:Key` | `Jwt__Key` | Sí | Clave de firma JWT |
| `SeedAdmin:Email` / `SeedAdmin:Password` | `SeedAdmin__Email` / `SeedAdmin__Password` | No | Admin que se crea al arrancar si no existe |
| `SeedUser:Email` / `SeedUser:Password` | `SeedUser__Email` / `SeedUser__Password` | No | Usuario que se crea al arrancar si no existe |

En desarrollo se pueden definir con *user secrets*:

```bash
cd backend/Xplora
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:<servidor>,1433;Initial Catalog=<base-de-datos>;User ID=<usuario>;Password=<contraseña>;Encrypt=True;Connection Timeout=120;"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<clave-de-al-menos-32-caracteres>"
dotnet user-secrets set "SeedAdmin:Email" "admin@admin.com"
dotnet user-secrets set "SeedAdmin:Password" "admin123!"
dotnet user-secrets set "SeedUser:Email" "user@user.com"
dotnet user-secrets set "SeedUser:Password" "user123!"
```

### Ejecutar

```bash
cd backend/Xplora
dotnet run --launch-profile https
```

La API se sirve en `https://localhost:7205` y Swagger en `/swagger`. Usa el perfil `https`, porque la cookie de sesión solo funciona sobre HTTPS.

## Frontend

La URL de la API (`apiBaseUrl`) se define en `frontend/src/environments/`. Por defecto es `https://localhost:7205`.

### Ejecutar

```bash
cd frontend
npm install
npm start o ng serve
```

La aplicación se abre en `http://localhost:4200`.

## Usuarios de prueba

| Rol | Email | Contraseña |
|---|---|---|
| Admin | `admin@admin.com` | `admin123!` | 
| Usuario | `user@user.com` | `user123!` |
