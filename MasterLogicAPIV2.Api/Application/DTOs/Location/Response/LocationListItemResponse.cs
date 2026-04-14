
namespace MasterLogicAPIV2.Application.DTOs.Response.Logistics
{
    // Respuesta para listar ubicaciones con datos del subalmacen.
    public class LocationListItemResponse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int SubWarehouseId { get; set; }

        public string SubWarehouseName { get; set; } = string.Empty;

        public string SubWarehouseCode { get; set; } = string.Empty;
    }
}




