using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAgency.Model
{
    public class AirLine
    {
        [Key] public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool? IsDom { get; set; } = true;
        public string? IataCode { get; set; }
        public string? Tel { get; set; }

        [NotMapped] public string? IsDomDesc => (IsDom ?? true) ? "داخلی" : "خارجی";

        #region Relations

        public Guid? ManagerId { get; set; }
        [ForeignKey(nameof(ManagerId))] public Person? Manager { get; set; }

        [InverseProperty(nameof(SalesMan.AirLine))]
        public virtual List<SalesMan> SalePersons { get; set; } = [];

        #endregion
    }
}