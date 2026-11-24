using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TravelAgency.Model
{
    public class AirLine
    {
        public string? Name { get; set; }
        public int? IataCode  { get; set; }
        public string? Phone { get; set; }
        [ForeignKey(nameof(Person))]
        public Person? person { get; set; }
        public Person? Manager { get; set; }
        public Person? SalePerson { get; set; }
        public ICollection<SalePerson> SalePersons { get; set; } = new List<SalePerson>();
    }
}
