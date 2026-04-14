using MasterLogicAPIV2.Domain.Common;

namespace MasterLogicAPIV2.Domain.Configuration.Entities
{
    // Entidad de parametro configurable.
    public class Parameter : AuditableEntity
    {
        public int Id { get; set; }
        public int ParameterGroupId { get; set; }
        public ParameterGroup? ParameterGroup { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Value1 { get; set; } = string.Empty;
        public string Value2 { get; set; } = string.Empty;
        public string Value3 { get; set; } = string.Empty;
    }
}


