
namespace top.carservices.Domain.Entities;

public partial class CarsAdUser
{
    public string? Id { get; set; }

    public string? DisplayName { get; set; }

    public string? GiveName { get; set; }

    public string? JobTitle { get; set; }

    public string? Mail { get; set; }

    public string? Mobilephone { get; set; }

    public string? Officelocation { get; set; }

    public string? Preferredlanguage { get; set; }

    public string? Surname { get; set; }

    /// <summary>
    /// key azure
    /// </summary>
    public string? Userprincipalname { get; set; }
}
