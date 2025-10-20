using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Domain.Entities
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CodeBar { get; set; } = string.Empty ;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        //Porcentagem de revenda
        public double ProfitMargin { get; set; }
        //Contem o Lote e quantidade nesse lote
        public Dictionary<string,double> Allotment { get; set; } = new();
        //Unidade de medida
        public string UnitMeasure { get; set; } = string.Empty;

    }
}
