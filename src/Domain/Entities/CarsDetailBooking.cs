namespace top.carservices.Domain.Entities;

public partial class CarsDetailBooking
{
    public string? Id { get; set; }

    public decimal? ItemNo { get; set; }

    public decimal? CarType { get; set; }

    public decimal? ReqType { get; set; }

    public string? BusinessDocNo { get; set; }

    public string? ReqFor { get; set; }

    public decimal? ReqFrom { get; set; }

    public DateTime? UseDateFrom { get; set; }

    public DateTime? UseDateTo { get; set; }

    public string? UseTimeFrom { get; set; }

    public string? UseTimeTo { get; set; }

    public string? LocationFrom { get; set; }

    public string? LocatonFromUrl { get; set; }

    public string? LocatonTo { get; set; }

    public string? LocatonToUrl { get; set; }

    public decimal? TransportType { get; set; }

    public string? TransportDetail { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }

    public decimal? OrderBy { get; set; }
}
