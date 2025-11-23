using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities;
using E.Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Persistence.Repositories
{
    public class GenericRepository<Tentity, TKey> : IGenericRepository<Tentity, TKey>
        where Tentity : BaseEntity<TKey>
    {

        #region Fields
        private readonly StoreDbContext _dbContext;
        #endregion


        #region Constructor
        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #endregion


        #region Add
        public async Task AddAsync(Tentity entity)
            => await _dbContext.Set<Tentity>().AddAsync(entity);

        public async Task<int> CountAsync(ISpecifications<Tentity, TKey> specifications)
        {
          return await SpecificationEvaluater.CreateQuery(_dbContext.Set<Tentity>() , specifications).CountAsync();
        }
        #endregion


        #region GetAll_WithCondition_And_Includes
        public async Task<IEnumerable<Tentity>> GetAllAsync(
            Expression<Func<Tentity, bool>>? condition = default,
            List<Expression<Func<Tentity, object>>>? Includes = default)
        {
            return await _dbContext.Set<Tentity>().ToListAsync();
        }
        #endregion


        #region GetAll_NoParameters
        public async Task<IEnumerable<Tentity>> GetAllAsync()
        {
            return await _dbContext.Set<Tentity>().ToListAsync();
        }
        #endregion


        #region GetAll_WithSpecifications
        public async Task<IEnumerable<Tentity>> GetAllAsync(ISpecifications<Tentity, TKey> specifications)
        {
         return await SpecificationEvaluater.CreateQuery(_dbContext.Set<Tentity>(), specifications).ToListAsync();

        }
        #endregion


        #region GetById
        public async Task<Tentity?> GetByIdAsync(TKey id) => await _dbContext.Set<Tentity>().FindAsync(id);

        public async Task<Tentity?> GetByIdAsync(ISpecifications<Tentity, TKey> specifications)
        {
         return await SpecificationEvaluater.CreateQuery(_dbContext.Set<Tentity>(), specifications).FirstOrDefaultAsync();
        }

        #endregion


        #region Remove
        public void Remove(Tentity entity) => _dbContext.Set<Tentity>().Remove(entity);

        #endregion


        #region Update
        public void Update(Tentity entity) => _dbContext.Set<Tentity>().Update(entity);
        #endregion


    }
}
