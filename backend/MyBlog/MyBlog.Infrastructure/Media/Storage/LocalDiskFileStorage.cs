using MyBlog.Business.Media.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Infrastructure.Media.Storage
{
    public class LocalDiskFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public LocalDiskFileStorage(string rootPath)
        {
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                throw new ArgumentException("Medya kök klasörü boş olamaz.",nameof(rootPath));

            }
            _rootPath = Path.GetFullPath(rootPath);
            Directory.CreateDirectory(_rootPath);
        }

        private string ResolvePath(string storageKey)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
            {
                throw new ArgumentException("Depolama Anahtarı Boş Olamaz.",nameof(storageKey));
            }
            if (Path.IsPathRooted(storageKey))
            {
                throw new ArgumentException("Depolama anahtarı mutlak yol olamaz.", nameof(storageKey));
            }

            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, storageKey));
            var rootPrefix = Path.TrimEndingDirectorySeparator(_rootPath) + Path.DirectorySeparatorChar;
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            if(!fullPath.StartsWith(rootPrefix, comparison))
            {
                throw new ArgumentException("Dosya Yolu medya kök klasörünün dışında olamaz.", nameof(storageKey));
            }
            return fullPath;
        }
        public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fullPath = ResolvePath(storageKey);
            File.Delete(fullPath);
            
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fullPath = ResolvePath(storageKey);
 
            var exists = File.Exists(fullPath);
            return Task.FromResult(exists);
                 
         
        }

        public async Task SaveAsync(string storageKey, Stream content, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);
            cancellationToken.ThrowIfCancellationRequested();

            var fullPath = ResolvePath(storageKey);
            var directory = Path.GetDirectoryName(fullPath);
            Directory.CreateDirectory(directory!);

            var fileStream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                true);

            try
            {
                await using (fileStream)
                {
                    await content.CopyToAsync(fileStream, cancellationToken);
                }
            }
            catch
            {
                File.Delete(fullPath);
                throw;
            }
        }

        public Task<List<string>> GetStorageKeysAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePaths = Directory.EnumerateFiles(_rootPath, "*", SearchOption.AllDirectories);
            var storageKeys = new List<string>();

            foreach (var filePath in filePaths)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var storageKey = Path.GetRelativePath(_rootPath, filePath);
                storageKey = storageKey.Replace(Path.DirectorySeparatorChar ,('/'));
                storageKeys.Add(storageKey);
            }
            return Task.FromResult(storageKeys);
        }
    }
}
