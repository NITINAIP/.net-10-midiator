namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Requests;
using top.carservices.Application.Common.Resources;
using top.carservices.Domain.Entities;

public sealed record FindCarsMtCarcompQuery : IRequest<CarsMtCarcomp?>, IQueryById<decimal, CarsMtCarcomp>
{
    public decimal Id { get; set; }
}

public sealed class FindCarsMtCarcompHandler(IApplicationDbContext context) : IRequestHandler<FindCarsMtCarcompQuery, CarsMtCarcomp?>
{
    public async Task<CarsMtCarcomp?> Handle(FindCarsMtCarcompQuery request, CancellationToken cancellationToken)
    {
        return await context.CarsMtCarcompContext.GetByIdAsync(request.Id, cancellationToken);
    }
}




public sealed class FindCarsMtCarcompQueryValidator : AbstractValidator<FindCarsMtCarcompQuery>
{
    public FindCarsMtCarcompQueryValidator()
    {
        RuleFor(x => x.Id)
           .LessThan(1)
           .WithMessage(ValidationTemplate.TemplateRequired);
    }
}
