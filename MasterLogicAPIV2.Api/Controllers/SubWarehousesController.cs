using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/sub-warehouses")]
    /// <summary>
    /// Controlador REST para la gestión de subalmacenes.
    /// </summary>
    public class SubWarehousesController : ControllerBase
    {
        private readonly ISubWarehouseService _service;

        /// <summary>
        /// Inyecta el servicio de subalmacenes.
        /// </summary>
        public SubWarehousesController(ISubWarehouseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos los subalmacenes registrados.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            List<SubWarehouse> data = await _service.GetAllAsync();
            return Ok(data);
        }

        /// <summary>
        /// Obtiene un subalmacén por id.
        /// </summary>
        /// <param name="id">Identificador del subalmacén.</param>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            SubWarehouse? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro el subalmacen.");

            return Ok(data);
        }

        /// <summary>
        /// Crea un subalmacén nuevo.
        /// </summary>
        /// <param name="request">DTO de creación.</param>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] SubWarehouseCreateRequest request)
        {
            // Validaciones de entrada para evitar inconsistencias de negocio.
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsNonNegative(request.Area)) return ResponseHelper.BadRequest("El metraje no puede ser negativo.");
            if (!ValidationHelper.IsNonNegative(request.Capacity)) return ResponseHelper.BadRequest("La capacidad no puede ser negativa.");

            SubWarehouse data = await _service.CreateAsync(request);
            return Ok(data);
        }

        /// <summary>
        /// Actualiza un subalmacén existente.
        /// </summary>
        /// <param name="id">Id del subalmacén.</param>
        /// <param name="request">DTO con cambios a aplicar.</param>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] SubWarehouseUpdateRequest request)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsNonNegative(request.Area)) return ResponseHelper.BadRequest("El metraje no puede ser negativo.");
            if (!ValidationHelper.IsNonNegative(request.Capacity)) return ResponseHelper.BadRequest("La capacidad no puede ser negativa.");

            SubWarehouse data = await _service.UpdateAsync(id, request);
            return Ok(data);
        }

        /// <summary>
        /// Elimina un subalmacén por id.
        /// </summary>
        /// <param name="id">Id del subalmacén.</param>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            bool result = await _service.DeleteAsync(id);
            if (!result) return ResponseHelper.NotFound("No se encontro el subalmacen.");

            return Ok();
        }

        /// <summary>
        /// Devuelve el catálogo de tipos de subalmacén (enum).
        /// </summary>
        [HttpGet("types")]
        public IActionResult GetTypes()
        {
            List<EnumOptionResponse> data = _service.GetSubWarehouseTypes();
            return Ok(data);
        }
    }
}



