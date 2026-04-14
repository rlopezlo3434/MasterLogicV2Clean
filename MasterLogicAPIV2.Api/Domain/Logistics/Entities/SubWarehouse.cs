using MasterLogicAPIV2.Domain.Common;
using MasterLogicAPIV2.Domain.Enums;

namespace MasterLogicAPIV2.Domain.Logistics.Entities
{
    // Entidad de subalmacen.
    public class SubWarehouse : AuditableEntity
    {
        public int Id { get; set; }
        public string WarehouseCode { get; set; } = string.Empty;
        public SubWarehouseType Type { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal? Area { get; set; }
        public int? Capacity { get; set; }

        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}


