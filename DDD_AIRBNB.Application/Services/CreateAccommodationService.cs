using DDD_AIRBNB.Domain.Repositories;
using DDD_AIRBNB.Domain.Entities;
using DDD_AIRBNB.Domain.ValueObjects;
using System;
using System.Threading.Tasks;
using DDD_AIRBNB.Domain.Enums;
using System.Collections.Generic;
using System.Linq;

namespace DDD_AIRBNB.Application.AccommodationServices
{
    public class CreateAccommodationService
    {
        private readonly IRepository<AccommodationEntity, Guid> _repo;
        private readonly IRepository<HostEntity, Guid> _hostRepo;

        
        public CreateAccommodationService(
            IRepository<AccommodationEntity, Guid> repo,
            IRepository<HostEntity, Guid> hostRepo)
        {
            _repo = repo;
            _hostRepo = hostRepo;
        }

        
        public async Task<AccommodationEntity> ExecuteAsync(CreateAccommodationCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));

            HostEntity host;
            if (command is { HostId: Guid hostId } && hostId != default)
            {
                
                host = await _hostRepo.GetByIdAsync(hostId)
                    ?? throw new InvalidOperationException($"Host con id {hostId} no fue encontrado");
            }
            else
            {
                
                host = new HostEntity(command.HostName, command.HostEmail, null);
                await _hostRepo.AddAsync(host);
            }

            
            var initialRatings = command.Rating > 0 ? new[] { (double)command.Rating } : null;

            var details = new AccommodationDetails(
                keywords: null,
                houseRules: null,
                cancellationPolicies: CancellationPolicy.NoCancelation,
                amenities: null
            );

            var address = new Address(
                coords: new PointCoords(0, 0),
                streetName: command.Street,
                city: command.City,
                province: command.Province,
                country: command.Country,
                zipCode: command.ZipCode
            );

            var accommodation = new AccommodationEntity(
                command.Name,
                command.Description,
                details,
                address,
                host.Id,
                host
            );

            
            accommodation.AssignHost(host);

            
            await _repo.AddAsync(accommodation);

            return accommodation;
        }

        
        public Task<AccommodationEntity?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

        
        public async Task<IEnumerable<AccommodationEntity>> GetAllAsync() => await _repo.GetAllAsync();

        
        public async Task DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new InvalidOperationException($"Accommodation con {id} no fue encontrada.");
            await _repo.DeleteAsync(entity);
        }

        
        public async Task<AccommodationEntity> UpdateAsync(Guid id, CreateAccommodationCommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new InvalidOperationException($"Accommodation con {id} no fue encontrada.");

            HostEntity host;
            if (command is { HostId: Guid hostId } && hostId != default)
            {
                host = await _hostRepo.GetByIdAsync(hostId)
                    ?? throw new InvalidOperationException($"Host con id {hostId} no fue encontrado.");
            }
            else
            {
                host = new HostEntity(command.HostName, command.HostEmail, existing.HostSnapshot?.PhoneNumber);
                await _hostRepo.AddAsync(host);
            }

            var details = new AccommodationDetails(
                keywords: existing.Details?.Keywords,
                houseRules: existing.Details?.HouseRules,
                cancellationPolicies: existing.Details?.CancellationPolicies ?? CancellationPolicy.NoCancelation,
                amenities: existing.Details?.Amenities
            );

            var address = new Address(
                coords: existing.Address?.Coords ?? new PointCoords(0, 0),
                streetName: command.Street,
                city: command.City,
                province: command.Province,
                country: command.Country,
                zipCode: command.ZipCode
            );

            
            existing.UpdateName(command.Name);
            existing.UpdateDescription(command.Description);
            existing.UpdateDetails(details);
            existing.UpdateAddress(address);
            existing.AssignHost(host);

            await _repo.UpdateAsync(existing);

            return existing;
        }

        
        public async Task SetAddressAsync(Guid accommodationId, Address address)
        {
            if (address == null) throw new ArgumentNullException(nameof(address));
            var existing = await _repo.GetByIdAsync(accommodationId);
            if (existing == null) throw new InvalidOperationException($"Accommodation with id {accommodationId} not found.");

            existing.UpdateAddress(address);
            await _repo.UpdateAsync(existing);
        }

        
        public async Task ClearAddressAsync(Guid accommodationId)
        {
            var existing = await _repo.GetByIdAsync(accommodationId);
            if (existing == null) throw new InvalidOperationException($"Accommodation with id {accommodationId} not found.");

            existing.UpdateAddress(null);
            await _repo.UpdateAsync(existing);
        }

        
        public async Task SetDetailsAsync(Guid accommodationId, AccommodationDetails details)
        {
            if (details == null) throw new ArgumentNullException(nameof(details));
            var existing = await _repo.GetByIdAsync(accommodationId);
            if (existing == null) throw new InvalidOperationException($"Accommodation with id {accommodationId} not found.");

            existing.UpdateDetails(details);
            await _repo.UpdateAsync(existing);
        }

        
        public async Task ChangeHostAsync(Guid accommodationId, Guid hostId)
        {
            if (hostId == default) throw new ArgumentException("hostId must be provided", nameof(hostId));

            var host = await _hostRepo.GetByIdAsync(hostId);
            if (host == null) throw new InvalidOperationException($"Host with id {hostId} not found.");

            var existing = await _repo.GetByIdAsync(accommodationId);
            if (existing == null) throw new InvalidOperationException($"Accommodation with id {accommodationId} not found.");

            existing.AssignHost(host);
            await _repo.UpdateAsync(existing);
        }

        
        public async Task AddRatingAsync(Guid accommodationId, double rating)
        {
            if (rating < 0.0 || rating > 5.0) throw new ArgumentException("Rating must be between 0 and 5", nameof(rating));

            var existing = await _repo.GetByIdAsync(accommodationId);
            if (existing == null) throw new InvalidOperationException($"Accommodation with id {accommodationId} not found.");

            var updatedDetails = existing.Details.AddRating(rating);
            existing.UpdateDetails(updatedDetails);
            await _repo.UpdateAsync(existing);
        }
    }
}
