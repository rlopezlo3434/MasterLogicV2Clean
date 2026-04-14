using MasterLogicAPIV2.Domain.Configuration.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface IParameterGroupService
    {
        Task<List<ParameterGroup>> GetAllAsync();
        Task<ParameterGroup?> GetByIdAsync(int id);
        Task<ParameterGroup> CreateAsync(ParameterGroup parameterGroup);
        Task<ParameterGroup> UpdateAsync(int id, ParameterGroup parameterGroup);
        Task<bool> DeleteAsync(int id);
    }
}
