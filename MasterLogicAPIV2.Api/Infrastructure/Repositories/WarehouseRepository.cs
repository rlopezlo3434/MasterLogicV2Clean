using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly MasterLogicDbContext _context;

        public WarehouseRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Warehouse>> GetAllAsync()
        {
            return await _context.Warehouses.AsNoTracking().ToListAsync();
        }

        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            return await _context.Warehouses.FindAsync(id);
        }

        public async Task<Warehouse> AddAsync(Warehouse warehouse)
        {
            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();
            return warehouse;
        }

        public async Task<Warehouse> UpdateAsync(Warehouse warehouse)
        {
            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();
            return warehouse;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Warehouses.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.Warehouses.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}


