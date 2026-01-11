namespace top.carservices.Domain.Entities;

public partial class CarsMtCarcomp
{
    public decimal? Id { get; set; }

    public string? Name { get; set; }

    public string? ShortName { get; set; }

    public string? CarsFrom { get; set; }

    public string? Coordinator { get; set; }

    public string? Email { get; set; }

    public decimal? OrderBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }

    public string? TelNo { get; set; }
    public static CarsMtCarcomp Create(string Name,string ShortName,string CarsFrom,string Coordinator,string Email,decimal OrderBy,string UserCreate,string TelNo) => new()
    {
        Name = Name,
        ShortName = ShortName,
        CarsFrom = CarsFrom,
        Coordinator = Coordinator,
        Email = Email,
        OrderBy = OrderBy,
        UserCreate = UserCreate,
        TelNo = TelNo
    };
}
