using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/locations")]
    /// <summary>
    /// Controlador REST para operaciones de ubicaciones logísticas.
    /// </summary>
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _service;

        /// <summary>
        /// Inyecta el servicio de ubicaciones.
        /// </summary>
        public LocationsController(ILocationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todas las ubicaciones para grillas y combos.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            List<LocationListItemResponse> data = await _service.GetAllAsync();
            return Ok(data);
        }

        /// <summary>
        /// Obtiene una ubicación por id.
        /// </summary>
        /// <param name="id">Identificador de la ubicación.</param>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            LocationListItemResponse? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro la ubicacion.");

            return Ok(data);
        }

        /// <summary>
        /// Crea una nueva ubicación.
        /// </summary>
        /// <param name="request">DTO de creación de ubicación.</param>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] LocationCreateRequest request)
        {
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Location data = await _service.CreateAsync(request);
            return Ok(data);
        }

        /// <summary>
        /// Actualiza una ubicación existente.
        /// </summary>
        /// <param name="id">Id de la ubicación.</param>
        /// <param name="request">DTO de actualización.</param>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] LocationUpdateRequest request)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(request))   return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Location data = await _service.UpdateAsync(id, request);
            return Ok(data);
        }

        /// <summary>
        /// Elimina una ubicación por id.
        /// </summary>
        /// <param name="id">Id de la ubicación.</param>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            bool result = await _service.DeleteAsync(id);
            if (!result) return ResponseHelper.NotFound("No se encontro la ubicacion.");

            return Ok();
        }

        /// <summary>
        /// Devuelve catálogo de edificios para construir códigos de ubicación.
        /// </summary>
        [HttpGet("buildings")]
        public async Task<IActionResult> GetBuildingsAsync()
        {
            List<LocationStructureResponse> data = await _service.GetBuildingsAsync();
            return Ok(data);
        }

        /// <summary>
        /// Devuelve catálogo de pisos para construir códigos de ubicación.
        /// </summary>
        [HttpGet("floors")]
        public async Task<IActionResult> GetFloorsAsync()
        {
            List<LocationStructureResponse> data = await _service.GetFloorsAsync();
            return Ok(data);
        }

        /// <summary>
        /// Devuelve catálogo de estructuras para construir códigos de ubicación.
        /// </summary>
        [HttpGet("structures")]
        public async Task<IActionResult> GetStructuresAsync()
        {
            List<LocationStructureResponse> data = await _service.GetStructuresAsync();
            return Ok(data);
        }
    }
}



