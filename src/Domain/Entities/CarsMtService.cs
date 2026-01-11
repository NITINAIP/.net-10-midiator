namespace top.carservices.Domain.Entities;

public partial class CarsMtService
{
    public decimal? Id { get; set; }

    public string? Name { get; set; }

    public decimal? OrderBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
