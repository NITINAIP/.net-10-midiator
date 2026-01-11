namespace top.carservices.Domain.Entities;

public partial class CarsMtComp
{
    public decimal? Id { get; set; }

    public string? CompCode { get; set; }

    public string? CompShortName { get; set; }

    public string? CompName { get; set; }

    public decimal? OrderBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
