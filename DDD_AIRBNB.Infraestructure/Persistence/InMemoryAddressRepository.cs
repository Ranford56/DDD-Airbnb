using DDD_AIRBNB.Application.ValueObjects;
using DDD_AIRBNB.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Infrastructure.Persistence
{
    
    public class InMemoryAddressRepository : IValueObjectRepository<Address>
    {
        private readonly List<Address> _items;

        public InMemoryAddressRepository()
        {
            _items = new List<Address>
            {
                new Address(new PointCoords(40.4168, -3.7038), "Calle Mayor 1", "Madrid", "Madrid", "Spain", "28013"),
                new Address(new PointCoords(37.7749, -122.4194), "Market St 1355", "San Francisco", "CA", "USA", "94103")
            };
        }

        
        public Task<IEnumerable<Address>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Address>>(_items);
    }
}
