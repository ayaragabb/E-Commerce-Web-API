using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence
{
    public static class SpecifictionEvaluator
    {
        public static IQueryable<TEntity> CreateQuary<TEntity,Tkey>(IQueryable<TEntity> entryPoint , ISpecifiction<TEntity,Tkey> specifiction) where TEntity : BaseEntity<Tkey>
        {
            var query = entryPoint;//_dbContex.products

            if(specifiction is not null)
            {
                if(specifiction.Critary is not null)
                {
                    query = query.Where(specifiction.Critary);
                }

                if(specifiction.IncludeExpressions is not null && specifiction.IncludeExpressions.Any())
                {
                                                                   // startPint//QueryNow//Include to add
                    query = specifiction.IncludeExpressions.Aggregate(query, (currentQuery, includeEX)=>
                               currentQuery.Include(includeEX)//Aggregate work as foreach
                    );
                                 
                }

                if (specifiction.OrderBy is not null)
                {
                    query = query.OrderBy(specifiction.OrderBy);
                }

                if(specifiction.OrderByDescending is not null)
                {
                    query = query.OrderByDescending(specifiction.OrderByDescending);
                }

                if(specifiction.IsPagination==true)
                {
                    query = query.Skip(specifiction.Skip).Take(specifiction.Take);
                }
            }
            return query;
        } 
    }
}
