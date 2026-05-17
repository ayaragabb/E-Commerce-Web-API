using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Add(TEntity entity)
        {
          await _dbContext.Set<TEntity>().AddAsync(entity);
        }

        public async Task<int> CountDataAsync(ISpecifiction<TEntity, TKey> specifiction)
        {
            return await SpecifictionEvaluator.CreateQuary (_dbContext.Set<TEntity>(), specifiction)
                 .CountAsync();
        }

        public void Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
         return await  _dbContext.Set<TEntity>().ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifiction<TEntity, TKey> specifiction)
        {
            #region bad way i need to sperite this logic in class specifictionEvaluator
            //IQueryable<TEntity> quary = _dbContext.Set<TEntity>();// quary = بكون اول جزء في query

            //if (specifiction is not null) // بتاكد هل فيه اي specifiction or not
            //{
            //    if(specifiction.IncludeExpressions is not null && specifiction.IncludeExpressions.Any()) // بتاكد هل property inside specifiction is null or empty
            //    {
            //        foreach (var includeEX in specifiction.IncludeExpressions)// foreach on IncludeExpressions to get on include at one time
            //        {
            //            quary=quary.Include(includeEX);// add frist include in IncludeExpressions to quary ,repet this operation untill IncludeExpressions become empty
            //        }
            //    } 
            #endregion
        
            var query = SpecifictionEvaluator.CreateQuary(_dbContext.Set<TEntity>(), specifiction);

                return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)
        {
         return  await  _dbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecifiction<TEntity, TKey> specifiction)
        {
            var quary = SpecifictionEvaluator.CreateQuary(_dbContext.Set<TEntity>(), specifiction);

            return await quary.FirstOrDefaultAsync();
        }

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
        }
    }
}
