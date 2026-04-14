using MasterLogicAPIV2.Application.DTOs.Request.Products;
using MasterLogicAPIV2.Application.DTOs.Response.Products;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/product-sub-warehouses")]
    // Controlador para seleccion de subalmacenes por producto.
    public class ProductSubWarehousesController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductSubWarehousesController(IProductService service)
        {
            _service = service;
        }

        [HttpGet(nameof(GetProductSubWarehousesAsync))]
        public async Task<IActionResult> GetProductSubWarehousesAsync([FromQuery] string productSapCode)
        {
            if (ValidationHelper.IsNullOrWhiteSpace(productSapCode))  return ResponseHelper.BadRequest("El codigo SAP del producto es obligatorio.");
            List<SubWarehouseResponse> data = await _service.GetSubWarehouseSelectionsAsync(productSapCode);
            return Ok(data);
        }

        [HttpPost(nameof(SaveSubWarehousesAsync))]
        public async Task<IActionResult> SaveSubWarehousesAsync([FromBody] ProductSubWarehouseAssignmentRequest request)
        {
            if (ValidationHelper.IsNull(request)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (ValidationHelper.IsNullOrWhiteSpace(request.ProductSapCode)) return ResponseHelper.BadRequest("El codigo SAP del producto es obligatorio.");
            if (request.SubWarehouseIds == null) return ResponseHelper.BadRequest("La lista de subalmacenes es obligatoria.");
            await _service.SaveSubWarehousesAsync(request);
            return Ok();
        }
    }
}