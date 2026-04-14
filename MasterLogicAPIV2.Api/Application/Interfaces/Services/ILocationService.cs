using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface ILocationService
    {
        Task<List<LocationListItemResponse>> GetAllAsync();
        Task<LocationListItemResponse?> GetByIdAsync(int id);
        Task<Location> CreateAsync(LocationCreateRequest request);
        Task<Location> UpdateAsync(int id, LocationUpdateRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<LocationStructureResponse>> GetBuildingsAsync();
        Task<List<LocationStructureResponse>> GetFloorsAsync();
        Task<List<LocationStructureResponse>> GetStructuresAsync();
    }
}



