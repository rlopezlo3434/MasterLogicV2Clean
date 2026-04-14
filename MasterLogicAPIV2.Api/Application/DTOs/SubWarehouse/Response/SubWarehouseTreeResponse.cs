
namespace MasterLogicAPIV2.Application.DTOs.Response.Logistics
{
    // Respuesta con el detalle de subalmacen y sus ubicaciones.
    public class SubWarehouseTreeResponse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal? Area { get; set; }

        public int? Capacity { get; set; }

        public string TypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<LocationTreeResponse> Locations { get; set; } = new();
    }
}




