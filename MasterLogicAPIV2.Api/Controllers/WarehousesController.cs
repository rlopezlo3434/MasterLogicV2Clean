using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/warehouses")]
    /// <summary>
    /// Controlador REST para administrar almacenes.
    /// </summary>
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseService _service;

        /// <summary>
        /// Inyecta el servicio de almacenes.
        /// </summary>
        public WarehousesController(IWarehouseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos los almacenes.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            List<Warehouse> data = await _service.GetAllAsync();
            return Ok(data);
        }

        /// <summary>
        /// Obtiene un almacén por su id.
        /// </summary>
        /// <param name="id">Identificador del almacén.</param>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            Warehouse? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro el almacen.");

            return Ok(data);
        }

        /// <summary>
        /// Crea un almacén.
        /// </summary>
        /// <param name="warehouse">Entidad a registrar.</param>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] Warehouse warehouse)
        {
            if (ValidationHelper.IsNull(warehouse)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Warehouse data = await _service.CreateAsync(warehouse);
            return Ok(data);
        }

        /// <summary>
        /// Actualiza los datos de un almacén existente.
        /// </summary>
        /// <param name="id">Id del almacén.</param>
        /// <param name="warehouse">Datos actualizados.</param>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Warehouse warehouse)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(warehouse)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");

            Warehouse data = await _service.UpdateAsync(id, warehouse);
            return Ok(data);
        }

        /// <summary>
        /// Elimina un almacén por id.
        /// </summary>
        /// <param name="id">Id del almacén.</param>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");

            bool result = await _service.DeleteAsync(id);
            if (!result) return ResponseHelper.NotFound("No se encontro el almacen.");

            return Ok();
        }
    }
}



