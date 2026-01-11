namespace top.carservices.Application.Common.Context;

public interface IBaseContext<T, K, S>
{
    Task<K> CreateAsync(T Value, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(K Id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(S[] Data, int Total)> SearchAsync(object P,CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(T Value, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(K id, CancellationToken cancellationToken = default);
}
