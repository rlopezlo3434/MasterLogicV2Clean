using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface IWarehouseRepository
    {
        Task<List<Warehouse>> GetAllAsync();
        Task<Warehouse?> GetByIdAsync(int id);
        Task<Warehouse> AddAsync(Warehouse warehouse);
        Task<Warehouse> UpdateAsync(Warehouse warehouse);
        Task<bool> DeleteAsync(int id);
    }
}



