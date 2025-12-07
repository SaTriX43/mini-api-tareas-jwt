using System.Net;
using Serilog; // Necesario para registrar la excepción
using Microsoft.AspNetCore.Http; // Necesario para HttpContext

namespace Mini_API_de_Tareas_con_JWT.Middleware
{
    // Clase que representa el middleware de manejo global de errores
    public class ManejadorErroresGlobales
    {
        private readonly RequestDelegate _next;

        // Constructor: Inyectamos el delegado para pasar la solicitud al siguiente middleware
        public ManejadorErroresGlobales(RequestDelegate next)
        {
            _next = next;
        }

        // Método InvokeAsync: Se llama para cada solicitud HTTP
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Intenta ejecutar el resto del pipeline de middleware
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción, la atrapamos y la manejamos
                await HandleExceptionAsync(context, ex);
            }
        }

        // Método auxiliar para manejar la excepción y construir la respuesta
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // 1. Loguear la excepción completa (usando Serilog a través de ILogger)
            // Se utiliza Log.Error para registrar la excepción
            Log.Error(exception, "Error global no manejado capturado por el Middleware.");

            // 2. Establecer el código de estado HTTP
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500

            // 3. Construir el objeto de respuesta JSON para el cliente
            var responseJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Ha ocurrido un error inesperado en el servidor. Por favor, intente de nuevo más tarde."
                // NOTA: Nunca devolver el 'exception.Message' o el StackTrace completo por seguridad.
            });

            // 4. Escribir la respuesta en el stream
            return context.Response.WriteAsync(responseJson);
        }
    }
}