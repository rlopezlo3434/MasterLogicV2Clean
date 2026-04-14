namespace MasterLogicAPIV2.Domain.Logistics.Entities
{
    // Entidad de almacen.
    public class Warehouse
    {
        public int Id { get; set; }
        public string SiteCode { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}


