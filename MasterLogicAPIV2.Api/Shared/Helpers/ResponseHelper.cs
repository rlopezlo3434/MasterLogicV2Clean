using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Shared.Helpers
{
    // Utilitario para construir respuestas HTTP estandarizadas.
    public static class ResponseHelper
    {
        // Retorna respuesta 400 con mensaje de negocio.
        public static IActionResult BadRequest(string message)
        {
            return new BadRequestObjectResult(new { message });
        }

        // Retorna respuesta 404 con mensaje de negocio.
        public static IActionResult NotFound(string message)
        {
            return new NotFoundObjectResult(new { message });
        }
    }
}
