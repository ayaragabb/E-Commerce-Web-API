using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contract
{
    public interface ICachRepository
    {
        Task<String?> GetAsync(string cachKey);

        Task SetAsync(string cachKey , string cachValue , TimeSpan timeToLive);
    }
}
