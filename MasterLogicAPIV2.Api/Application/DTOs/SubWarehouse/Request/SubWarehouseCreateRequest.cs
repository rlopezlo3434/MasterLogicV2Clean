using System.ComponentModel.DataAnnotations;
using MasterLogicAPIV2.Domain.Enums;

namespace MasterLogicAPIV2.Application.DTOs.Request.Logistics
{
    // Solicitud para crear un subalmacen dentro de un almacen.
    public class SubWarehouseCreateRequest
    {
        [Required]
        public string WarehouseCode { get; set; } = string.Empty;

        [Required]
        public SubWarehouseType Type { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public decimal? Area { get; set; }

        public int? Capacity { get; set; }

        public string? User { get; set; }
    }
}




