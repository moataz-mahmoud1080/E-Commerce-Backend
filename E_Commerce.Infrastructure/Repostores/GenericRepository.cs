using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repostores
{
    internal class GenericRepository<TEntity, Tkey>(StorDbContext dbContext) : IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {        
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await dbContext.Set<TEntity>().ToListAsync(ct);
        public async Task<int> CountAsync(ISpecification<TEntity, Tkey> spec, CancellationToken ct = default)
        {
            var query = SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.CountAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken ct = default)
         => await dbContext.Set<TEntity>().FindAsync(id , ct);
        public void Add(TEntity entity)
            => dbContext.Set<TEntity>().Add(entity);
        public void Update(TEntity entity)
            => dbContext.Set<TEntity>().Update(entity);
        public void Remove(TEntity entity)
            => dbContext.Set<TEntity>().Remove(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity, Tkey> spec, CancellationToken ct = default)
        {
            var query = SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(),spec);
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> spec, CancellationToken ct = default)
        {
            var query = SpecificationsEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.FirstOrDefaultAsync(ct);
        }
    }
}
