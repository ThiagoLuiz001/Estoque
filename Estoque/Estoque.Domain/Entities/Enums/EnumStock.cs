using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Domain.Entities.Enums
{
    public enum EnumStock : int
    {
        Unknown = 0,
        Empty = 1,
        Full =2,
        Dicontinued = 3,
        Lack_in_the_market = 4
    }
}
