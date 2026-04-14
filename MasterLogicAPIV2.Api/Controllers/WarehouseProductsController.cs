using MasterLogicAPIV2.Application.DTOs.Request.Products;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Catalog.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/warehouse-products")]
    // Controlador para asignaciones de productos por subalmacen.
    public class WarehouseProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public WarehouseProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet(nameof(GetWarehouseProductsAsync))]
        public async Task<IActionResult> GetWarehouseProductsAsync([FromQuery] int subWarehouseId)
        {
            if (!ValidationHelper.IsPositiveId(subWarehouseId)) return ResponseHelper.BadRequest("El id del subalmacen debe ser mayor a cero.");
            List<WarehouseProduct> data = await _service.GetWarehouseProductsAsync(subWarehouseId);
            return Ok(data);
        }

        [HttpPost(nameof(CreateWarehouseAssignmentAsync))]
        public async Task<IActionResult> CreateWarehouseAssignmentAsync([FromBody] WarehouseProductCreateRequest request)
        {
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsPositiveId(request.SubWarehouseId)) return ResponseHelper.BadRequest("El id del subalmacen debe ser mayor a cero.");
            if (ValidationHelper.IsNullOrWhiteSpace(request.ProductSapCode)) return ResponseHelper.BadRequest("El codigo SAP del producto es obligatorio.");
            WarehouseProduct data = await _service.CreateWarehouseAssignmentAsync(request);
            return Ok(data);
        }

        [HttpPut(nameof(UpdateWarehouseAssignmentAsync))]
        public async Task<IActionResult> UpdateWarehouseAssignmentAsync([FromBody] WarehouseProductUpdateRequest request)
        {
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsPositiveId(request.Id)) return ResponseHelper.BadRequest("El id de la asignacion debe ser mayor a cero.");
            WarehouseProduct data = await _service.UpdateWarehouseAssignmentAsync(request);
            return Ok(data);
        }
    }
}