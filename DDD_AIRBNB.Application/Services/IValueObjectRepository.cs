using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Application.ValueObjects
{
    
    public interface IValueObjectRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
    }
}
