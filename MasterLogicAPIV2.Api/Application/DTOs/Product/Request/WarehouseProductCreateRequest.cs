using System.ComponentModel.DataAnnotations;

namespace MasterLogicAPIV2.Application.DTOs.Request.Products
{
    // Solicitud para asignar un producto a un subalmacen.
    public class WarehouseProductCreateRequest
    {
        [Required]
        public int SubWarehouseId { get; set; }

        [Required]
        public string ProductSapCode { get; set; } = string.Empty;

        public string? User { get; set; }
    }
}




