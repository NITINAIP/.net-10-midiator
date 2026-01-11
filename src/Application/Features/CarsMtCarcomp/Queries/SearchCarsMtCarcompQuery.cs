namespace top.carservices.Application.Features.CarsMtCarfrom;

using FluentValidation;
using MediatR;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Requests;
using top.carservices.Application.Common.Resources;
using top.carservices.Application.Common.Response;
public sealed record SearchCarsMtCarcompQuery(string Name, string ShortName, string CarsFrom, string Coordinator, string Email, decimal OrderBy, string TelNo) : IRequest<SearchResult<SearchCarsMtCarcompResponse>>;
public sealed class SearchCarsMtCarcompResponse : ITotalSearch
{
    public int Total { get; set; } = 0;
    public string Name { get; set; } = "";
    public string ShortName { get; set; } = "";
    public string CarsFrom { get; set; } = "";
    public string Email { get; set; } = "";
    public string OrderBy { get; set; } = "";
    public string TelNo { get; set; } = "";
}

public sealed class SearchCarsMtCarcompHandler(IApplicationDbContext context) : IRequestHandler<SearchCarsMtCarcompQuery, SearchResult<SearchCarsMtCarcompResponse>>
{
    public async Task<SearchResult<SearchCarsMtCarcompResponse>> Handle(SearchCarsMtCarcompQuery request, CancellationToken cancellationToken)
    {

        var (data, total) = await context.CarsMtCarcompContext.SearchAsync(request, cancellationToken);
        return new() { Data = data, Total = total };
    }
}

public sealed class SearchCarsMtCarcompQueryValidator : AbstractValidator<SearchCarsMtCarcompQuery>
{


    public SearchCarsMtCarcompQueryValidator()
    {

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationTemplate.TemplateRequired)
            .MaximumLength(Length.Max255).WithMessage(ValidationTemplate.TemplateMaxLength);
    }
}
