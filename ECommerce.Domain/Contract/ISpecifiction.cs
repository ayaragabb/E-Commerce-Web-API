using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contract
{
    public interface ISpecifiction<TEntity,TKey> where TEntity : BaseEntity<TKey> 
    {
        ICollection<Expression<Func<TEntity,object>>> IncludeExpressions { get; } // includes join

        Expression<Func<TEntity,bool>> Critary { get; } // where

        Expression<Func<TEntity,object>> OrderBy { get; } // sort or order by

        Expression<Func<TEntity,object>> OrderByDescending { get; } // sort or order by

        int Take {  get; } // IsPagination

        int Skip { get; } // IsPagination

        bool IsPagination { get; } // IsPagination
    }
}
