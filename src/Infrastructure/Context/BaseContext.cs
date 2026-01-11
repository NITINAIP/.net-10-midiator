using Dapper;
using top.carservices.Application.Abstractions.Data;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Requests;


public abstract class BaseContext<T, K, S> : IBaseContext<T, K, S>
where S : ITotalSearch
{
    protected abstract string sqlInsert { get; }
    protected abstract string sqlUpdate { get; }
    protected abstract string sqlDelete { get; }
    protected abstract string sqlSelect { get; }
    protected abstract string sqlSearch { get; }
    protected readonly IDbConnectionFactory _connectionFactory;
    public BaseContext(IDbConnectionFactory dbConnectionFactory)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        _connectionFactory = dbConnectionFactory;
    }

    public virtual async Task<K> CreateAsync(T Value, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.ExecuteScalarAsync<K>(new CommandDefinition(sqlInsert, Value, cancellationToken: cancellationToken));
        return result!;
    }

    public virtual async Task<bool> DeleteAsync(K id, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.ExecuteAsync(new CommandDefinition(sqlDelete, new { Id = id }, cancellationToken: cancellationToken));
        return result > 0;
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {

        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.QueryAsync<T>(new CommandDefinition(sqlSelect, cancellationToken: cancellationToken));
        return result;
    }

    public virtual async Task<T?> GetByIdAsync(K Id, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.QueryAsync<T>(new CommandDefinition(sqlSelect, cancellationToken: cancellationToken));
        return result.FirstOrDefault();

    }

    public virtual async Task<bool> UpdateAsync(T Value, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.ExecuteAsync(new CommandDefinition(sqlUpdate, Value, cancellationToken: cancellationToken));
        return result > 0;
    }

    public virtual async Task<(S[] Data, int Total)> SearchAsync(object P, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var result = await conn.QueryAsync<S>(new CommandDefinition(sqlSearch, P, cancellationToken: cancellationToken));
        var Total = result.FirstOrDefault()?.Total ?? 0;
        return (result.ToArray(), Total);
    }
}