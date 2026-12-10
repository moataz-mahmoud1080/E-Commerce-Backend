using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;

namespace E_Commerce.Infrastructure.Repostores
{
    internal class UnitOfWork(StorDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repositories = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var typeName=typeof(TEntity).Name;

            if(repositories.TryGetValue(typeName , out object ? value))
                  return (IGenericRepository<TEntity, Tkey>)value;

            var repo = new GenericRepository<TEntity, Tkey>(dbContext);
            repositories[typeName] = repo;
            return repo;

        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => dbContext.SaveChangesAsync(ct);
    }
}
