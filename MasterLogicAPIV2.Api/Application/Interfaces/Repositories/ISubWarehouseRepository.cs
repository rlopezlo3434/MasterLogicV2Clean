using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface ISubWarehouseRepository
    {
        Task<List<SubWarehouse>> GetAllAsync();
        Task<List<SubWarehouse>> GetAllForStructureAsync();
        Task<SubWarehouse?> GetByIdAsync(int id);
        Task<SubWarehouse> AddAsync(SubWarehouse subWarehouse);
        Task<SubWarehouse> UpdateAsync(SubWarehouse subWarehouse);
        Task<bool> DeleteAsync(int id);
        Task<bool> CodeExistsAsync(string code);
        Task<bool> CodeExistsInOtherAsync(int id, string code);
    }
}



