using System.Text.Json;
using MasterLogicAPIV2.Application.DTOs.Request.Products;
using MasterLogicAPIV2.Application.DTOs.Response.Products;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Catalog.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Products
{
    // Servicio de productos y asignaciones de subalmacenes.
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public ProductService(IProductRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var cache = await _cache.GetStringAsync(CacheKeys.ProductsList);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                return JsonSerializer.Deserialize<List<Product>>(cache, JsonOptions) ?? new List<Product>();
            }

            var products = await _repository.GetAllAsync();
            var json = JsonSerializer.Serialize(products, JsonOptions);

            await _cache.SetStringAsync(CacheKeys.ProductsList, json, TimeSpan.FromMinutes(10));

            return products;
        }

        public async Task<List<WarehouseProduct>> GetWarehouseProductsAsync(int subWarehouseId)
        {
            var cacheKey = CacheKeys.WarehouseProductsBySubWarehouse(subWarehouseId);
            var cache = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                return JsonSerializer.Deserialize<List<WarehouseProduct>>(cache, JsonOptions) ?? new List<WarehouseProduct>();
            }

            var products = await _repository.GetWarehouseProductsAsync(subWarehouseId);

            if (products == null)
            {
                return new List<WarehouseProduct>();
            }

            var json = JsonSerializer.Serialize(products, JsonOptions);
            await _cache.SetStringAsync(cacheKey, json, TimeSpan.FromMinutes(10));

            return products;
        }

        public async Task<WarehouseProduct> CreateWarehouseAssignmentAsync(WarehouseProductCreateRequest request)
        {
            var entity = new WarehouseProduct
            {
                SubWarehouseId = request.SubWarehouseId,
                ProductSapCode = request.ProductSapCode,
                CreatedBy = request.User ?? string.Empty
            };

            var result = await _repository.AddWarehouseProductAsync(entity);

            await _cache.RemoveAsync(CacheKeys.WarehouseProductsBySubWarehouse(request.SubWarehouseId));

            return result;
        }

        public async Task<WarehouseProduct> UpdateWarehouseAssignmentAsync(WarehouseProductUpdateRequest request)
        {
            var product = await _repository.GetWarehouseProductByIdAsync(request.Id);

            if (product == null)
            {
                throw new AppException("Registro no encontrado", 404);
            }

            product.IsActive = request.IsActive;
            product.ModifiedBy = request.User ?? string.Empty;
            product.ModifiedAt = DateTime.UtcNow.AddHours(-5);

            var result = await _repository.UpdateWarehouseProductAsync(product);

            await _cache.RemoveAsync(CacheKeys.WarehouseProductsBySubWarehouse(product.SubWarehouseId));

            return result;
        }

        public async Task<List<SubWarehouseResponse>> GetSubWarehouseSelectionsAsync(string productSapCode)
        {
            var selected = await _repository.GetWarehouseProductsByCodeAsync(productSapCode);
            var allSubWarehouses = await _repository.GetAllSubWarehousesAsync();

            var selectedIds = selected.Select(x => x.SubWarehouseId).ToHashSet();

            return allSubWarehouses.Select(sub => new SubWarehouseResponse
            {
                Id = sub.Id,
                Code = sub.Code,
                Name = sub.Name,
                IsSelected = selectedIds.Contains(sub.Id)
            }).ToList();
        }

        public async Task SaveSubWarehousesAsync(ProductSubWarehouseAssignmentRequest request)
        {
            var existing = await _repository.GetWarehouseProductsByCodeAsync(request.ProductSapCode);
            var selectedIds = request.SubWarehouseIds.ToHashSet();

            foreach (var item in existing)
            {
                if (selectedIds.Contains(item.SubWarehouseId) && !item.IsActive)
                {
                    item.IsActive = true;
                    item.ModifiedAt = DateTime.UtcNow.AddHours(-5);
                    selectedIds.Remove(item.SubWarehouseId);
                }
                else
                {
                    item.IsActive = false;
                    item.ModifiedAt = DateTime.UtcNow.AddHours(-5);
                }
            }

            foreach (var subWarehouseId in selectedIds)
            {
                var newItem = new WarehouseProduct
                {
                    ProductSapCode = request.ProductSapCode,
                    SubWarehouseId = subWarehouseId,
                    IsActive = true
                };

                await _repository.AddAsync(newItem);
            }

            await _repository.SaveChangesAsync();
        }
    }
}



