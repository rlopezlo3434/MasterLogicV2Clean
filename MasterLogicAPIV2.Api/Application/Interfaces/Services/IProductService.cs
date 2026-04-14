using MasterLogicAPIV2.Application.DTOs.Request.Products;
using MasterLogicAPIV2.Application.DTOs.Response.Products;
using MasterLogicAPIV2.Domain.Catalog.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<List<WarehouseProduct>> GetWarehouseProductsAsync(int subWarehouseId);
        Task<WarehouseProduct> CreateWarehouseAssignmentAsync(WarehouseProductCreateRequest request);
        Task<WarehouseProduct> UpdateWarehouseAssignmentAsync(WarehouseProductUpdateRequest request);
        Task<List<SubWarehouseResponse>> GetSubWarehouseSelectionsAsync(string productSapCode);
        Task SaveSubWarehousesAsync(ProductSubWarehouseAssignmentRequest request);
    }
}



