using MediatR;
using Microsoft.AspNetCore.Mvc;
using top.carservices.Application.Features.CarsMtCarfrom;
using top.carservices.Domain.Entities;

namespace top.carservices.API.Controllers;

[ApiController]
[Route("api/maintain-car-form")]
public sealed class MaintainCarFormController(ISender sender) : BaseController<CreateCarsMtCarcompCommand, UpdateCarsMtCarcompCommand, DeleteCarsMtCarcompCommand, GetCarsMtCarcompQuery, FindCarsMtCarcompQuery, SearchCarsMtCarcompQuery, decimal, CarsMtCarcomp, SearchCarsMtCarcompResponse>(sender)
{

}
