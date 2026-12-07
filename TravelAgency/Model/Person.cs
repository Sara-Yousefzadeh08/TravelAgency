using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAgency.Model;

public class Person
{
    [Key] public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? NationalNo { get; set; }

    [NotMapped] public string? FullName => FirstName + " " + LastName;
  

    #region Relation

    [InverseProperty(nameof(AirLine.Manager))]
    public AirLine? AirLine { get; set; }

    [InverseProperty(nameof(SalesMan.Person))]
    public SalesMan? SalePerson { get; set; }

    [InverseProperty(nameof(Agency.Manager))]
    public Agency? Agency { get; set; }

    #endregion
}