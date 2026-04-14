using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class SiteRepository : ISiteRepository
    {
        private readonly MasterLogicDbContext _context;

        public SiteRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Site>> GetAllAsync()
        {
            return await _context.Sites.AsNoTracking().ToListAsync();
        }

        public async Task<Site?> GetByIdAsync(int id)
        {
            return await _context.Sites.FindAsync(id);
        }

        public async Task<Site> AddAsync(Site site)
        {
            _context.Sites.Add(site);
            await _context.SaveChangesAsync();
            return site;
        }

        public async Task<Site> UpdateAsync(Site site)
        {
            _context.Sites.Update(site);
            await _context.SaveChangesAsync();
            return site;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Sites.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.Sites.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}


