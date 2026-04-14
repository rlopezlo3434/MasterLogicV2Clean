using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface IWarehouseService
    {
        Task<List<Warehouse>> GetAllAsync();
        Task<Warehouse?> GetByIdAsync(int id);
        Task<Warehouse> CreateAsync(Warehouse warehouse);
        Task<Warehouse> UpdateAsync(int id, Warehouse warehouse);
        Task<bool> DeleteAsync(int id);
    }
}



