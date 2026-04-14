namespace MasterLogicAPIV2.Shared.Constants
{
    public static class CacheKeys
    {
        public const string SiteStructureList = "sites:structure";
        public const string SitesList = "sites:list";
        public const string WarehousesList = "warehouses:list";
        public const string SubWarehousesList = "subwarehouses:list";
        public const string LocationsList = "locations:list";
        public const string ProductsList = "products:list";
        public const string ParameterGroupsList = "parameter-groups:list";
        public const string ParametersList = "parameters:list";

        public static string SiteById(int id) => $"sites:by-id:{id}";
        public static string WarehouseById(int id) => $"warehouses:by-id:{id}";
        public static string SubWarehouseById(int id) => $"subwarehouses:by-id:{id}";
        public static string LocationById(int id) => $"locations:by-id:{id}";
        public static string ParameterGroupById(int id) => $"parameter-groups:by-id:{id}";
        public static string ParameterById(int id) => $"parameters:by-id:{id}";
        public static string ParametersByGroupId(int parameterGroupId) => $"parameters:by-group:{parameterGroupId}";
        public static string WarehouseProductsBySubWarehouse(int subWarehouseId) =>
            $"warehouse-products:by-subwarehouse:{subWarehouseId}";
    }
}


