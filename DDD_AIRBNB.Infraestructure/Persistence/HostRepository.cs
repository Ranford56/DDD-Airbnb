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
    public class InMemoryHostRepository : IRepository<HostEntity, Guid>
    {
        private readonly ConcurrentDictionary<Guid, HostEntity> _storage = new();

        public InMemoryHostRepository()
        {
            
            SeedInitialData();
        }

        private void SeedInitialData()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var initialHosts = new List<HostEntity>
            {
                new HostEntity("Alice Johnson", "alice.johnson@example.com", "+1-555-0100"),
                new HostEntity("Bob Martinez", "bob.martinez@example.com", "+1-555-0101"),
                new HostEntity("Carla Rivera", "carla.rivera@example.com", null)
            };

            foreach (var host in initialHosts)
            {
                if (host.Id == default) host.Id = Guid.NewGuid();

                host.CreatedUnixDate = now;
                host.CreatedBy = "system";

                _storage[host.Id] = host;
            }
        }

        
        public Task AddAsync(HostEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id == default) entity.Id = Guid.NewGuid();

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            entity.CreatedUnixDate = now;
            entity.CreatedBy = "system";

            _storage[entity.Id] = entity;
            return Task.CompletedTask;
        }

        
        public Task DeleteAsync(HostEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _storage.TryRemove(entity.Id, out _);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_storage.ContainsKey(id));
        }

        
        public Task<HostEntity?> GetByIdAsync(Guid id)
        {
            _storage.TryGetValue(id, out var entity);
            return Task.FromResult(entity);
        }

        
        public Task<IEnumerable<HostEntity>> GetAllAsync()
        {
            var items = _storage.Values.ToList();
            return Task.FromResult<IEnumerable<HostEntity>>(items);
        }

        
        public Task UpdateAsync(HostEntity entity)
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
