using System.Text.Json;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Logistics
{
    /// <summary>
    /// Servicio de negocio para almacenes.
    /// Incluye CRUD con invalidación de caché relacionada a estructura.
    /// </summary>
    public class WarehouseService : IWarehouseService
    {
        /// <summary>
        /// Opciones JSON comunes para serializar/deserializar caché.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        // Repositorio de acceso a almacenes.
        private readonly IWarehouseRepository _repository;
        // Servicio de caché distribuida.
        private readonly ICacheService _cache;

        /// <summary>
        /// Constructor del servicio de almacenes.
        /// </summary>
        public WarehouseService(IWarehouseRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        /// <summary>
        /// Devuelve todos los almacenes con estrategia cache-first.
        /// </summary>
        public async Task<List<Warehouse>> GetAllAsync()
        {
            string? cachedValue = await _cache.GetStringAsync(CacheKeys.WarehousesList);
            List<Warehouse>? cachedWarehouses = TryGetCachedWarehouses(cachedValue);
            if (cachedWarehouses != null) return cachedWarehouses;

            List<Warehouse> warehouses = await _repository.GetAllAsync();
            string serializedWarehouses = SerializeCache(warehouses);

            await _cache.SetStringAsync(CacheKeys.WarehousesList, serializedWarehouses, TimeSpan.FromMinutes(10));

            return warehouses;
        }

        /// <summary>
        /// Obtiene un almacén por id con caché por entidad.
        /// </summary>
        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            string cacheKey = CacheKeys.WarehouseById(id);
            string? cachedValue = await _cache.GetStringAsync(cacheKey);

            Warehouse? cachedWarehouse = TryGetCachedWarehouse(cachedValue);
            if (cachedWarehouse != null) return cachedWarehouse;

            Warehouse? warehouse = await _repository.GetByIdAsync(id);
            if (warehouse == null) return null;

            string serializedWarehouse = SerializeCache(warehouse);

            await _cache.SetStringAsync(cacheKey, serializedWarehouse, TimeSpan.FromMinutes(1));

            return warehouse;
        }

        /// <summary>
        /// Crea un almacén y limpia claves de caché afectadas.
        /// </summary>
        public async Task<Warehouse> CreateAsync(Warehouse warehouse)
        {
            ValidateWarehouseCode(warehouse.Code);

            Warehouse createdWarehouse = await _repository.AddAsync(warehouse);
            await InvalidateWarehouseCacheAsync(createdWarehouse.Id);

            return createdWarehouse;
        }

        /// <summary>
        /// Actualiza un almacén existente y limpia caché relacionada.
        /// </summary>
        public async Task<Warehouse> UpdateAsync(int id, Warehouse warehouse)
        {
            Warehouse existingWarehouse = await GetExistingWarehouseOrThrowAsync(id);

            existingWarehouse.Code = warehouse.Code;
            existingWarehouse.SiteCode = warehouse.SiteCode;
            existingWarehouse.Name = warehouse.Name;

            Warehouse updatedWarehouse = await _repository.UpdateAsync(existingWarehouse);
            await InvalidateWarehouseCacheAsync(updatedWarehouse.Id);

            return updatedWarehouse;
        }

        /// <summary>
        /// Elimina un almacén por id y limpia caché relacionada.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await _repository.DeleteAsync(id);
            await InvalidateWarehouseCacheAsync(id);

            return deleted;
        }

        /// <summary>
        /// Intenta deserializar lista de almacenes desde caché.
        /// </summary>
        private static List<Warehouse>? TryGetCachedWarehouses(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue)) return null;
            return DeserializeCache<List<Warehouse>>(cachedValue);
        }

        /// <summary>
        /// Intenta deserializar un almacén individual desde caché.
        /// </summary>
        private static Warehouse? TryGetCachedWarehouse(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue) || cachedValue == "null") return null;
            return DeserializeCache<Warehouse>(cachedValue);
        }

        /// <summary>
        /// Regla básica de negocio: el código de almacén es obligatorio.
        /// </summary>
        private static void ValidateWarehouseCode(string? warehouseCode)
        {
            if (string.IsNullOrWhiteSpace(warehouseCode))
                throw new AppException("El codigo del almacen es obligatorio");
        }

        /// <summary>
        /// Recupera almacén para edición y lanza excepción si no existe.
        /// </summary>
        private async Task<Warehouse> GetExistingWarehouseOrThrowAsync(int warehouseId)
        {
            Warehouse? existingWarehouse = await _repository.GetByIdAsync(warehouseId);
            if (existingWarehouse == null) throw new AppException("Almacen no encontrado", 404);

            return existingWarehouse;
        }

        /// <summary>
        /// Limpia claves de caché afectadas por operaciones sobre almacenes.
        /// </summary>
        private async Task InvalidateWarehouseCacheAsync(int warehouseId)
        {
            await _cache.RemoveAsync(CacheKeys.WarehousesList);
            await _cache.RemoveAsync(CacheKeys.WarehouseById(warehouseId));
            await _cache.RemoveAsync(CacheKeys.SiteStructureList);
        }

        /// <summary>
        /// Deserializador genérico para lectura de caché.
        /// </summary>
        private static T? DeserializeCache<T>(string cacheValue)
        {
            return JsonSerializer.Deserialize<T>(cacheValue, JsonOptions);
        }

        /// <summary>
        /// Serializador genérico para escritura de caché.
        /// </summary>
        private static string SerializeCache<T>(T data)
        {
            return JsonSerializer.Serialize(data, JsonOptions);
        }
    }
}



