using System.Text.Json;
using MasterLogicAPIV2.Application.DTOs.Response.Logistics;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Logistics
{
    /// <summary>
    /// Servicio de negocio para sedes.
    /// Centraliza operaciones CRUD y la construcción del árbol logístico
    /// que consume el frontend (sede -> almacén -> subalmacén -> ubicación).
    /// </summary>
    public class SiteService : ISiteService
    {
        /// <summary>
        /// Opciones JSON comunes para serializar/deserializar caché.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        // Repositorio principal de sedes.
        private readonly ISiteRepository _siteRepository;
        // Repositorio de almacenes para armar estructura.
        private readonly IWarehouseRepository _warehouseRepository;
        // Repositorio de subalmacenes para armar estructura.
        private readonly ISubWarehouseRepository _subWarehouseRepository;
        // Servicio de caché distribuida.
        private readonly ICacheService _cache;

        /// <summary>
        /// Constructor del servicio de sedes.
        /// </summary>
        public SiteService(
            ISiteRepository siteRepository,
            IWarehouseRepository warehouseRepository,
            ISubWarehouseRepository subWarehouseRepository,
            ICacheService cache)
        {
            _siteRepository = siteRepository;
            _warehouseRepository = warehouseRepository;
            _subWarehouseRepository = subWarehouseRepository;
            _cache = cache;
        }

        /// <summary>
        /// Obtiene el árbol logístico completo.
        /// Primero intenta leer de caché y, si no existe, lo reconstruye.
        /// </summary>
        public async Task<List<SiteTreeResponse>> GetStructureAsync()
        {
            // 1) Intento de lectura desde caché.
            string? cachedValue = await _cache.GetStringAsync(CacheKeys.SiteStructureList);
            List<SiteTreeResponse>? cachedStructure = TryGetCachedStructure(cachedValue);
            if (cachedStructure != null) return cachedStructure;

            // 2) Cache miss: se construye la estructura desde repositorios.
            List<SiteTreeResponse> structure = await BuildStructureAsync();
            string serializedStructure = SerializeCache(structure);

            // 3) Se guarda en caché para próximas consultas.
            await _cache.SetStringAsync(CacheKeys.SiteStructureList, serializedStructure, TimeSpan.FromHours(12));

            return structure;
        }

        /// <summary>
        /// Lista todas las sedes.
        /// Usa caché de lectura para reducir consultas repetidas.
        /// </summary>
        public async Task<List<Site>> GetAllAsync()
        {
            string? cachedValue = await _cache.GetStringAsync(CacheKeys.SitesList);
            List<Site>? cachedSites = TryGetCachedSites(cachedValue);
            if (cachedSites != null) return cachedSites;

            List<Site> sites = await _siteRepository.GetAllAsync();
            string serializedSites = SerializeCache(sites);

            await _cache.SetStringAsync(CacheKeys.SitesList, serializedSites, TimeSpan.FromMinutes(10));

            return sites;
        }

        /// <summary>
        /// Obtiene una sede por id con apoyo de caché por entidad.
        /// </summary>
        public async Task<Site?> GetByIdAsync(int id)
        {
            string cacheKey = CacheKeys.SiteById(id);
            string? cachedValue = await _cache.GetStringAsync(cacheKey);

            Site? cachedSite = TryGetCachedSite(cachedValue);
            if (cachedSite != null) return cachedSite;

            Site? site = await _siteRepository.GetByIdAsync(id);
            if (site == null) return null;

            string serializedSite = SerializeCache(site);

            await _cache.SetStringAsync(cacheKey, serializedSite, TimeSpan.FromMinutes(10));

            return site;
        }

        /// <summary>
        /// Crea una sede nueva y limpia caché relacionada.
        /// </summary>
        public async Task<Site> CreateAsync(Site site)
        {
            ValidateSiteCode(site.Code);

            Site createdSite = await _siteRepository.AddAsync(site);
            await InvalidateSiteCacheAsync(createdSite.Id);

            return createdSite;
        }

        /// <summary>
        /// Actualiza una sede existente y limpia caché relacionada.
        /// </summary>
        public async Task<Site> UpdateAsync(int id, Site site)
        {
            Site existingSite = await GetExistingSiteOrThrowAsync(id);

            existingSite.Code = site.Code;
            existingSite.Name = site.Name;

            Site updatedSite = await _siteRepository.UpdateAsync(existingSite);
            await InvalidateSiteCacheAsync(updatedSite.Id);

            return updatedSite;
        }

        /// <summary>
        /// Elimina una sede por id y limpia caché relacionada.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await _siteRepository.DeleteAsync(id);
            await InvalidateSiteCacheAsync(id);

            return deleted;
        }

        /// <summary>
        /// Construye el árbol logístico consumido por el frontend.
        /// Realiza agrupaciones en memoria para evitar búsquedas repetitivas.
        /// </summary>
        private async Task<List<SiteTreeResponse>> BuildStructureAsync()
        {
            List<Site> sites = await _siteRepository.GetAllAsync();
            List<Warehouse> warehouses = await _warehouseRepository.GetAllAsync();
            List<SubWarehouse> subWarehouses = await _subWarehouseRepository.GetAllForStructureAsync();

            // Índice por código de almacén para recuperar subalmacenes rápidamente.
            Dictionary<string, List<SubWarehouse>> subWarehouseByWarehouse = subWarehouses
                .Where(sa => sa.IsActive)
                .GroupBy(sa => sa.WarehouseCode)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Índice por código de sede para recuperar almacenes rápidamente.
            Dictionary<string, List<Warehouse>> warehouseBySite = warehouses
                .GroupBy(a => a.SiteCode)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Proyección final al DTO de árbol que espera el cliente.
            List<SiteTreeResponse> result = sites.Select(site =>
            {
                warehouseBySite.TryGetValue(site.Code, out var siteWarehouses);

                return new SiteTreeResponse
                {
                    Code = site.Code,
                    Name = site.Name,
                    Warehouses = (siteWarehouses ?? new List<Warehouse>())
                        .Select(warehouse =>
                        {
                            subWarehouseByWarehouse.TryGetValue(warehouse.Code, out var warehouseSubs);

                            return new WarehouseTreeResponse
                            {
                                Code = warehouse.Code,
                                Name = warehouse.Name,
                                SubWarehouses = (warehouseSubs ?? new List<SubWarehouse>())
                                    .Select(sub => new SubWarehouseTreeResponse
                                    {
                                        Id = sub.Id,
                                        Code = sub.Code,
                                        Name = sub.Name,
                                        Area = sub.Area,
                                        Capacity = sub.Capacity,
                                        TypeName = sub.Type.ToString(),
                                        IsActive = sub.IsActive,
                                        Locations = sub.Locations
                                            .Select(location => new LocationTreeResponse
                                            {
                                                Id = location.Id,
                                                Code = location.Code,
                                                Name = location.Name,
                                                SubWarehouseId = location.SubWarehouseId,
                                                IsActive = location.IsActive
                                            }).ToList()
                                    }).ToList()
                            };
                        }).ToList()
                };
            }).ToList();

            return result;
        }

        /// <summary>
        /// Intenta deserializar estructura completa desde caché.
        /// </summary>
        private static List<SiteTreeResponse>? TryGetCachedStructure(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue)) return null;
            return DeserializeCache<List<SiteTreeResponse>>(cachedValue);
        }

        /// <summary>
        /// Intenta deserializar lista de sedes desde caché.
        /// </summary>
        private static List<Site>? TryGetCachedSites(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue)) return null;
            return DeserializeCache<List<Site>>(cachedValue);
        }

        /// <summary>
        /// Intenta deserializar una sede individual desde caché.
        /// </summary>
        private static Site? TryGetCachedSite(string? cachedValue)
        {
            if (string.IsNullOrWhiteSpace(cachedValue) || cachedValue == "null") return null;
            return DeserializeCache<Site>(cachedValue);
        }

        /// <summary>
        /// Valida reglas mínimas de entrada para código de sede.
        /// </summary>
        private static void ValidateSiteCode(string? siteCode)
        {
            if (string.IsNullOrWhiteSpace(siteCode))
                throw new AppException("El codigo de la sede es obligatorio");
        }

        /// <summary>
        /// Recupera sede para actualización y lanza excepción si no existe.
        /// </summary>
        private async Task<Site> GetExistingSiteOrThrowAsync(int siteId)
        {
            Site? existingSite = await _siteRepository.GetByIdAsync(siteId);
            if (existingSite == null) throw new AppException("Sede no encontrada", 404);

            return existingSite;
        }

        /// <summary>
        /// Invalida todas las claves de caché impactadas por cambios de sede.
        /// </summary>
        private async Task InvalidateSiteCacheAsync(int siteId)
        {
            await _cache.RemoveAsync(CacheKeys.SitesList);
            await _cache.RemoveAsync(CacheKeys.SiteById(siteId));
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



