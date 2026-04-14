using MasterLogicAPIV2.Domain.Configuration.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface IParameterRepository
    {
        Task<List<Parameter>> GetAllAsync();
        Task<List<Parameter>> GetByParameterGroupIdAsync(int parameterGroupId);
        Task<Parameter?> GetByIdAsync(int id);
        Task<Parameter> AddAsync(Parameter parameter);
        Task<Parameter> UpdateAsync(Parameter parameter);
        Task<bool> DeleteAsync(int id);
    }
}
