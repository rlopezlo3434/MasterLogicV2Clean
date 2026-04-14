using System.Text.Json;
using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Enums;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Logistics
{
    /// <summary>
    /// Servicio de negocio para subalmacenes.
    /// Orquesta validaciones, persistencia y consistencia de cache.
    /// </summary>
    public class SubWarehouseService : ISubWarehouseService
    {
        /// <summary>
        /// Opciones JSON comunes para lectura/escritura en cache.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        // Repositorio principal de subalmacenes.
        private readonly ISubWarehouseRepository _repository;
        // Servicio de cache distribuida.
        private readonly ICacheService _cache;

        /// <summary>
        /// Constructor del servicio de subalmacenes.
        /// </summary>
        public SubWarehouseService(ISubWarehouseRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        /// <summary>
        /// Lista todos los subalmacenes con estrategia cache-first.
        /// </summary>
        public async Task<List<SubWarehouse>> GetAllAsync()
        {
            string? cachedValue = await _cache.GetStringAsync(CacheKeys.SubWarehousesList);
            List<SubWarehouse>? cachedSubWarehouses = TryGetCachedSubWarehouses(cachedValue);
            if (cachedSubWarehouses != null) return cachedSubWarehouses;

            List<SubWarehouse> subWarehouses = await _repository.GetAllAsync();
            string serializedSubWarehouses = SerializeCache(subWarehouses);

            await _cache.SetStringAsync(CacheKeys.SubWarehousesList, serializedSubWarehouses, TimeSpan.FromMinutes(1));

            return subWarehouses;
        }

        /// <summary>
        /// Obtiene un subalmacen por id usando cache por entidad.
        /// </summary>
        public async Task<SubWarehouse?> GetByIdAsync(int id)
        {
            string cacheKey = CacheKeys.SubWarehouseById(id);
            string? cachedValue = await _cache.GetStringAsync(cacheKey);

            SubWarehouse? cachedSubWarehouse = TryGetCachedSubWarehouse(cachedValue);
            if (cachedSubWarehouse != null) return cachedSubWarehouse;

            SubWarehouse? subWarehouse = await _repository.GetByIdAsync(id);
            if (subWarehouse == null) return null;

            string serializedSubWarehouse = SerializeCache(subWarehouse);

            await _cache.SetStringAsync(cacheKey, serializedSubWarehouse, TimeSpan.FromMinutes(1));

            return subWarehouse;
        }

        /// <summary>
        /// Crea un subalmacen nuevo validando duplicidad por codigo.
        /// </summary>
        public async Task<SubWarehouse> CreateAsync(SubWarehouseCreateRequest request)
        {
            bool codeExists = await ValidateCodeDoesNotExistAsync(request.Code);
            if (codeExists)
                throw new AppException($"Ya existe un subalmacen con el codigo {request.Code}");

            SubWarehouse entity = new()
            {
                WarehouseCode = request.WarehouseCode,
                Type = request.Type,
                Code = request.Code,
                Name = request.Name,
                Area = request.Area,
                Capacity = request.Capacity,
                CreatedBy = request.User ?? string.Empty
            };

            SubWarehouse createdSubWarehouse = await _repository.AddAsync(entity);
            await InvalidateSubWarehouseCacheAsync(createdSubWarehouse.Id);

            return createdSubWarehouse;
        }

        /// <summary>
        /// Actualiza un subalmacen existente aplicando solo campos enviados.
        /// </summary>
        public async Task<SubWarehouse> UpdateAsync(int id, SubWarehouseUpdateRequest request)
        {
            SubWarehouse existingSubWarehouse = await GetExistingSubWarehouseOrThrowAsync(id);

            await UpdateCodeIfNeededAsync(id, request, existingSubWarehouse);
            UpdateWarehouseCodeIfNeeded(request, existingSubWarehouse);
            UpdateNameIfNeeded(request, existingSubWarehouse);
            UpdateProperties(request, existingSubWarehouse);
            UpdateModifiedByIfNeeded(request, existingSubWarehouse);

            existingSubWarehouse.ModifiedAt = DateTime.UtcNow.AddHours(-5);

            SubWarehouse updatedSubWarehouse = await _repository.UpdateAsync(existingSubWarehouse);
            await InvalidateSubWarehouseCacheAsync(updatedSubWarehouse.Id);

            return updatedSubWarehouse;
        }

        /// <summary>
        /// Elimina un subalmacen por id y limpia cache relacionada.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await _repository.DeleteAsync(id);
            await InvalidateSubWarehouseCacheAsync(id);

            return deleted;
        }

        /// <summary>
        /// Devuelve el catalogo de tipos de subalmacen segun el enum.
        /// </summary>
        public List<EnumOptionResponse> GetSubWarehouseTypes() =>
            Enum.GetValues(typeof(SubWarehouseType))
                .Cast<SubWarehouseType>()
                .Select(value => new EnumOptionResponse
                {
                    Id = (int)value,
                    Name = value.ToString()
                })
                .ToList();

        /// <summary>
        /// Intenta deserializar lista de subalmacenes desde cache.
        /// </summary>
        private static List<SubWarehouse>? TryGetCachedSubWarehouses(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue)) return null;
            return DeserializeCache<List<SubWarehouse>>(cachedValue);
        }

        /// <summary>
        /// Intenta deserializar un subalmacen individual desde cache.
        /// </summary>
        private static SubWarehouse? TryGetCachedSubWarehouse(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue) || cachedValue == "null") return null;
            return DeserializeCache<SubWarehouse>(cachedValue);
        }

        /// <summary>
        /// Valida si ya existe un subalmacen con el mismo codigo.
        /// </summary>
        private async Task<bool> ValidateCodeDoesNotExistAsync(string code)
        {
            return await _repository.CodeExistsAsync(code);
        }

        /// <summary>
        /// Recupera subalmacen para editar; lanza 404 si no existe.
        /// </summary>
        private async Task<SubWarehouse> GetExistingSubWarehouseOrThrowAsync(int id)
        {
            SubWarehouse? existingSubWarehouse = await _repository.GetByIdAsync(id);
            if (existingSubWarehouse == null)
                throw new AppException("Subalmacen no encontrado", 404);

            return existingSubWarehouse;
        }

        /// <summary>
        /// Actualiza codigo si viene en request y no esta repetido.
        /// </summary>
        private async Task UpdateCodeIfNeededAsync(
            int id,
            SubWarehouseUpdateRequest request,
            SubWarehouse existingSubWarehouse)
        {
            if (string.IsNullOrWhiteSpace(request.Code)) return;

            bool codeExistsInAnotherRecord = await _repository.CodeExistsInOtherAsync(id, request.Code);
            if (codeExistsInAnotherRecord)
                throw new AppException($"Ya existe otro subalmacen con el codigo {request.Code}");

            existingSubWarehouse.Code = request.Code;
        }

        /// <summary>
        /// Actualiza codigo de almacen padre si viene informado.
        /// </summary>
        private static void UpdateWarehouseCodeIfNeeded(
            SubWarehouseUpdateRequest request,
            SubWarehouse existingSubWarehouse)
        {
            if (!string.IsNullOrWhiteSpace(request.WarehouseCode))
                existingSubWarehouse.WarehouseCode = request.WarehouseCode;
        }

        /// <summary>
        /// Actualiza nombre si viene informado.
        /// </summary>
        private static void UpdateNameIfNeeded(
            SubWarehouseUpdateRequest request,
            SubWarehouse existingSubWarehouse)
        {
            if (!string.IsNullOrWhiteSpace(request.Name))
                existingSubWarehouse.Name = request.Name;
        }

        /// <summary>
        /// Actualiza propiedades opcionales y estado activo.
        /// </summary>
        private static void UpdateProperties(
            SubWarehouseUpdateRequest request,
            SubWarehouse existingSubWarehouse)
        {
            existingSubWarehouse.Type = request.Type ?? existingSubWarehouse.Type;
            existingSubWarehouse.Area = request.Area ?? existingSubWarehouse.Area;
            existingSubWarehouse.Capacity = request.Capacity ?? existingSubWarehouse.Capacity;
            existingSubWarehouse.IsActive = request.IsActive ?? existingSubWarehouse.IsActive;
        }

        /// <summary>
        /// Guarda usuario de modificacion cuando viene en request.
        /// </summary>
        private static void UpdateModifiedByIfNeeded(
            SubWarehouseUpdateRequest request,
            SubWarehouse existingSubWarehouse)
        {
            if (!string.IsNullOrWhiteSpace(request.User))
                existingSubWarehouse.ModifiedBy = request.User;
        }

        /// <summary>
        /// Limpia claves de cache impactadas por cambios en subalmacenes.
        /// </summary>
        private async Task InvalidateSubWarehouseCacheAsync(int subWarehouseId)
        {
            await _cache.RemoveAsync(CacheKeys.SubWarehousesList);
            await _cache.RemoveAsync(CacheKeys.SiteStructureList);
            await _cache.RemoveAsync(CacheKeys.SubWarehouseById(subWarehouseId));
        }

        /// <summary>
        /// Deserializador generico para lectura de cache.
        /// </summary>
        private static T? DeserializeCache<T>(string cacheValue)
        {
            return JsonSerializer.Deserialize<T>(cacheValue, JsonOptions);
        }

        /// <summary>
        /// Serializador generico para escritura de cache.
        /// </summary>
        private static string SerializeCache<T>(T data)
        {
            return JsonSerializer.Serialize(data, JsonOptions);
        }
    }
}



