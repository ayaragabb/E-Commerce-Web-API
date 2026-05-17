using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contract
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity:BaseEntity<TKey>
    {
      public Task<IEnumerable<TEntity>> GetAllAsync();

        public Task<IEnumerable<TEntity>> GetAllAsync (ISpecifiction<TEntity,TKey> specifiction);

      public Task<TEntity?> GetByIdAsync(TKey id);

        public Task<TEntity?> GetByIdAsync(ISpecifiction<TEntity, TKey> specifiction);

      public Task Add(TEntity entity); // not heave operator

      public void Update(TEntity entity);// not heave operator

      public void Delete(TEntity entity);// not heave operator

        public Task<int> CountDataAsync(ISpecifiction<TEntity,TKey> specifiction);
    }
}
