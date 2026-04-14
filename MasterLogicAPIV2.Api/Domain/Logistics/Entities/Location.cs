using MasterLogicAPIV2.Domain.Common;

namespace MasterLogicAPIV2.Domain.Logistics.Entities
{
    // Entidad de ubicacion.
    public class Location : AuditableEntity
    {
        public int Id { get; set; }
        public int SubWarehouseId { get; set; }
        public SubWarehouse? SubWarehouse { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}


