namespace top.carservices.Domain.Entities;

public partial class CarsWfProcess
{
    public decimal? Id { get; set; }

    public string? DocNo { get; set; }

    public decimal? CarType { get; set; }

    public decimal? Year { get; set; }

    public decimal? Month { get; set; }

    public decimal? RunningNo { get; set; }

    public decimal? StepFlow { get; set; }

    public decimal? StatusFlow { get; set; }

    public string? CarsFromCode { get; set; }

    public string? Temp2 { get; set; }

    public string? Temp3 { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
}
