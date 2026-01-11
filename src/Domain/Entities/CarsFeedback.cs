namespace top.carservices.Domain.Entities;

public partial class CarsFeedback
{
    public decimal? Id { get; set; }

    public decimal? Complacency { get; set; }

    public string? ComplacencyDescription { get; set; }

    public string? Suggestion { get; set; }

    public string? Temp1 { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
