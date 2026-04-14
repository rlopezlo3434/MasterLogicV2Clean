using System.ComponentModel.DataAnnotations;

namespace MasterLogicAPIV2.Application.DTOs.Request.Logistics
{
    // Solicitud para crear una ubicacion dentro de un subalmacen.
    public class LocationCreateRequest
    {
        [Required]
        public int SubWarehouseId { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public string? User { get; set; }
    }
}




