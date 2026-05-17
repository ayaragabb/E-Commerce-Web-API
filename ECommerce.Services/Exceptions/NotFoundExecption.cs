using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Exceptions
{
    public abstract class NotFoundExecption(string massege) : Exception(massege)
    {

    }

    public sealed class ProductNotFoundException(int id) : NotFoundExecption($"Product with {id} is not found"){}

    public sealed class BasketNotFoundException(string id):NotFoundExecption($"Basket with {id} is not found") { }
}
