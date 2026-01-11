namespace top.carservices.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using top.carservices.Application.Common.Requests;
using top.carservices.Application.Common.Response;
public abstract class BaseController<CreateCmd, UpdateCmd, DeleteCmd, QueryList, QuerySingle, SearchCmd, K, T, S> : ControllerBase
where K : struct
where S : class, new()
where CreateCmd : IRequest<K>
where UpdateCmd : IRequest<bool>
where DeleteCmd : IRequest<bool>
where QueryList : IRequest<IEnumerable<T>>, new()
where QuerySingle : IRequest<T?>, IQueryById<K, T>, new()
where SearchCmd : IRequest<SearchResult<S>>

{
    protected readonly ISender _sender;

    public BaseController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateCmd command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), id, id);
    }
    [HttpPost("search")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchAsync([FromBody] SearchCmd command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return Ok(Result<SearchResult<S>>.Success(result));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByIdAsync([FromRoute] K Id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new QuerySingle { Id = Id }, cancellationToken);
        return Ok(Result<T>.Success(result!));
    }

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new QueryList();
        var result = await _sender.Send(query, cancellationToken);
        return Ok(Result<IEnumerable<T>>.Success(result));
    }

    [HttpPut]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateCmd command, CancellationToken cancellationToken)
    {
        await _sender.Send(command, cancellationToken);
        return Ok(Result.Success("Updated Successfully"));
    }

    [HttpDelete]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteAsync([FromBody] DeleteCmd command, CancellationToken cancellationToken)
    {
        await _sender.Send(command, cancellationToken);
        return Ok(Result.Success("Deleted Successfully"));
    }
}