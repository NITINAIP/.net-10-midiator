namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Resources;
using top.carservices.Domain.Entities;

public sealed record UpdateCarsMtCarcompCommand(decimal Id, string Name, string ShortName, string CarsFrom, string Coordinator, string Email, decimal OrderBy, string TelNo) : IRequest<bool>;

public sealed class UpdateCarsMtCarcompCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateCarsMtCarcompCommand, bool>
{
    public async Task<bool> Handle(UpdateCarsMtCarcompCommand request, CancellationToken cancellationToken)
    {
        CarsMtCarcomp car = new()
        {
            Id = request.Id,
            Name = request.Name,
            ShortName = request.ShortName,
            CarsFrom = request.CarsFrom,
            Coordinator = request.Coordinator,
            Email = request.Email,
            OrderBy = request.OrderBy,
            TelNo = request.TelNo
        };
        return await context.CarsMtCarcompContext.UpdateAsync(car, cancellationToken);
    }
}




public sealed class UpdateCarsMtCarcompCommandValidator : AbstractValidator<UpdateCarsMtCarcompCommand>
{
    public UpdateCarsMtCarcompCommandValidator()
    {
        RuleFor(x => x.Id)
           .LessThan(1)
           .WithMessage(ValidationTemplate.TemplateRequired);
    }
}
