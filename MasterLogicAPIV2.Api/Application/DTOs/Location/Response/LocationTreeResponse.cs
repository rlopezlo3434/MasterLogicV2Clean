
namespace MasterLogicAPIV2.Application.DTOs.Response.Logistics
{
    // Respuesta con la ubicacion dentro de un subalmacen.
    public class LocationTreeResponse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int SubWarehouseId { get; set; }

        public bool IsActive { get; set; }
    }
}




