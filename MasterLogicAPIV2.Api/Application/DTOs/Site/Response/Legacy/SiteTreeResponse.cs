using MasterLogicAPIV2.Application.DTOs.Response.Logistics;

namespace MasterLogicAPIV2.Application.DTOs.Logistics
{
    // DTO legacy de compatibilidad para estructura de sedes.
    public class SiteTreeResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public List<WarehouseTreeResponse> Warehouses { get; set; } = new();
    }
}

