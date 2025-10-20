using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Domain.Entities
{
    public class DboBase
    {
        public int Id { get; set; }
        public DateTime Create_at { get; set; }
        public DateTime Update_at { get; set; }
        public bool Active { get; set; }
    }
}
