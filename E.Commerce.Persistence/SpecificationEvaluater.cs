using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Persistence
{
    public class SpecificationEvaluater
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
            IQueryable<TEntity> EntryPoint,
            ISpecifications<TEntity, TKey> specifications)
            where TEntity : BaseEntity<TKey>
        {
            // safety check
            var Query = EntryPoint ?? throw new ArgumentNullException(nameof(EntryPoint));

            if (specifications is not null)
            {
                // apply criteria
                if (specifications.Criteria is not  null)
                {
                    Query = Query.Where(specifications.Criteria);
                }
                if (specifications.IncludeExpression != null && specifications.IncludeExpression.Any())
                {
                    Query = specifications.IncludeExpression.Aggregate(Query,
                        (current, includeExp) => current.Include(includeExp)
                    );
                }
                if(specifications.OrderBy is not null)
                {
                    Query = Query.OrderBy(specifications.OrderBy);
                }
                if (specifications.OrderByDescending is not null)
                {
                    Query = Query.OrderByDescending(specifications.OrderByDescending);
                }
                if(specifications.IsPaginated)
                {
                  Query = Query.Skip(specifications.Skip).Take(specifications.Take);
                }
            }
            return Query;
        }
    }
}
