using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAgency.Model;

public class SalesMan
{
    [Key] public Guid Id { get; set; }


    #region Relation

    public Guid? AirLineId { get; set; }
    [ForeignKey(nameof(AirLineId))] public AirLine? AirLine { get; set; }

    [InverseProperty(nameof(Agency.AirLineAccountManager))]
    public virtual List<Agency> Agencies { get; set; } = [];

    public Guid? PersonId { get; set; }
    [ForeignKey(nameof(PersonId))] public Person? Person { get; set; }

    #endregion
}