using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Domain.ValueObjects
{
    
    public sealed record PointCoords(double Latitude, double Longitude);
}
