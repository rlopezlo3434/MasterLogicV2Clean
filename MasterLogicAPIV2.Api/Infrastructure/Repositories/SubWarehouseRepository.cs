using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class SubWarehouseRepository : ISubWarehouseRepository
    {
        private readonly MasterLogicDbContext _context;

        public SubWarehouseRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<SubWarehouse>> GetAllAsync()
        {
            return await _context.SubWarehouses.AsNoTracking().ToListAsync();
        }

        public async Task<List<SubWarehouse>> GetAllForStructureAsync()
        {
            return await _context.SubWarehouses
                .Include(x => x.Locations)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<SubWarehouse?> GetByIdAsync(int id)
        {
            return await _context.SubWarehouses.FindAsync(id);
        }

        public async Task<SubWarehouse> AddAsync(SubWarehouse subWarehouse)
        {
            _context.SubWarehouses.Add(subWarehouse);
            await _context.SaveChangesAsync();
            return subWarehouse;
        }

        public async Task<SubWarehouse> UpdateAsync(SubWarehouse subWarehouse)
        {
            _context.SubWarehouses.Update(subWarehouse);
            await _context.SaveChangesAsync();
            return subWarehouse;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.SubWarehouses.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.SubWarehouses.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _context.SubWarehouses.AnyAsync(x => x.Code == code);
        }

        public async Task<bool> CodeExistsInOtherAsync(int id, string code)
        {
            return await _context.SubWarehouses.AnyAsync(x => x.Id != id && x.Code == code);
        }
    }
}


