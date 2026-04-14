using MasterLogicAPIV2.Domain.Configuration.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface IParameterService
    {
        Task<List<Parameter>> GetAllAsync();
        Task<List<Parameter>> GetByParameterGroupIdAsync(int parameterGroupId);
        Task<Parameter?> GetByIdAsync(int id);
        Task<Parameter> CreateAsync(Parameter parameter);
        Task<Parameter> UpdateAsync(int id, Parameter parameter);
        Task<bool> DeleteAsync(int id);
    }
}
