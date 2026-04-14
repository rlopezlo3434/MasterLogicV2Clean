using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface ILocationRepository
    {
        Task<List<LocationListItemResponse>> GetAllListAsync();
        Task<Location?> GetByIdAsync(int id);
        Task<Location?> GetByIdForUpdateAsync(int id);
        Task<Location> AddAsync(Location location);
        Task<Location> UpdateAsync(Location location);
        Task<bool> DeleteAsync(int id);
        Task<List<Parameter>> GetBuildingsAsync();
        Task<List<Parameter>> GetFloorsAsync();
        Task<List<Parameter>> GetStructuresAsync();
        Task<bool> CodeExistsAsync(string code);
        Task<bool> CodeExistsInOtherAsync(int id, string code);
    }
}



