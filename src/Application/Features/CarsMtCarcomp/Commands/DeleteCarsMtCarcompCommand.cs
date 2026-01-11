namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Resources;
public sealed record DeleteCarsMtCarcompCommand(decimal Id) : IRequest<bool>;

public sealed class DeleteCarsMtCarcompHandler(IApplicationDbContext context) : IRequestHandler<DeleteCarsMtCarcompCommand, bool>
{
    public async Task<bool> Handle(DeleteCarsMtCarcompCommand request, CancellationToken cancellationToken)
    {
        return await context.CarsMtCarcompContext.DeleteAsync(request.Id, cancellationToken);
    }
}




public sealed class DeleteCarsMtCarcompCommandValidator : AbstractValidator<DeleteCarsMtCarcompCommand>
{
    public DeleteCarsMtCarcompCommandValidator()
    {
        RuleFor(x => x.Id)
           .LessThan(1)
           .WithMessage(ValidationTemplate.TemplateRequired);
    }
}
