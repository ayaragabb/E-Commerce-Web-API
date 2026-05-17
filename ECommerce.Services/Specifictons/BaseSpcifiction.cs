using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifictons
{
    public abstract class BaseSpcifiction<TEntity, TKey> : ISpecifiction<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        protected BaseSpcifiction(Expression<Func<TEntity,bool>> critary) 
        {
            Critary = critary;
        }
        #region Includes
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        protected void AddInclude(Expression<Func<TEntity, object>> includeEx)// not need set here because an collection have (LNQ) add
        {
            IncludeExpressions.Add(includeEx);
        }
        #endregion

        #region Filtertion
        public Expression<Func<TEntity, bool>> Critary { get; }
        #endregion

        #region sorting

        public Expression<Func<TEntity, object>> OrderBy { private set; get; }

        public Expression<Func<TEntity, object>> OrderByDescending { private set; get; }// put prived set here beacuse any one can not use set


        protected void AddOrderBy(Expression<Func<TEntity, object>> orderEx)
        {
            OrderBy = orderEx;
        }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDesEx)
        {
            OrderByDescending = orderByDesEx;
        }

        #endregion

        #region Pagination
        public int Take { private set; get; }

        public int Skip { private set; get; }

        public bool IsPagination { private set; get; }

        protected void ApplyPagaintion (int pageSize , int pageIndex)
        {
            IsPagination = true; 

            Skip =(pageIndex - 1)*pageSize;

            Take = pageSize;
        }
        //skip = (pageIndex-1)*pageSize
        //take = pageSize
        #endregion

        // and (set) here beacuse single property does not have (LNQ) add




    }
}
