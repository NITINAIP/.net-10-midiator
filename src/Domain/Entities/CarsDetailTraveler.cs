namespace top.carservices.Domain.Entities;

public partial class CarsDetailTraveler
{
    public decimal? Id { get; set; }

    public decimal? ItemNoBooking { get; set; }

    public decimal? NoDisp { get; set; }

    public string? UmsId { get; set; }

    public string? UmsUsername { get; set; }

    public string? TelNumber { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
