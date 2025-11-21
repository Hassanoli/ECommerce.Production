using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Specifications
{
    public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Includes
        public ICollection<Expression<Func<TEntity, object>>>? IncludeExpression { get; } = [];
        protected void AddInclude(Expression<Func<TEntity, object>> IncludeExp)
        {
            IncludeExpression?.Add(IncludeExp);
        }
        #endregion

        #region Filtration
        public Expression<Func<TEntity, bool>> Criteria { get; }
        protected BaseSpecifications(Expression<Func<TEntity, bool>> CriteriaExpression)
        {
            Criteria = CriteriaExpression;
        }
        #endregion

        #region Sort
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }

        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExppression)
        {
            OrderBy = OrderByExppression;
        }
        protected void AddOrderByDescending(Expression<Func<TEntity, object>> OrderByDescendingExppression)
        {
            OrderByDescending = OrderByDescendingExppression;
        }
        #endregion

        #region Paginated
        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool IsPaginated { get; private set; }

        //total count = 40
        // page size = 10
        // 10 , 10 , 10
        // PageIndex = 3

        protected void ApplyPagination(int PageSize , int PageIndex)
        {
            IsPaginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;
        }

        #endregion







    }
}
