using DDD_AIRBNB.Application.Services;
using DDD_AIRBNB.Domain.Repositories;
using DDD_AIRBNB.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Infrastructure.Persistence
{
    
    public class InMemoryAccomodationRepository : IRepository<AccommodationEntity, Guid>
    {
        
        private readonly ConcurrentDictionary<Guid, AccommodationEntity> _storage = new();

        
        public Task AddAsync(AccommodationEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id == default) entity.Id = Guid.NewGuid();

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            entity.CreatedUnixDate = now;
            entity.CreatedBy = "system"; 

            _storage[entity.Id] = entity;
            return Task.CompletedTask;
        }

        
        public Task DeleteAsync(AccommodationEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _storage.TryRemove(entity.Id, out _);
            return Task.CompletedTask;
        }

        
        public Task<AccommodationEntity?> GetByIdAsync(Guid id)
        {
            _storage.TryGetValue(id, out var entity);
            return Task.FromResult(entity);
        }

        
        public Task<IEnumerable<AccommodationEntity>> GetAllAsync()
        {
            var items = _storage.Values.ToList();
            return Task.FromResult<IEnumerable<AccommodationEntity>>(items);
        }

        
        public Task UpdateAsync(AccommodationEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            entity.LastModifiedUnixDate = now;
            entity.LastModifiedBy = "system";

            _storage[entity.Id] = entity;
            return Task.CompletedTask;
        }
    }
}
