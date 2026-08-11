# Sistema de Reservas - Estudio de Grabación Musical

CRUD completo en C# / ASP.NET Core Web API + Entity Framework Core + SQL Server.

## Entidades
- **Cliente**: quien reserva las sesiones.
- **SalaGrabacion**: salas disponibles (tipo, capacidad, tarifa por hora).
- **IngenieroSonido**: personal técnico asignable a una sesión.
- **SesionGrabacion**: la reserva en sí (fecha/hora, sala, cliente, ingeniero, estado, costo). Valida que no se pisen horarios en la misma sala.

## Cómo ejecutar en tu máquina

1. **Requisitos**: .NET 8 SDK, SQL Server (o SQL Server Express/LocalDB).
2. **Restaurar paquetes**: `dotnet restore`
3. **Ajustar la cadena de conexión** en `appsettings.json` según tu instancia de SQL Server.
4. **Crear la migración inicial y la base de datos**:
   `dotnet tool install --global dotnet-ef` (si no lo tienes instalado)
   `dotnet ef migrations add InicialCreate`
   `dotnet ef database update`
5. **Ejecutar el proyecto**: `dotnet run`
6. Abre `https://localhost:{puerto}/swagger` para probar todos los endpoints CRUD desde Swagger UI.

## Endpoints principales

| Recurso    | Método | Ruta                        |
|------------|--------|------------------------------|
| Clientes   | GET/POST | /api/clientes              |
| Clientes   | GET/PUT/DELETE | /api/clientes/{id}   |
| Salas      | GET/POST | /api/salas                 |
| Salas      | GET/PUT/DELETE | /api/salas/{id}       |
| Ingenieros | GET/POST | /api/ingenieros             |
| Ingenieros | GET/PUT/DELETE | /api/ingenieros/{id} |
| Sesiones   | GET/POST | /api/sesiones               |
| Sesiones   | GET/PUT/DELETE | /api/sesiones/{id}   |
| Disponibilidad | GET | /api/sesiones/disponibilidad?salaId=1&inicio=...&fin=... |

## Estructura del proyecto

EstudioGrabacionCRUD/
├── Controllers/
│   ├── ClientesController.cs
│   ├── SalasController.cs
│   ├── IngenierosController.cs
│   └── SesionesController.cs
├── Data/
│   └── EstudioContext.cs
├── Models/
│   ├── Cliente.cs
│   ├── SalaGrabacion.cs
│   ├── IngenieroSonido.cs
│   └── SesionGrabacion.cs
├── DTOs/
├── Program.cs
├── appsettings.json
├── EstudioGrabacionCRUD.csproj
└── README.md

## Reglas de negocio implementadas
- No se puede reservar una sala si ya tiene otra sesión (no cancelada) en el mismo rango de horario.
- La fecha/hora de fin de una sesión debe ser posterior a la de inicio.
- El email de cada cliente es único.
- El código de reserva (`CodigoReserva`) de cada sesión es único.
- Al eliminar una sala o un cliente que tiene sesiones asociadas, la operación se restringe (no se permite el borrado en cascada) para no perder el historial de reservas.
- Si se elimina un ingeniero de sonido, las sesiones que tenía asignadas quedan sin ingeniero (no se eliminan).

## Próximos pasos sugeridos (para tu proyecto final)
- Documentar esto en tu entregable (portada, objetivo, alcance, etc.), siguiendo el formato exigido: Calibri 11, títulos Calibri Light 16, interlineado sencillo, párrafos justificados, hojas numeradas.
- Definir las historias de usuario Scrum a partir de cada endpoint (ej: "Como cliente quiero reservar una sala para poder grabar mi sesión").
- Definir épicas agrupando las historias relacionadas (ej: Épica "Gestión de Reservas", Épica "Gestión de Personal").
- Escribir pruebas unitarias/automatizadas sobre los controllers (xUnit + Moq, o pruebas de integración con `WebApplicationFactory`).
- Subir el código a un repositorio Git (GitHub o Azure DevOps) para el link funcional que pide la rúbrica.
- Crear un tablero en Jira o Azure DevOps con las historias de usuario y story points asignados.
- Grabar el video demostrativo mostrando el CRUD funcionando desde Swagger o Postman.