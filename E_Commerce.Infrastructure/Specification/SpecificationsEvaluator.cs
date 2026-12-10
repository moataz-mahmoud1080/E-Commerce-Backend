using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Commen;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specification
{
    internal static class SpecificationsEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
        IQueryable<TEntity> inputQuery,
        ISpecification<TEntity, TKey> spec)
        where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            if (spec.Criteria is not null)
               query = query.Where(spec.Criteria);
            


            if (spec.IncludeExpressions.Any())
            {
                query = spec.IncludeExpressions.Aggregate(query,
                    (current, nextExp) => current.Include(nextExp));
            }



            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);
            else if (spec.OrderByDescending is not null)
                query = query.OrderByDescending(spec.OrderByDescending);


            if(spec.IsPagingted)
                query= query.Skip(spec.Skip).Take(spec.Take);


            return query;
        }
    }
}
