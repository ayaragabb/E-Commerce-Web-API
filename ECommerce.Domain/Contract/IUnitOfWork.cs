using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contract
{
    public interface IUnitOfWork
    {
        public Task<int> SaveChangesAsync();

        public IGenaricRepository<TEntity , TKey> GetRepository<TEntity,TKey> () where TEntity : BaseEntity<TKey> ;
    }
}
