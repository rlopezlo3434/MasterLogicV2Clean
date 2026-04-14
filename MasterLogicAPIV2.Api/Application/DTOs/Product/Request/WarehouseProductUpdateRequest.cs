
namespace MasterLogicAPIV2.Application.DTOs.Request.Products
{
    // Solicitud para actualizar la asignacion de un producto en subalmacen.
    public class WarehouseProductUpdateRequest
    {
        public int Id { get; set; }

        public bool IsActive { get; set; }

        public string? User { get; set; }
    }
}




