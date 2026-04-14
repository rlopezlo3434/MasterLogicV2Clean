using System.Text.Json;
using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Shared.Constants;
using MasterLogicAPIV2.Shared.Exceptions;

namespace MasterLogicAPIV2.Application.Services.Configuration
{
    public class ParameterService : IParameterService
    {
        private readonly IParameterRepository _repository;
        private readonly ICacheService _cache;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public ParameterService(IParameterRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<Parameter>> GetAllAsync()
        {
            string? cache = await _cache.GetStringAsync(CacheKeys.ParametersList);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                return JsonSerializer.Deserialize<List<Parameter>>(cache, JsonOptions) ?? new List<Parameter>();
            }

            List<Parameter> data = await _repository.GetAllAsync();
            string json = JsonSerializer.Serialize(data, JsonOptions);

            await _cache.SetStringAsync(CacheKeys.ParametersList, json, TimeSpan.FromMinutes(10));

            return data;
        }

        public async Task<List<Parameter>> GetByParameterGroupIdAsync(int parameterGroupId)
        {
            string cacheKey = CacheKeys.ParametersByGroupId(parameterGroupId);
            string? cache = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrWhiteSpace(cache))
            {
                return JsonSerializer.Deserialize<List<Parameter>>(cache, JsonOptions) ?? new List<Parameter>();
            }

            List<Parameter> data = await _repository.GetByParameterGroupIdAsync(parameterGroupId);
            string json = JsonSerializer.Serialize(data, JsonOptions);

            await _cache.SetStringAsync(cacheKey, json, TimeSpan.FromMinutes(10));

            return data;
        }

        public async Task<Parameter?> GetByIdAsync(int id)
        {
            string? cache = await _cache.GetStringAsync(CacheKeys.ParameterById(id));

            if (!string.IsNullOrWhiteSpace(cache) && cache != "null")
            {
                return JsonSerializer.Deserialize<Parameter>(cache, JsonOptions);
            }

            Parameter? data = await _repository.GetByIdAsync(id);

            if (data == null)
            {
                return null;
            }

            string json = JsonSerializer.Serialize(data, JsonOptions);
            await _cache.SetStringAsync(CacheKeys.ParameterById(id), json, TimeSpan.FromMinutes(10));

            return data;
        }

        public async Task<Parameter> CreateAsync(Parameter parameter)
        {
            ValidateParameter(parameter);

            Parameter data = await _repository.AddAsync(parameter);

            await _cache.RemoveAsync(CacheKeys.ParametersList);
            await _cache.RemoveAsync(CacheKeys.ParameterById(data.Id));
            await _cache.RemoveAsync(CacheKeys.ParametersByGroupId(data.ParameterGroupId));

            return data;
        }

        public async Task<Parameter> UpdateAsync(int id, Parameter parameter)
        {
            ValidateParameter(parameter);

            Parameter? existing = await _repository.GetByIdAsync(id);

            if (existing == null)
            {
                throw new AppException("Parametro no encontrado", 404);
            }

            int previousParameterGroupId = existing.ParameterGroupId;

            existing.ParameterGroupId = parameter.ParameterGroupId;
            existing.Description = parameter.Description;
            existing.Value1 = parameter.Value1;
            existing.Value2 = parameter.Value2;
            existing.Value3 = parameter.Value3;
            existing.IsActive = parameter.IsActive;
            existing.ModifiedBy = parameter.ModifiedBy;
            existing.ModifiedAt = DateTime.UtcNow.AddHours(-5);

            Parameter data = await _repository.UpdateAsync(existing);

            await _cache.RemoveAsync(CacheKeys.ParametersList);
            await _cache.RemoveAsync(CacheKeys.ParameterById(data.Id));
            await _cache.RemoveAsync(CacheKeys.ParametersByGroupId(previousParameterGroupId));
            await _cache.RemoveAsync(CacheKeys.ParametersByGroupId(data.ParameterGroupId));

            return data;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Parameter? existing = await _repository.GetByIdAsync(id);
            bool deleted = await _repository.DeleteAsync(id);

            await _cache.RemoveAsync(CacheKeys.ParametersList);
            await _cache.RemoveAsync(CacheKeys.ParameterById(id));

            if (existing != null)
            {
                await _cache.RemoveAsync(CacheKeys.ParametersByGroupId(existing.ParameterGroupId));
            }

            return deleted;
        }

        private static void ValidateParameter(Parameter parameter)
        {
            if (parameter.ParameterGroupId <= 0)
            {
                throw new AppException("El grupo de parametros es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(parameter.Description))
            {
                throw new AppException("La descripcion del parametro es obligatoria");
            }
        }
    }
}
