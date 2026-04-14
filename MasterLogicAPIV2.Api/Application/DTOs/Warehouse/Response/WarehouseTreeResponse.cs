
namespace MasterLogicAPIV2.Application.DTOs.Response.Logistics
{
    // Respuesta con el arbol de almacenes por sede.
    public class WarehouseTreeResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public List<SubWarehouseTreeResponse> SubWarehouses { get; set; } = new();
    }
}




