using System.ComponentModel.DataAnnotations;

namespace top.carservices.Domain.Entities;

public partial class BzUser
{
    public string Employeeid { get; set; } = null!;

    public string? Userid { get; set; }

    public string? Companycode { get; set; }

    public string? Function { get; set; }

    public string? Department { get; set; }

    public string? Division { get; set; }

    public string? Sections { get; set; }

    public string? Units { get; set; }

    public string? Orgid { get; set; }

    public string? Posid { get; set; }

    public string? Objenfullname { get; set; }

    public string? Objthfullname { get; set; }

    public string? Poscat { get; set; }

    public string? Empstatus { get; set; }

    public string? Empcat { get; set; }

    public string? Persarea { get; set; }

    public string? Persubarea { get; set; }

    public string? Empgroup { get; set; }

    public string? Empsubgroup { get; set; }

    public string? Thname { get; set; }

    public string? Thtitle { get; set; }

    public string? Thfirstname { get; set; }

    public string? Thlastname { get; set; }

    public string? Entitle { get; set; }

    public string? Enfirstname { get; set; }

    public string? Enlastname { get; set; }

    public string? Gender { get; set; }

    public string? Referenceid { get; set; }

    public string? Email { get; set; }

    public string? Supervisor { get; set; }

    public string? Managerial { get; set; }

    public string? Contract { get; set; }

    public string? Holderposition { get; set; }

    public string? Reporttopos { get; set; }

    public string? Reporttoid { get; set; }

    public string? Reporttoname { get; set; }

    public string? Reporttoemail { get; set; }

    public string? Token { get; set; }

    public string? Imgurl { get; set; }

    public string? Orgname { get; set; }

    public string? ManagerEmpid { get; set; }

    public string? Sh { get; set; }

    public string? Vp { get; set; }

    public string? Aep { get; set; }

    public string? Evp { get; set; }

    public string? Sevp { get; set; }

    public string? Ceo { get; set; }

    public string? Costcenter { get; set; }

    public decimal? Userstatus { get; set; }

    public string? Action { get; set; }

    public DateTime? ActionDate { get; set; }

    public DateTime? Updateddate { get; set; }

    public decimal? RoleId { get; set; }

    public string? Emppos { get; set; }

    public string? Orderwbs { get; set; }

    public string? Glaccount { get; set; }

    /// <summary>
    /// 1: PIS, 2:other
    /// </summary>
    public string? Usertype { get; set; }

    public string? Hiredate { get; set; }
}
