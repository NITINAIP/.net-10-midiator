namespace top.carservices.Domain.Entities;

public partial class CarsAuthorization
{
    public string? Username { get; set; }

    public string? SuperAdmin { get; set; }

    public string? PmsvAdmin { get; set; }

    public string? GsboAdmin { get; set; }

    public decimal? Id { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
