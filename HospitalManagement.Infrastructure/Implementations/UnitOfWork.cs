using HospitalManagement.Application.Interfaces;
using HospitalManagement.Infrastructure.HospitalDb;
using System.Collections;

namespace HospitalManagement.Infrastructure.Implementations
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly HospitalDbContext _context;
        private Hashtable? _repositories;


        public UnitOfWork(HospitalDbContext context)
        {
            _context = context;
            
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if(_repositories is null) 
                _repositories = new Hashtable();

            var type = typeof(TEntity);

            if(!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);

                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(type), _context);
                _repositories.Add(type, repositoryInstance);
            }
            return (IGenericRepository<TEntity>)_repositories[type]!;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
