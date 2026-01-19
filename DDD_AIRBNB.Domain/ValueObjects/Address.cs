using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Domain.ValueObjects
{
    
    public class Address
    {
        public Address(PointCoords coords, string streetName, string city, string province, string country, string zipCode)
        {
            Coords = coords;
            StreetName = streetName;
            City = city;
            Province = province;
            Country = country;
            ZipCode = zipCode;
        }
        public PointCoords Coords { get; private set; }
        public string StreetName { get; private set; }
        public string City { get; private set; }
        public string Province { get; private set; }
        public string Country { get; private set; }
        public string ZipCode { get; private set; }
    }
}
