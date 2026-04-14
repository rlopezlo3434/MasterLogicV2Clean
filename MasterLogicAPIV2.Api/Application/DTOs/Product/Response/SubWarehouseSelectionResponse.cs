
namespace MasterLogicAPIV2.Application.DTOs.Response.Products
{
    // Respuesta para listar subalmacenes y su estado de seleccion.
    public class SubWarehouseSelectionResponse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }
}




