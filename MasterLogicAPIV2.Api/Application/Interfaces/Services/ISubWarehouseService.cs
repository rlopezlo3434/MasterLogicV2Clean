using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface ISubWarehouseService
    {
        Task<List<SubWarehouse>> GetAllAsync();
        Task<SubWarehouse?> GetByIdAsync(int id);
        Task<SubWarehouse> CreateAsync(SubWarehouseCreateRequest request);
        Task<SubWarehouse> UpdateAsync(int id, SubWarehouseUpdateRequest request);
        Task<bool> DeleteAsync(int id);
        List<EnumOptionResponse> GetSubWarehouseTypes();
    }
}



