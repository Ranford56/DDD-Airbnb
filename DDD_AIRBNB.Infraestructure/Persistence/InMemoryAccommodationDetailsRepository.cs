using DDD_AIRBNB.Application.ValueObjects;
using DDD_AIRBNB.Domain.ValueObjects;
using DDD_AIRBNB.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Infrastructure.Persistence
{
    
    public class InMemoryAccommodationDetailsRepository : IValueObjectRepository<AccommodationDetails>
    {
        private readonly List<AccommodationDetails> _items;

        
        public InMemoryAccommodationDetailsRepository()
        {
            _items = new List<AccommodationDetails>
            {
                new AccommodationDetails(
                    keywords: null,
                    houseRules: null,
                    cancellationPolicies: CancellationPolicy.NoCancelation,
                    amenities: null,
                    ratings: null
                ),
                new AccommodationDetails(
                    keywords: null,
                    houseRules: null,
                    cancellationPolicies: CancellationPolicy.NoCancelation,
                    amenities: null,
                    ratings: null
                )
            };
        }

        
        public Task<IEnumerable<AccommodationDetails>> GetAllAsync() =>
            Task.FromResult<IEnumerable<AccommodationDetails>>(_items);
    }
}
