using System.Collections.Concurrent;
using AidAmena.DAL.Database;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.DAL.Repo.Implemention
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AidAmenaDbContext _context;
        private readonly ConcurrentDictionary<Type, object> _repositories = new();

        public UnitOfWork(AidAmenaDbContext context)
        {
            _context = context;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            return (IRepository<T>)_repositories.GetOrAdd(
                typeof(T),
                _ => new Repository<T>(_context));
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);

        public int SaveChanges() => _context.SaveChanges();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
