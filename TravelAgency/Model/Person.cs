using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TravelAgency.Model
{
    public class Person
    {
        public Guid? ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? NationalNo { get; set; }
        public SalePerson? SalePerson { get; set; }
        public AirLine? airline { get; set; }
        public Agency? agency { get; set; }
    }
}
