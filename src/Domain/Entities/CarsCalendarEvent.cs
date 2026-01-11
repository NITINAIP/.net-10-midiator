namespace top.carservices.Domain.Entities;

public partial class CarsCalendarEvent
{
    public decimal? Id { get; set; }

    public decimal? ItemNo { get; set; }

    public string? DocNo { get; set; }

    public decimal? BookingId { get; set; }

    public string? DriverCode { get; set; }

    public string? DriverName { get; set; }

    public DateTime? DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    public string? LocationFrom { get; set; }

    public string? LocationTo { get; set; }

    public string? TimeStart { get; set; }

    public string? TimeEnd { get; set; }

    public decimal? TransportType { get; set; }

    public string? TravelorId { get; set; }

    public string? TravelorName { get; set; }

    public string? TelNumber { get; set; }

    public string? Detail { get; set; }

    public decimal? CarcompCode { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }

    public decimal? BookingItemNo { get; set; }

    public decimal? AssignRoute { get; set; }
}
