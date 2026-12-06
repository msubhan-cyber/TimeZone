using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Domain.Common;

namespace TimeZone.Domain.Entities.Identity
{
    public class Address : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string RecipientName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Province { get; set; }
        public string? PostalCode { get; set; }
        public bool IsDefault { get; set; }
    }
}
