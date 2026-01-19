using DDD_AIRBNB.Domain.Common;
using DDD_AIRBNB.Domain.ValueObjects;
using System;

namespace DDD_AIRBNB.Domain.Entities
{
    public class AccommodationEntity : BaseAuditableEntity<Guid>
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public AccommodationDetails Details { get; private set; }

        public Address? Address { get; private set; }

        public Guid HostId { get; private set; }

        public HostEntity? HostSnapshot { get; private set; }

        public AccommodationEntity(string name, string description, AccommodationDetails details, Address address, Guid hostId, HostEntity? hostSnapshot = null)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description ?? throw new ArgumentNullException(nameof(description));
            Details = details ?? throw new ArgumentNullException(nameof(details));
            Address = address ?? throw new ArgumentNullException(nameof(address));
            if (hostId == default) throw new ArgumentException("HostId es necesaria", nameof(hostId));
            HostId = hostId;
            HostSnapshot = hostSnapshot;
        }

        
        public void AssignHost(HostEntity host)
        {
            if (host == null) throw new ArgumentNullException(nameof(host));
            if (host.Id == default) throw new InvalidOperationException("Host id es necesaria para asignacion.");

            HostId = host.Id;
            HostSnapshot = host;
        }

        
        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nombre debe ser otorgado", nameof(name));
            Name = name;
        }

        
        public void UpdateDescription(string description)
        {
            Description = description ?? string.Empty;
        }

        
        public void UpdateDetails(AccommodationDetails details)
        {
            Details = details ?? throw new ArgumentNullException(nameof(details));
        }

        
        public void UpdateAddress(Address? address)
        {
            Address = address;
        }
    }
}
