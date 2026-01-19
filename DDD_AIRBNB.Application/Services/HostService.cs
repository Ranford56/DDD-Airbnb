using DDD_AIRBNB.Application.HostServices;
using DDD_AIRBNB.Domain.Entities;
using DDD_AIRBNB.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Application.Services
{
    public class HostService
    {
        private readonly IRepository<HostEntity, Guid> _repo;

        
        public HostService(IRepository<HostEntity, Guid> repo)
        {
            _repo = repo;
        }

        
        public async Task<HostEntity> CreateAsync(CreateHostCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var host = new HostEntity(command.Name, command.Email, command.PhoneNumber);
            await _repo.AddAsync(host);
            return host;
        }

        
        public Task<HostEntity?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

        
        public Task<IEnumerable<HostEntity>> GetAllAsync() => _repo.GetAllAsync();

        
        public async Task<HostEntity> UpdateAsync(Guid id, CreateHostCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new InvalidOperationException($"Host con id {id} no fue encontrado.");

            
            existing.UpdateName(command.Name);
            existing.UpdateContactInfo(command.Email, command.PhoneNumber);

            await _repo.UpdateAsync(existing);
            return existing;
        }

        
        public async Task DeleteAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new InvalidOperationException($"Host con id  {id}  no fue encontrado.");
            await _repo.DeleteAsync(existing);
        }
    }
}
