using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TravelAgency.Model
{
    public class Agency
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        [ForeignKey(nameof(PersonId))] public int? PersonId { get; set; }
        public Person? person { get; set; }
        [ForeignKey(nameof(SalePersonId))]  public int? SalePersonId { get; set; }
        public SalePerson? SalePerson { get; set; }
        [ForeignKey(nameof(CityId))] public int? CityId { get; set; }
        public City? city { get; set; }
    }
}
