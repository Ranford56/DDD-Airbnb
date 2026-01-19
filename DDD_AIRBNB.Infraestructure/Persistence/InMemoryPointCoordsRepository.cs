using DDD_AIRBNB.Application.ValueObjects;
using DDD_AIRBNB.Domain.ValueObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Infrastructure.Persistence
{
    
    public class InMemoryPointCoordsRepository : IValueObjectRepository<PointCoords>
    {
        private readonly List<PointCoords> _items;

        
        public InMemoryPointCoordsRepository()
        {
            _items = new List<PointCoords>
            {
                new PointCoords(40.4168, -3.7038),
                new PointCoords(37.7749, -122.4194)
            };
        }

        
        public Task<IEnumerable<PointCoords>> GetAllAsync() =>
            Task.FromResult<IEnumerable<PointCoords>>(_items);
    }
}
