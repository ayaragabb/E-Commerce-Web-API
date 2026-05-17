using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;

        private readonly Dictionary<Type, object> _repository = [];
        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IGenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var entity = typeof(TEntity);

            if(_repository.TryGetValue(entity,out var value))
            {
                return (IGenaricRepository<TEntity,TKey>) value;
            }

            var newRepo = new GenericRepository<TEntity, TKey>(_dbContext);

            _repository.Add(entity, newRepo);

            return newRepo;
        }

        public async Task<int> SaveChangesAsync()
        {
         return  await _dbContext.SaveChangesAsync();
        }
    }
}
