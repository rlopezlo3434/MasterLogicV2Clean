using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/sites")]
    /// <summary>
    /// Controlador REST para administrar sedes y exponer
    /// la estructura logística consolidada.
    /// </summary>
    public class SitesController : ControllerBase
    {
        private readonly ISiteService _service;

        /// <summary>
        /// Inyecta el servicio de dominio de sedes.
        /// </summary>
        public SitesController(ISiteService service)
        {
            _service = service;
        }

        /// <summary>
        /// Devuelve el árbol logístico completo (sedes, almacenes,
        /// subalmacenes y ubicaciones) para poblar el menú lateral.
        /// </summary>
        [HttpGet("structure")]
        public async Task<IActionResult> GetStructureAsync()
        {
            List<SiteTreeResponse> data = await _service.GetStructureAsync();
            return Ok(data);
        }

        /// <summary>
        /// Lista todas las sedes registradas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            List<Site> data = await _service.GetAllAsync();
            return Ok(data);
        }

        /// <summary>
        /// Obtiene una sede por su identificador.
        /// </summary>
        /// <param name="id">Identificador numérico de la sede.</param>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            // Validación temprana del id antes de invocar capa de servicio.
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            Site? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro la sede.");

            return Ok(data);
        }

        /// <summary>
        /// Crea una nueva sede.
        /// </summary>
        /// <param name="site">Entidad de sede a registrar.</param>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] Site site)
        {
            // Se valida el cuerpo para evitar referencias nulas en servicio.
            if (ValidationHelper.IsNull(site)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Site data = await _service.CreateAsync(site);
            return Ok(data);
        }

        /// <summary>
        /// Actualiza una sede existente.
        /// </summary>
        /// <param name="id">Identificador de la sede a actualizar.</param>
        /// <param name="site">Datos actualizados de la sede.</param>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Site site)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(site)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Site data = await _service.UpdateAsync(id, site);
            return Ok(data);
        }

        /// <summary>
        /// Elimina una sede por id.
        /// </summary>
        /// <param name="id">Identificador de la sede.</param>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            bool result = await _service.DeleteAsync(id);
            if (!result) return ResponseHelper.NotFound("No se encontro la sede.");

            return Ok();
        }
    }
}



