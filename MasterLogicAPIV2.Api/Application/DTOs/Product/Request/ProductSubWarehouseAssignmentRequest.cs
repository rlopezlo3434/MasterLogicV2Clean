using System.ComponentModel.DataAnnotations;

namespace MasterLogicAPIV2.Application.DTOs.Request.Products
{
    // Solicitud para guardar subalmacenes seleccionados por producto.
    public class ProductSubWarehouseAssignmentRequest
    {
        [Required]
        public string ProductSapCode { get; set; } = string.Empty;

        public List<int> SubWarehouseIds { get; set; } = new();
    }
}




