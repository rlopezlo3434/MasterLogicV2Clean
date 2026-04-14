using MasterLogicAPIV2.Domain.Common;
using MasterLogicAPIV2.Domain.Logistics.Entities;

namespace MasterLogicAPIV2.Domain.Catalog.Entities
{
    // Entidad de asignacion producto-subalmacen.
    public class WarehouseProduct : AuditableEntity
    {
        public int Id { get; set; }
        public int SubWarehouseId { get; set; }
        public SubWarehouse? SubWarehouse { get; set; }
        public string ProductSapCode { get; set; } = string.Empty;
    }
}


