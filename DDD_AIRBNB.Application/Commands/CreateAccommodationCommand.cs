using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Application.AccommodationServices
{
    
    public record CreateAccommodationCommand(
        string Name,
        string Description,
        float Rating,
        string Street,
        string City,
        string Country,
        string HostName,
        string HostEmail,
        string Province,
        string ZipCode,
        Guid? HostId = null
    );
}
