namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Resources;
using top.carservices.Domain.Entities;

public sealed record GetCarsMtCarcompQuery() : IRequest<IEnumerable<CarsMtCarcomp>>;

public sealed class GetCarsMtCarcompHandler(IApplicationDbContext context) : IRequestHandler<GetCarsMtCarcompQuery, IEnumerable<CarsMtCarcomp>>
{
    public async Task<IEnumerable<CarsMtCarcomp>> Handle(GetCarsMtCarcompQuery request, CancellationToken cancellationToken)
    {
        return await context.CarsMtCarcompContext.GetAllAsync(cancellationToken);
    }
}




public sealed class GetCarsMtCarcompQueryValidator : AbstractValidator<GetCarsMtCarcompQuery>
{
    public GetCarsMtCarcompQueryValidator()
    {

    }
}
