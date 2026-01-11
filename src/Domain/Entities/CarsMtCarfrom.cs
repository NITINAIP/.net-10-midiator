namespace top.carservices.Domain.Entities;

public partial class CarsMtCarfrom
{
    public decimal? Id { get; set; }

    public string? Name { get; set; }

    public decimal? OrderBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UserCreate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UserUpdate { get; set; }
    public static CarsMtCarfrom Create(string name)
    {
        return new CarsMtCarfrom
        {
            Name = name
        };
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
    public void UpdateId(decimal id)
    {
        Id = id;
    }

}
