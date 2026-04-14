
namespace MasterLogicAPIV2.Application.DTOs.Response.Logistics
{
    // Respuesta con la estructura de sedes, almacenes y subalmacenes.
    public class SiteTreeResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public List<WarehouseTreeResponse> Warehouses { get; set; } = new();
    }
}




