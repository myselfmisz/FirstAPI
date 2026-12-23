using System;
using System.Collections.Generic;

namespace ASPCoreWebAPICRUD.Models
{
    public partial class Person
    {
        public int PersonId { get; set; }
        public string LastName { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
    }
}
