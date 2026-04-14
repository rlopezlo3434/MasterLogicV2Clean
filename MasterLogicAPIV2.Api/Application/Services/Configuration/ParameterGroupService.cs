using System.Text.Json;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Configuration
{
    public class ParameterGroupService : IParameterGroupService
    {
        private readonly IParameterGroupRepository _repository;
        private readonly ICacheService _cache;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public ParameterGroupService(IParameterGroupRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<ParameterGroup>> GetAllAsync()
        {
            string? cache = await _cache.GetStringAsync(CacheKeys.ParameterGroupsList);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                return JsonSerializer.Deserialize<List<ParameterGroup>>(cache, JsonOptions) ?? new List<ParameterGroup>();
            }

            List<ParameterGroup> data = await _repository.GetAllAsync();
            string json = JsonSerializer.Serialize(data, JsonOptions);

            await _cache.SetStringAsync(CacheKeys.ParameterGroupsList, json, TimeSpan.FromMinutes(10));

            return data;
        }

        public async Task<ParameterGroup?> GetByIdAsync(int id)
        {
            string? cache = await _cache.GetStringAsync(CacheKeys.ParameterGroupById(id));

            if (!string.IsNullOrWhiteSpace(cache) && cache != "null")
            {
                return JsonSerializer.Deserialize<ParameterGroup>(cache, JsonOptions);
            }

            ParameterGroup? data = await _repository.GetByIdAsync(id);

            if (data == null)
            {
                return null;
            }

            string json = JsonSerializer.Serialize(data, JsonOptions);
            await _cache.SetStringAsync(CacheKeys.ParameterGroupById(id), json, TimeSpan.FromMinutes(10));

            return data;
        }

        public async Task<ParameterGroup> CreateAsync(ParameterGroup parameterGroup)
        {
            if (string.IsNullOrWhiteSpace(parameterGroup.Name))
            {
                throw new AppException("El nombre del grupo de parametros es obligatorio");
            }

            ParameterGroup data = await _repository.AddAsync(parameterGroup);

            await _cache.RemoveAsync(CacheKeys.ParameterGroupsList);
            await _cache.RemoveAsync(CacheKeys.ParameterGroupById(data.Id));

            return data;
        }

        public async Task<ParameterGroup> UpdateAsync(int id, ParameterGroup parameterGroup)
        {
            if (string.IsNullOrWhiteSpace(parameterGroup.Name))
            {
                throw new AppException("El nombre del grupo de parametros es obligatorio");
            }

            ParameterGroup? existing = await _repository.GetByIdAsync(id);

            if (existing == null)
            {
                throw new AppException("Grupo de parametros no encontrado", 404);
            }

            existing.Name = parameterGroup.Name;
            existing.IsActive = parameterGroup.IsActive;
            existing.ModifiedBy = parameterGroup.ModifiedBy;
            existing.ModifiedAt = DateTime.UtcNow.AddHours(-5);

            ParameterGroup data = await _repository.UpdateAsync(existing);

            await _cache.RemoveAsync(CacheKeys.ParameterGroupsList);
            await _cache.RemoveAsync(CacheKeys.ParameterGroupById(data.Id));

            return data;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            bool deleted = await _repository.DeleteAsync(id);

            await _cache.RemoveAsync(CacheKeys.ParameterGroupsList);
            await _cache.RemoveAsync(CacheKeys.ParameterGroupById(id));

            return deleted;
        }
    }
}
