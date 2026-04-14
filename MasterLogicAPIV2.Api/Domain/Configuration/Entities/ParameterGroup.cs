using MasterLogicAPIV2.Domain.Common;

namespace MasterLogicAPIV2.Domain.Configuration.Entities
{
    // Entidad de agrupador de parametros.
    public class ParameterGroup : AuditableEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}


