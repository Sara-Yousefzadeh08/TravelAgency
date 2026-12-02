using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TravelAgency.Model
{
    public class Agency
    {
        [Key] public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Tel { get; set; }


        #region Relations

        public Guid? AirLineAccountManagerId { get; set; }
        [ForeignKey(nameof(AirLineAccountManagerId))] public SalesMan? AirLineAccountManager { get; set; }

        public Guid? CityId { get; set; }
        [ForeignKey(nameof(CityId))] public City? City { get; set; }

        public Guid? ManagerId { get; set; }
        [ForeignKey(nameof(ManagerId))] public Person? Manager { get; set; }

        #endregion
    }
}