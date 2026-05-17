using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contract
{
    public interface IDataIntializer
    {
        Task DataSeedingAsync();
    }
}
