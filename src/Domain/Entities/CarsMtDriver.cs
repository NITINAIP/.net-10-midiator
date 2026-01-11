using System.ComponentModel.DataAnnotations.Schema;

namespace top.carservices.Domain.Entities;

public partial class CarsMtDriver
{
    public virtual int? Id { get; set; }
    public virtual decimal? CarcompCode { get; set; }
    public virtual string? CarsFrom { get; set; }
    public virtual string? DriverCode { get; set; }
    public virtual string? DriverName { get; set; }
    public virtual decimal? CarsType { get; set; }
    public virtual string? CarModel { get; set; }
    public virtual string? CarColor { get; set; }
    public virtual string? VehicleRegistration { get; set; }
    public virtual string? TelNumber { get; set; }
    public virtual string? Temp1 { get; set; }
    public virtual string? Temp2 { get; set; }
    public virtual string? Temp3 { get; set; }
    public virtual string? CreateDate { get; set; }
    public virtual string? UserCreate { get; set; }
    public virtual string? UpdateDate { get; set; }
    public virtual string? UserUpdate { get; set; }
    public virtual string? Inactive { get; set; }
}
