using top.carservices.Application.Abstractions.Data;
using top.carservices.Application.Common.Context;

namespace top.carservices.Infrastructure.Context;

public sealed class ApplicationDbContext(IDbConnectionFactory connectionFactory) : IApplicationDbContext
{


    public ICarsMtCarcompContext CarsMtCarcompContext => new CarsMtCarcompContext(connectionFactory);

}
