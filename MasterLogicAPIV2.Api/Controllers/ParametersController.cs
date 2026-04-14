using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/parameters")]
    public class ParametersController : ControllerBase
    {
        private readonly IParameterService _service;

        public ParametersController(IParameterService service)
        {
            _service = service;
        }

        [HttpGet(nameof(GetAllAsync))]
        public async Task<IActionResult> GetAllAsync()
        {
            List<Parameter> data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet(nameof(GetByParameterGroupIdAsync))]
        public async Task<IActionResult> GetByParameterGroupIdAsync([FromQuery] int parameterGroupId)
        {
            if (!ValidationHelper.IsPositiveId(parameterGroupId)) return ResponseHelper.BadRequest("El id del grupo de parametros debe ser mayor a cero.");
            List<Parameter> data = await _service.GetByParameterGroupIdAsync(parameterGroupId);
            return Ok(data);
        }

        [HttpGet(nameof(GetByIdAsync))]
        public async Task<IActionResult> GetByIdAsync([FromQuery] int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            Parameter? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro el parametro.");
            return Ok(data);
        }

        [HttpPost(nameof(CreateAsync))]
        public async Task<IActionResult> CreateAsync([FromBody] Parameter parameter)
        {
            if (ValidationHelper.IsNull(parameter)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsPositiveId(parameter.ParameterGroupId)) return ResponseHelper.BadRequest("El id del grupo de parametros debe ser mayor a cero.");
            if (ValidationHelper.IsNullOrWhiteSpace(parameter.Description)) return ResponseHelper.BadRequest("La descripcion del parametro es obligatoria.");
            Parameter data = await _service.CreateAsync(parameter);
            return Ok(data);
        }

        [HttpPut(nameof(UpdateAsync))]
        public async Task<IActionResult> UpdateAsync([FromQuery] int id, [FromBody] Parameter parameter)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(parameter)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (!ValidationHelper.IsPositiveId(parameter.ParameterGroupId)) return ResponseHelper.BadRequest("El id del grupo de parametros debe ser mayor a cero.");
            if (ValidationHelper.IsNullOrWhiteSpace(parameter.Description)) return ResponseHelper.BadRequest("La descripcion del parametro es obligatoria.");
            Parameter data = await _service.UpdateAsync(id, parameter);
            return Ok(data);
        }

        [HttpDelete(nameof(DeleteAsync))]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted) return ResponseHelper.NotFound("No se encontro el parametro.");
            return Ok();
        }
    }
}
