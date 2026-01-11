namespace top.carservices.Application.Common.Requests;
public interface IQueryById<K, T>
{
    K Id { get; set; }
}