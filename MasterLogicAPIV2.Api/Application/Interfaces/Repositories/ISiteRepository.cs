using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Application.Interfaces.Repositories
{
    public interface ISiteRepository
    {
        Task<List<Site>> GetAllAsync();
        Task<Site?> GetByIdAsync(int id);
        Task<Site> AddAsync(Site site);
        Task<Site> UpdateAsync(Site site);
        Task<bool> DeleteAsync(int id);
    }
}



