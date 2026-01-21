using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity.Domain.ValueObjects
{
    public class LocationTypeId
    {
        public Guid Value { get; }
        public LocationTypeId(Guid value) => Value = value;
        public static LocationTypeId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("LocationTypeId cannot be empty.");
            }
            return new LocationTypeId(value);
        }
    }
}
