using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity,Tkey> where TEntity : BaseEntity<Tkey>
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity,Tkey> spec, CancellationToken ct = default);

        Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> spec, CancellationToken ct = default);

        void Add(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);

        Task<int> CountAsync(ISpecification<TEntity, Tkey> spec,CancellationToken ct= default);

    }
}
