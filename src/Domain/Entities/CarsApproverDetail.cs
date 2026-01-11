namespace top.carservices.Domain.Entities;

public partial class CarsApproverDetail
{
    public decimal? Id { get; set; }

    public string? ApproverUsername { get; set; }

    public decimal? ApproverAction { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? AdminAssignUsername { get; set; }

    public decimal? AdminAction { get; set; }

    public DateTime? AssignDate { get; set; }

    public string? SubmitUsername { get; set; }

    public DateTime? SubmitDate { get; set; }
}
