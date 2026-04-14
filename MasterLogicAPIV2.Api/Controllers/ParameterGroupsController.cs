using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Shared.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace MasterLogicAPIV2.Api.Controllers
{
    [ApiController]
    [Route("api/parameter-groups")]
    public class ParameterGroupsController : ControllerBase
    {
        private readonly IParameterGroupService _service;

        public ParameterGroupsController(IParameterGroupService service)
        {
            _service = service;
        }

        [HttpGet(nameof(GetAllAsync))]
        public async Task<IActionResult> GetAllAsync()
        {
            List<ParameterGroup> data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet(nameof(GetByIdAsync))]
        public async Task<IActionResult> GetByIdAsync([FromQuery] int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            ParameterGroup? data = await _service.GetByIdAsync(id);
            if (data == null) return ResponseHelper.NotFound("No se encontro el grupo de parametros.");
            return Ok(data);
        }

        [HttpPost(nameof(CreateAsync))]
        public async Task<IActionResult> CreateAsync([FromBody] ParameterGroup parameterGroup)
        {
            if (ValidationHelper.IsNull(parameterGroup)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (ValidationHelper.IsNullOrWhiteSpace(parameterGroup.Name)) return ResponseHelper.BadRequest("El nombre del grupo de parametros es obligatorio.");
            ParameterGroup data = await _service.CreateAsync(parameterGroup);
            return Ok(data);
        }

        [HttpPut(nameof(UpdateAsync))]
        public async Task<IActionResult> UpdateAsync([FromQuery] int id, [FromBody] ParameterGroup parameterGroup)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            if (ValidationHelper.IsNull(parameterGroup)) return ResponseHelper.BadRequest("El cuerpo de la solicitud es obligatorio.");
            if (ValidationHelper.IsNullOrWhiteSpace(parameterGroup.Name)) return ResponseHelper.BadRequest("El nombre del grupo de parametros es obligatorio.");
            ParameterGroup data = await _service.UpdateAsync(id, parameterGroup);
            return Ok(data);
        }

        [HttpDelete(nameof(DeleteAsync))]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            if (!ValidationHelper.IsPositiveId(id)) return ResponseHelper.BadRequest("El id debe ser mayor a cero.");
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted) return ResponseHelper.NotFound("No se encontro el grupo de parametros.");
            return Ok();
        }
    }
}
