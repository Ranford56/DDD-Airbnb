using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD_AIRBNB.Domain.Common
{
    public abstract class BaseAuditableEntity<T> : BaseEntity<T>
    {
        
        public long CreatedUnixDate { get; set; }
        public long LastModifiedUnixDate { get; set; }
        public string CreatedBy { get; set; }
        public string LastModifiedBy { get; set; }

        private void SetCreatedAuditInfo(string createdBy)
        {
            if (CreatedUnixDate != 0) throw new InvalidOperationException("Info de auditoria ya fue creada");
            CreatedBy = createdBy;
            CreatedUnixDate = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        private void SetModifiedAuditInfo(string modifiedBy)
        {
            LastModifiedBy = modifiedBy;
            LastModifiedUnixDate = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
