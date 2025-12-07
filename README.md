📘 Mini API de Tareas con JWT, Roles y Entity Framework Core

API REST hecha con ASP.NET Core 8, autenticación JWT, roles (Admin/Usuario), y CRUD completo de tareas con validación de propietario.

🚀 Características principales

Registro y login con JWT.

Roles: Comun y Admin.

Autorización basada en:

Claim sub (userId).

Claim role.

CRUD de tareas.

Regla de negocio:

Un usuario solo puede ver/editar/eliminar sus tareas.

Un Admin puede ver todas las tareas.

Arquitectura por capas:

Controllers

Services

Repositories

DTOs

Middleware

Manejo global de errores con middleware.

Logging con Serilog.

Entity Framework Core + SQL Server.

Buenas prácticas:

DTOs para entrada/salida

Result<T> para manejo de errores

Inyección de dependencias

🏗 Tecnologías utilizadas

ASP.NET Core 8 Web API

Entity Framework Core 8

SQL Server

JWT (System.IdentityModel.Tokens.Jwt)

Serilog

Swagger

Docker (opcional)

📦 Estructura del proyecto
Mini API de Tareas con JWT/
│── Controllers/
│   ├── AutenticacionController.cs
│   └── TareaController.cs
│
│── Services/
│   ├── AutenticacionService/
│   ├── TareaService/
│   └── JwtService.cs
│
│── DALs/
│   ├── AutenticacionRepository/
│   ├── TareaRepository/
│   └── UsuarioRepository/
│
│── Dtos/
│   ├── AutenticacionDtos/
│   ├── TareaDtos/
│   └── UsuarioDtos/
│
│── Middleware/
│   └── ManejadorErroresGlobales.cs
│
│── Models/
│   ├── Usuario.cs
│   ├── Tarea.cs
│   └── ApplicationDbContext.cs
│
│── appsettings.json
│── Program.cs

🔐 Autenticación y Autorización
Login → genera un JWT con:

sub → Id del usuario

name → Nombre

email → email

role → Rol asignado

El token se envía en Authorization: Bearer <token>.

📌 Endpoints
🔹 Autenticación
Método	Endpoint	Descripción
POST	/api/autenticacion/register	Registrar usuario
POST	/api/autenticacion/login	Iniciar sesión (devuelve token y usuario)
🔹 Tareas (Requieren JWT)
Método	Endpoint	Descripción
POST	/api/tarea/crear-tarea	Crear tarea
GET	/api/tarea/obtener-tareas	Obtener tareas (Admin → todas; Usuario → solo las suyas)
PUT	/api/tarea/actualizar-tarea/{id}	Actualizar tarea
DELETE	/api/tarea/eliminar-tarea/{id}	Eliminar tarea
⚠️ Reglas de negocio

Solo el dueño de una tarea puede actualizarla/eliminarla.

Un Admin puede ver todas las tareas.

El usuario debe existir para poder crear tareas.

Validaciones con DataAnnotations.

🛠 Ejecución del proyecto
1. Configurar conexión a SQL Server en appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=GestorTareasDb;Trusted_Connection=True;Encrypt=False;"
}

2. Ejecutar migraciones
dotnet ef migrations add InitialCreate
dotnet ef database update

3. Ejecutar API
dotnet run

4. Probar en Swagger o Postman
🧪 Pruebas sugeridas

Registro duplicado de email

Login incorrecto

Crear tarea sin token

Usuario normal intentando editar tarea de otro

Admin obteniendo todas las tareas

Eliminar tarea inexistente

📚 Aprendizajes aplicados

Buen manejo de capas

Seguridad con JWT

Reglas de autorización por rol

Manejo de errores profesional

Diseño orientado a DTOs

Buenas prácticas de REST

🧑‍💻 Autor

Santiago — Desarrollador Backend .NET en crecimiento 🚀
Aprendiendo y construyendo proyectos reales paso a paso.