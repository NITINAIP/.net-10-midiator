using System.ComponentModel.DataAnnotations;

namespace top.carservices.Domain.Entities;

public partial class BzMasterGl
{

    public string GlNo { get; set; } = null!;

    public string? GlDesc { get; set; }
    [Key]
    public string? Token { get; set; }

    public decimal? Userstatus { get; set; }
}
