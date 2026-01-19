using DDD_AIRBNB.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Domain.Entities
{
    public sealed class HostEntity : BaseAuditableEntity<Guid>
    {
        public HostEntity(string name, string email, string? phoneNumber)
        {
            Name = !string.IsNullOrEmpty(name) ? name : throw new ArgumentException("Nombre debe ser otorgado", nameof(name));

            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Correo electronico invalido", nameof(email));
            }

            Email = email;
            PhoneNumber = phoneNumber;
        }

        public string Name { get; private set; }
        public string Email { get; private set; }
        public string? PhoneNumber { get; private set; }

        
        public void UpdateName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Nombre debe ser otorgado", nameof(name));
            }
            Name = name;
        }

        
        public void UpdateContactInfo(string email, string? phoneNumber)
        {
            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Correo electronico invalido", nameof(email));
            }
            Email = email;
            PhoneNumber = phoneNumber;
        }

        
        private static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
        }
    }
}
