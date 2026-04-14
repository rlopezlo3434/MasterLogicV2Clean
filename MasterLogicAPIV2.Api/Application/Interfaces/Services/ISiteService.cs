using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Services
{
    public interface ISiteService
    {
        Task<List<SiteTreeResponse>> GetStructureAsync();
        Task<List<Site>> GetAllAsync();
        Task<Site?> GetByIdAsync(int id);
        Task<Site> CreateAsync(Site site);
        Task<Site> UpdateAsync(int id, Site site);
        Task<bool> DeleteAsync(int id);
    }
}



