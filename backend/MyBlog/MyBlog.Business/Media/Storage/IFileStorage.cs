namespace MyBlog.Business.Media.Storage
{
    public interface IFileStorage
    {
        Task SaveAsync(
            string storageKey,
            Stream content,
            CancellationToken cancellationToken = default);
        Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(string storageKey, CancellationToken cancellationToken = default);

        Task<List<string>> GetStorageKeysAsync(CancellationToken cancellationToken = default); 
    }
}