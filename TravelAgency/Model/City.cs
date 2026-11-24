using System;
using System.Collections.Generic;
using System.Text;

namespace TravelAgency.Model
{
    public class City
    {
        public string? Name { get; set; }
        public string? AbbrCode { get; set; }
        public ICollection<Agency> Agencys = new List<Agency>();
    }
}
