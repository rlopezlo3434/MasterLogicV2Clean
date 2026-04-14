using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class ParameterRepository : IParameterRepository
    {
        private readonly MasterLogicDbContext _context;

        public ParameterRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Parameter>> GetAllAsync()
        {
            return await _context.Parameters.AsNoTracking().ToListAsync();
        }

        public async Task<List<Parameter>> GetByParameterGroupIdAsync(int parameterGroupId)
        {
            return await _context.Parameters
                .Where(x => x.ParameterGroupId == parameterGroupId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Parameter?> GetByIdAsync(int id)
        {
            return await _context.Parameters.FindAsync(id);
        }

        public async Task<Parameter> AddAsync(Parameter parameter)
        {
            _context.Parameters.Add(parameter);
            await _context.SaveChangesAsync();
            return parameter;
        }

        public async Task<Parameter> UpdateAsync(Parameter parameter)
        {
            _context.Parameters.Update(parameter);
            await _context.SaveChangesAsync();
            return parameter;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Parameter? entity = await _context.Parameters.FindAsync(id);

            if (entity == null)
            {
                return false;
            }

            _context.Parameters.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
