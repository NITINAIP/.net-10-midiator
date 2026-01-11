using top.carservices.Application.Common.Response;
using top.carservices.Application.Features.CarsMtCarfrom;
using top.carservices.Domain.Entities;

namespace top.carservices.Application.Common.Context;

public interface ICarsMtCarcompContext : IBaseContext<CarsMtCarcomp, decimal, SearchCarsMtCarcompResponse>
{

}
