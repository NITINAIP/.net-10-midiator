namespace top.carservices.Domain.Entities;

public partial class CarsRoute
{
    public decimal? Id { get; set; }

    public decimal? ItemNo { get; set; }

    public decimal? Route { get; set; }

    public decimal? CarcompCode { get; set; }

    public string? CarcompName { get; set; }

    public decimal? DriverCode { get; set; }

    public string? DriverName { get; set; }

    public string? CarsTypeName { get; set; }

    public string? CarModel { get; set; }

    public string? CarColor { get; set; }

    public string? VehicleRegistration { get; set; }

    public string? TelNumber { get; set; }

    public decimal? OrderBy { get; set; }

    public string? Temp1 { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
