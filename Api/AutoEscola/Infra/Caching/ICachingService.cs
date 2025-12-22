namespace AutoEscola.Infra.Caching
{
    public interface ICachingService
    {
        Task<string> GetAsync(string key);
        Task SetAsync(string key, string value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null);
        Task RemoveAsync(string key);
        Task UpdateAsync(string key, string value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null);
    }
}
