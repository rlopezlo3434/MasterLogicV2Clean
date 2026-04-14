using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Domain.Catalog.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterLogicAPIV2.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly MasterLogicDbContext _context;

        public ProductRepository(MasterLogicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.AsNoTracking().ToListAsync();
        }

        public async Task<List<WarehouseProduct>> GetWarehouseProductsAsync(int subWarehouseId)
        {
            return await _context.WarehouseProducts
                .Where(x => x.SubWarehouseId == subWarehouseId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<WarehouseProduct?> GetWarehouseProductByIdAsync(int id)
        {
            return await _context.WarehouseProducts.FindAsync(id);
        }

        public async Task<List<WarehouseProduct>> GetWarehouseProductsByCodeAsync(string productSapCode)
        {
            return await _context.WarehouseProducts
                .Where(x => x.ProductSapCode == productSapCode)
                .ToListAsync();
        }

        public async Task<List<SubWarehouse>> GetAllSubWarehousesAsync()
        {
            return await _context.SubWarehouses.AsNoTracking().ToListAsync();
        }

        public async Task<WarehouseProduct> AddWarehouseProductAsync(WarehouseProduct entity)
        {
            _context.WarehouseProducts.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<WarehouseProduct> UpdateWarehouseProductAsync(WarehouseProduct entity)
        {
            _context.WarehouseProducts.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public Task<WarehouseProduct> AddAsync(WarehouseProduct entity)
        {
            _context.WarehouseProducts.Add(entity);
            return Task.FromResult(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}


