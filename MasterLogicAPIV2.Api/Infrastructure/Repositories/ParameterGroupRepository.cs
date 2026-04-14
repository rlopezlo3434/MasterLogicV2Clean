using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class ParameterGroupRepository : IParameterGroupRepository
    {
        private readonly MasterLogicDbContext _context;

        public ParameterGroupRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<ParameterGroup>> GetAllAsync()
        {
            return await _context.ParameterGroups.AsNoTracking().ToListAsync();
        }

        public async Task<ParameterGroup?> GetByIdAsync(int id)
        {
            return await _context.ParameterGroups.FindAsync(id);
        }

        public async Task<ParameterGroup> AddAsync(ParameterGroup parameterGroup)
        {
            _context.ParameterGroups.Add(parameterGroup);
            await _context.SaveChangesAsync();
            return parameterGroup;
        }

        public async Task<ParameterGroup> UpdateAsync(ParameterGroup parameterGroup)
        {
            _context.ParameterGroups.Update(parameterGroup);
            await _context.SaveChangesAsync();
            return parameterGroup;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            ParameterGroup? entity = await _context.ParameterGroups.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.ParameterGroups.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
