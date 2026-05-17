using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Abstraction
{
    public interface ICachService
    {
        Task<string?> GetAsync(string cachKey);

        Task setAsync (string cachKey, object value,TimeSpan timeToLive);
    }
}
