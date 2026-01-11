using System.ComponentModel.DataAnnotations;

namespace top.carservices.Domain.Entities;

public partial class CarsUserProfile
{
    public string? Username { get; set; }
    public string? EmpId { get; set; }

    public string? Address { get; set; }

    public string? AddressUrl { get; set; }

    public string? TelNo { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }

    public string? ImgName { get; set; }

    public string? ImgPath { get; set; }

    public string? StatusUploadImg { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Address4 { get; set; }
}
