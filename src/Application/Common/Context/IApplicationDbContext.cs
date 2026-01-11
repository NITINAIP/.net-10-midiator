namespace top.carservices.Application.Common.Context;

public interface IApplicationDbContext
{
    ICarsMtCarcompContext CarsMtCarcompContext { get; }
}