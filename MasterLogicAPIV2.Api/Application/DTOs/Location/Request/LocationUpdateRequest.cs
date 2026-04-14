
namespace MasterLogicAPIV2.Application.DTOs.Request.Logistics
{
    // Solicitud para actualizar una ubicacion existente.
    public class LocationUpdateRequest
    {
        public int? SubWarehouseId { get; set; }

        public string? Code { get; set; }

        public string? Name { get; set; }

        public bool? IsActive { get; set; }

        public string? User { get; set; }
    }
}




