using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TravelAgency.Model
{
    public class SalePerson
    {
        public int? ID { get; set; }
        [ForeignKey(nameof(Person))] public int? PersonId { get; set; }
        public Person? person { get; set; }
        [ForeignKey(nameof(AirlineId))] public int AirlineId { get; set; }
        public AirLine? AirLine { get; set; }
        public ICollection<Agency> Agencies { get; set; } = new List<Agency>();
    }
}
