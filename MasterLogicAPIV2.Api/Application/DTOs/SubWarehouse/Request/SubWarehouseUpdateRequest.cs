using MasterLogicAPIV2.Domain.Enums;

namespace MasterLogicAPIV2.Application.DTOs.Request.Logistics
{
    // Solicitud para actualizar un subalmacen existente.
    public class SubWarehouseUpdateRequest
    {
        public string? WarehouseCode { get; set; }

        public SubWarehouseType? Type { get; set; }

        public string? Code { get; set; }

        public string? Name { get; set; }

        public decimal? Area { get; set; }

        public int? Capacity { get; set; }

        public bool? IsActive { get; set; }

        public string? User { get; set; }
    }
}




