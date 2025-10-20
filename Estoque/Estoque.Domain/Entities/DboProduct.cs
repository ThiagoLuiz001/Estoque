namespace Estoque.Domain.Entities
{
    public class DboProduct : DboBase
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CodeBar { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Allotment { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public string UnitMeasure { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public double ProfitMargin { get; set; }
        public int DistributorId { get; set; }

    }
}
