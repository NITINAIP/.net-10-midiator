namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;

using top.carservices.Domain.Entities;
public sealed record CreateCarsMtCarcompCommand(string Name, string ShortName, string CarsFrom, string Coordinator, string Email, decimal OrderBy, string TelNo) : IRequest<decimal>;

public sealed class CreateCarsMtCarcompCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateCarsMtCarcompCommand, decimal>
{
    public async Task<decimal> Handle(CreateCarsMtCarcompCommand request, CancellationToken cancellationToken)
    {
        var data = CarsMtCarcomp.Create(request.Name,request.ShortName,request.CarsFrom,request.Coordinator,request.Email,request.OrderBy,"",request.TelNo);
        var Id = await context.CarsMtCarcompContext.CreateAsync(data, cancellationToken);
        return Id;
    }
}




public sealed class CarsMtCarcompValidator : AbstractValidator<CreateCarsMtCarcompCommand>
{
    private const int MaxNameLength = 255;
    private const int MaxShortNameLength = 100;

    public CarsMtCarcompValidator()
    {

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(MaxNameLength).WithMessage($"Name must be at most {MaxNameLength} characters.");
        RuleFor(x => x.ShortName)
            .NotEmpty().WithMessage("ShortName is required.")
            .MaximumLength(MaxShortNameLength).WithMessage($"ShortName must be at most {MaxShortNameLength} characters.");
    }
}
