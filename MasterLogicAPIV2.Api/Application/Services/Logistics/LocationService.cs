using System.Text.Json;
using MasterLogicAPIV2.Application.DTOs.Request.Logistics;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Logistics
{
    /// <summary>
    /// Servicio de negocio para ubicaciones.
    /// Orquesta CRUD, validaciones y consultas de catalogos de estructura.
    /// </summary>
    public class LocationService : ILocationService
    {
        /// <summary>
        /// Opciones JSON comunes para serializar/deserializar cache.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        // Repositorio principal de ubicaciones.
        private readonly ILocationRepository _repository;
        // Servicio de cache distribuida.
        private readonly ICacheService _cache;

        /// <summary>
        /// Constructor del servicio de ubicaciones.
        /// </summary>
        public LocationService(ILocationRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        /// <summary>
        /// Lista todas las ubicaciones con estrategia cache-first.
        /// </summary>
        public async Task<List<LocationListItemResponse>> GetAllAsync()
        {
            string? cachedValue = await _cache.GetStringAsync(CacheKeys.LocationsList);
            List<LocationListItemResponse>? cachedLocations = TryGetCachedLocations(cachedValue);
            if (cachedLocations != null) return cachedLocations;

            List<LocationListItemResponse> locations = await _repository.GetAllListAsync();
            string serializedLocations = SerializeCache(locations);

            await _cache.SetStringAsync(
                CacheKeys.LocationsList,
                serializedLocations,
                TimeSpan.FromMinutes(1));

            return locations;
        }

        /// <summary>
        /// Obtiene una ubicacion por id y la proyecta al DTO de lista.
        /// </summary>
        public async Task<LocationListItemResponse?> GetByIdAsync(int id)
        {
            string cacheKey = CacheKeys.LocationById(id);
            string? cachedValue = await _cache.GetStringAsync(cacheKey);

            LocationListItemResponse? cachedLocation = TryGetCachedLocation(cachedValue);
            if (cachedLocation != null) return cachedLocation;

            Location? location = await _repository.GetByIdAsync(id);
            if (location == null || location.SubWarehouse == null) return null;

            LocationListItemResponse response = MapToLocationListItemResponse(location);
            string serializedLocation = SerializeCache(response);

            await _cache.SetStringAsync(
                cacheKey,
                serializedLocation,
                TimeSpan.FromMinutes(1));

            return response;
        }

        /// <summary>
        /// Crea una ubicacion nueva validando duplicidad de codigo.
        /// </summary>
        public async Task<Location> CreateAsync(LocationCreateRequest request)
        {
            bool codeExists = await ValidateCodeDoesNotExistAsync(request.Code);
            if (codeExists) throw new AppException($"Ya existe una ubicacion con el codigo {request.Code}");

            Location entity = new()
            {
                SubWarehouseId = request.SubWarehouseId,
                Code = request.Code,
                Name = request.Name,
                IsActive = request.IsActive,
                CreatedBy = request.User ?? string.Empty
            };

            Location createdLocation = await _repository.AddAsync(entity);
            await InvalidateLocationCacheAsync(createdLocation.Id);

            return createdLocation;
        }

        /// <summary>
        /// Actualiza una ubicacion existente aplicando solo campos enviados.
        /// </summary>
        public async Task<Location> UpdateAsync(int id, LocationUpdateRequest request)
        {
            Location existingLocation = await GetExistingLocationOrThrowAsync(id);

            await UpdateCodeIfNeededAsync(id, request, existingLocation);
            UpdateSubWarehouseIfNeeded(request, existingLocation);
            UpdateNameIfNeeded(request, existingLocation);
            UpdateStatus(request, existingLocation);
            UpdateModifiedByIfNeeded(request, existingLocation);

            existingLocation.ModifiedAt = DateTime.UtcNow;

            Location updatedLocation = await _repository.UpdateAsync(existingLocation);
            await InvalidateLocationCacheAsync(id);

            return updatedLocation;
        }

        /// <summary>
        /// Elimina una ubicacion por id y limpia cache asociada.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await _repository.DeleteAsync(id);
            await InvalidateLocationCacheAsync(id);

            return deleted;
        }

        /// <summary>
        /// Devuelve catalogo de edificios para filtros en frontend.
        /// </summary>
        public async Task<List<LocationStructureResponse>> GetBuildingsAsync()
        {
            IEnumerable<StructureCatalogItem> buildings =
                (await _repository.GetBuildingsAsync()).Select(MapToStructureCatalogItem);

            return MapStructureResponses(buildings);
        }

        /// <summary>
        /// Devuelve catalogo de pisos para filtros en frontend.
        /// </summary>
        public async Task<List<LocationStructureResponse>> GetFloorsAsync()
        {
            IEnumerable<StructureCatalogItem> floors =
                (await _repository.GetFloorsAsync()).Select(MapToStructureCatalogItem);

            return MapStructureResponses(floors);
        }

        /// <summary>
        /// Devuelve catalogo de estructuras para filtros en frontend.
        /// </summary>
        public async Task<List<LocationStructureResponse>> GetStructuresAsync()
        {
            IEnumerable<StructureCatalogItem> structures =
                (await _repository.GetStructuresAsync()).Select(MapToStructureCatalogItem);

            return MapStructureResponses(structures);
        }

        /// <summary>
        /// Intenta deserializar lista de ubicaciones desde cache.
        /// </summary>
        private static List<LocationListItemResponse>? TryGetCachedLocations(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue)) return null;
            return DeserializeCache<List<LocationListItemResponse>>(cachedValue);
        }

        /// <summary>
        /// Intenta deserializar una ubicacion desde cache.
        /// </summary>
        private static LocationListItemResponse? TryGetCachedLocation(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue) || cachedValue == "null") return null;
            return DeserializeCache<LocationListItemResponse>(cachedValue);
        }

        /// <summary>
        /// Valida si ya existe una ubicacion con el codigo solicitado.
        /// </summary>
        private async Task<bool> ValidateCodeDoesNotExistAsync(string code)
        {
            return await _repository.CodeExistsAsync(code);
        }

        /// <summary>
        /// Recupera ubicacion para edicion; lanza 404 si no existe.
        /// </summary>
        private async Task<Location> GetExistingLocationOrThrowAsync(int id)
        {
            Location? existingLocation = await _repository.GetByIdForUpdateAsync(id);
            if (existingLocation == null) throw new AppException("Ubicacion no encontrada", 404);

            return existingLocation;
        }

        /// <summary>
        /// Cambia codigo cuando viene informado y no esta duplicado.
        /// </summary>
        private async Task UpdateCodeIfNeededAsync(
            int id,
            LocationUpdateRequest request,
            Location existingLocation)
        {
            if (string.IsNullOrWhiteSpace(request.Code)) return;

            bool codeExistsInAnotherRecord =
                await _repository.CodeExistsInOtherAsync(id, request.Code);

            if (codeExistsInAnotherRecord)
                throw new AppException($"Ya existe otra ubicacion con el codigo {request.Code}");

            existingLocation.Code = request.Code;
        }

        /// <summary>
        /// Cambia subalmacen cuando viene en el request.
        /// </summary>
        private static void UpdateSubWarehouseIfNeeded(
            LocationUpdateRequest request,
            Location existingLocation)
        {
            if (request.SubWarehouseId.HasValue)
                existingLocation.SubWarehouseId = request.SubWarehouseId.Value;
        }

        /// <summary>
        /// Cambia nombre cuando viene en el request.
        /// </summary>
        private static void UpdateNameIfNeeded(
            LocationUpdateRequest request,
            Location existingLocation)
        {
            if (!string.IsNullOrWhiteSpace(request.Name))
                existingLocation.Name = request.Name;
        }

        /// <summary>
        /// Actualiza estado activo respetando valor actual cuando no se envia.
        /// </summary>
        private static void UpdateStatus(
            LocationUpdateRequest request,
            Location existingLocation)
        {
            existingLocation.IsActive = request.IsActive ?? existingLocation.IsActive;
        }

        /// <summary>
        /// Registra usuario modificador si viene informado.
        /// </summary>
        private static void UpdateModifiedByIfNeeded(
            LocationUpdateRequest request,
            Location existingLocation)
        {
            if (!string.IsNullOrWhiteSpace(request.User))
                existingLocation.ModifiedBy = request.User;
        }

        /// <summary>
        /// Limpia claves de cache impactadas por cambios en ubicaciones.
        /// </summary>
        private async Task InvalidateLocationCacheAsync(int locationId)
        {
            await _cache.RemoveAsync(CacheKeys.LocationsList);
            await _cache.RemoveAsync(CacheKeys.SiteStructureList);
            await _cache.RemoveAsync(CacheKeys.LocationById(locationId));
        }

        /// <summary>
        /// Convierte entidad Location al DTO usado en listados.
        /// </summary>
        private static LocationListItemResponse MapToLocationListItemResponse(Location location)
        {
            return new LocationListItemResponse
            {
                Id = location.Id,
                Code = location.Code,
                Name = location.Name,
                SubWarehouseId = location.SubWarehouseId,
                SubWarehouseName = location.SubWarehouse!.Name,
                SubWarehouseCode = location.SubWarehouse.Code
            };
        }

        /// <summary>
        /// Convierte parametro generico de configuracion al modelo interno.
        /// </summary>
        private static StructureCatalogItem MapToStructureCatalogItem(Parameter parameter)
        {
            return new StructureCatalogItem
            {
                Description = parameter.Description,
                Value1 = parameter.Value1
            };
        }

        /// <summary>
        /// Proyecta items de catalogo al DTO que consume el cliente.
        /// </summary>
        private static List<LocationStructureResponse> MapStructureResponses(
            IEnumerable<StructureCatalogItem> items)
        {
            return items
                .Select(item => new LocationStructureResponse
                {
                    Name = item.Description,
                    Code = item.Value1
                })
                .ToList();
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

    /// <summary>
    /// Modelo intermedio para normalizar filas de catalogos de estructura.
    /// </summary>
    public class StructureCatalogItem
    {
        public string Description { get; set; } = string.Empty;
        public string Value1 { get; set; } = string.Empty;
    }
}



