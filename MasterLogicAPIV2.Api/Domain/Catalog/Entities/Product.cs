namespace MasterLogicAPIV2.Domain.Catalog.Entities
{
    // Entidad de producto.
    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string LegacyCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsUnipar { get; set; }
        public decimal ProductWeight { get; set; }
        public decimal SaleWeight { get; set; }
        public decimal CubicMeters { get; set; }
        public string Ean { get; set; } = string.Empty;
        public string ObsStatus { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}


