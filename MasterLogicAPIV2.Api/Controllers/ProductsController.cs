using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Catalog.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    // Controlador para operaciones de productos y asignaciones.
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet(nameof(GetAllAsync))]
        public async Task<IActionResult> GetAllAsync()
        {
            List<Product> data = await _service.GetAllAsync();
            return Ok(data);
        }
    }
}



