
namespace top.carservices.Domain.Entities;

public partial class CarsApprover
{
    public decimal? Id { get; set; }

    public string? ApproverUsername { get; set; }

    public decimal? ApproverAction { get; set; }

    public string? ApproverReason { get; set; }

    public DateTime? ApproverActionDate { get; set; }

    public string? AdminUsername { get; set; }

    public decimal? AdminAction { get; set; }

    public string? AdminReason { get; set; }

    public DateTime? AdminActionDate { get; set; }
}
