using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAgency.Model;

public class City
{
    [Key] public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? AbbrCode { get; set; }


    #region Relations

    [InverseProperty(nameof(Agency.City))]
    public virtual List<Agency> Agencies { get; set; } = [];

    #endregion
}