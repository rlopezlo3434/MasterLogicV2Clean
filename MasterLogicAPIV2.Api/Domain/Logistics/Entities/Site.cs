namespace MasterLogicAPIV2.Domain.Logistics.Entities
{
    // Entidad de sede (ubicacion principal).
    public class Site
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}


