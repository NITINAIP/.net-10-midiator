namespace top.carservices.Domain.Entities;

public partial class CarsDetailReq
{
    public decimal? Id { get; set; }

    public string? DocNo { get; set; }

    public string? ReqUserName { get; set; }

    public string? ReqUserDisplay { get; set; }

    public string? ReqIdicator { get; set; }

    public string? ReqTelNumber { get; set; }

    public string? OnBehalfOf { get; set; }

    public string? ObhEmpId { get; set; }

    public string? ObhUserName { get; set; }

    public string? ObhIdicator { get; set; }

    public string? ObhTelNumber { get; set; }

    public string? ProjectWork { get; set; }

    public string? AccountCode { get; set; }

    public string? CostCenter { get; set; }

    public string? IoNo { get; set; }

    public decimal? CostComp { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
