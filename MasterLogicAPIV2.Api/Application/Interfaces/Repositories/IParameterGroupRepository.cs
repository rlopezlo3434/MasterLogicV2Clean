using MasterLogicAPIV2.Domain.Configuration.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface IParameterGroupRepository
    {
        Task<List<ParameterGroup>> GetAllAsync();
        Task<ParameterGroup?> GetByIdAsync(int id);
        Task<ParameterGroup> AddAsync(ParameterGroup parameterGroup);
        Task<ParameterGroup> UpdateAsync(ParameterGroup parameterGroup);
        Task<bool> DeleteAsync(int id);
    }
}
