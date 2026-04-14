using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly MasterLogicDbContext _context;

        public LocationRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocationListItemResponse>> GetAllListAsync()
        {
            return await _context.Locations
                .Select(x => new LocationListItemResponse
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    SubWarehouseId = x.SubWarehouseId,
                    SubWarehouseName = x.SubWarehouse != null ? x.SubWarehouse.Name : string.Empty,
                    SubWarehouseCode = x.SubWarehouse != null ? x.SubWarehouse.Code : string.Empty
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Location?> GetByIdAsync(int id)
        {
            return await _context.Locations
                .AsNoTracking()
                .Include(x => x.SubWarehouse)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Location?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Locations.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Location> AddAsync(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<Location> UpdateAsync(Location location)
        {
            _context.Locations.Update(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Locations.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.Locations.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Parameter>> GetBuildingsAsync()
        {
            return await _context.Parameters
                .Where(p => p.ParameterGroupId == 3 && p.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Parameter>> GetFloorsAsync()
        {
            return await _context.Parameters
                .Where(p => p.ParameterGroupId == 4 && p.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Parameter>> GetStructuresAsync()
        {
            return await _context.Parameters
                .Where(p => p.ParameterGroupId == 5 && p.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _context.Locations.AnyAsync(x => x.Code == code);
        }

        public async Task<bool> CodeExistsInOtherAsync(int id, string code)
        {
            return await _context.Locations.AnyAsync(x => x.Id != id && x.Code == code);
        }
    }
}


