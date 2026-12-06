using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TravelAgency.Model
{
    public class User
    {
        [Key] public Guid Id { get; set; } = Guid.NewGuid();
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
}
