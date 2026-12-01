# 🎓 Sistema Escolar Web

Sistema web para la administración de una institución educativa, hecho con **ASP.NET Core MVC (.NET 8)** y **Entity Framework Core**. Funciona con **SQL Server** o **PostgreSQL**.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)

<!-- Agrega aquí una captura: ![Pantalla principal](docs/captura.png) -->

## ✨ Funcionalidades

**Gestión académica**
- Carreras, materias, aulas y grupos
- Periodos escolares y asignación de grupos por periodo
- Alumnos, maestros y coordinadores de carrera
- Inscripciones, calificaciones, horarios y asistencias

**Gestión financiera**
- Conceptos de pago, pagos y adeudos de alumnos

**Seguridad y usuarios**
- Inicio de sesión con cookies y contraseñas cifradas con **BCrypt**
- Bloqueo temporal de la cuenta tras 5 intentos fallidos (15 minutos)
- **Roles y permisos dinámicos por módulo**: un filtro global revisa en cada petición si el rol del usuario puede entrar al controlador solicitado. El administrador tiene acceso total.
- Alcance por usuario: cada coordinador ve solo la información de su carrera
- Asistente de alta de usuarios en 3 pasos, restablecimiento y cambio de contraseña
- Bitácora de accesos
- Menú lateral que se arma según los permisos del usuario

## 🛠️ Tecnologías

| Capa | Tecnología |
|------|------------|
| Backend | C#, ASP.NET Core MVC (.NET 8) |
| Acceso a datos | Entity Framework Core 8 |
| Base de datos | SQL Server o PostgreSQL (se elige en la configuración) |
| Seguridad | Autenticación por cookies, BCrypt.Net-Next |
| Frontend | Razor Views, Bootstrap, jQuery Validation |

## 📁 Estructura

```
Controllers/      Controladores MVC (uno por módulo)
Filters/          AutorizacionDinamicaFilter: permisos por módulo
Helpers/          Generación y cifrado de contraseñas
Models/           Entidades y DbContext de EF Core
Services/         Autenticación, permisos, sesiones y usuarios
ViewComponents/   Menú lateral según los permisos
ViewModels/       Modelos para formularios y asistentes
Views/            Vistas Razor
```

## 🚀 Cómo ejecutarlo

### Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express sirve) o PostgreSQL

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/JohnLopezo/SistemaEscolarWeb.git
   cd SistemaEscolarWeb
   ```

2. Crea la base de datos `SistemaEscolar` con el script del esquema.
   <!-- TODO: indicar dónde está el script .sql y el usuario administrador inicial -->

3. Elige el proveedor en `appsettings.json` (`"SqlServer"` o `"PostgreSql"`):
   ```json
   "DatabaseProvider": "SqlServer"
   ```

4. Guarda la cadena de conexión con *User Secrets* para no subir contraseñas al repositorio:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:SqlServerConnection" "Server=.\\SQLEXPRESS;Database=SistemaEscolar;Trusted_Connection=True;TrustServerCertificate=True"
   ```

5. Ejecuta el proyecto:
   ```bash
   dotnet run
   ```
   Abre la dirección que muestra la consola e inicia sesión en `/Cuenta/Login`.

## 👤 Autor

**John López**: [@JohnLopezo](https://github.com/JohnLopezo)
