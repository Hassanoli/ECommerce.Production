    using E.Commerce.Domain.Contracts;
    using E.Commerce.Domain.Entities;
    using E.Commerce.Persistence.Data.DbContexts;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace E.Commerce.Persistence.Repositories
    {
        public class GenericRepository<Tentity, TKey> : IGenericRepository<Tentity, TKey> where Tentity : BaseEntity<TKey>
        {
            private readonly StoreDbContext _dbContext;

            public GenericRepository(StoreDbContext dbContext)
            {
                _dbContext = dbContext;
            }
            public async Task AddAsync(Tentity entity) => await _dbContext.Set<Tentity>().AddAsync(entity);
            public async Task<IEnumerable<Tentity>> GetAllAsync() =>await _dbContext.Set<Tentity>().ToListAsync();
            public async Task<Tentity?> GetByIdAsync(TKey id) => await _dbContext.Set<Tentity>().FindAsync(id);
            public void Remove(Tentity entity) => _dbContext.Set<Tentity>().Remove(entity);
            public void Update(Tentity entity) => _dbContext.Set<Tentity>().Update(entity);

        }
    }
