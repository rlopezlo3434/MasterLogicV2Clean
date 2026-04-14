using MasterLogicAPIV2.Domain.Catalog.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<List<WarehouseProduct>> GetWarehouseProductsAsync(int subWarehouseId);
        Task<WarehouseProduct?> GetWarehouseProductByIdAsync(int id);
        Task<List<WarehouseProduct>> GetWarehouseProductsByCodeAsync(string productSapCode);
        Task<List<SubWarehouse>> GetAllSubWarehousesAsync();
        Task<WarehouseProduct> AddWarehouseProductAsync(WarehouseProduct entity);
        Task<WarehouseProduct> UpdateWarehouseProductAsync(WarehouseProduct entity);
        Task<WarehouseProduct> AddAsync(WarehouseProduct entity);
        Task SaveChangesAsync();
    }
}



