namespace top.carservices.Domain.Entities;
public partial class BzMasterWb
{
    public string Wbs { get; set; } = null!;

    public string? WbsDesc { get; set; }

    public string? PersonRespCode { get; set; }

    public string? PersonRespDesc { get; set; }

    public string? CostCenterResp { get; set; }

    public string? CostCenterReq { get; set; }

    public string? ControlingArea { get; set; }

    public string? ComCode { get; set; }

    public string? Currency { get; set; }

    public string? PmPcoDfp { get; set; }

    public string? FcoDfcp { get; set; }

    public string? Token { get; set; }

    public decimal? Userstatus { get; set; }
}
