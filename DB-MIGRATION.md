# Database Migration Map (Spanish -> English)

## Goal
Move data from the Spanish schema database (old) to the English schema database (new).

## Assumptions
- Source DB: Fenix (Spanish schema)
- Target DB: MasterLogicDB (English schema)
- Source DB uses Spanish table and column names.
- Target DB uses English table and column names as defined in the new DbContext.

## Table Mapping
| Spanish Table | English Table |
| --- | --- |
| Sede | Sites |
| Almacen | Warehouses |
| SubAlmacen | SubWarehouses |
| Ubicacion | Locations |
| Producto | Products |
| ProductosAlmacen | WarehouseProducts |
| AgrupadorParametros | ParameterGroups |
| Parametros | Parameters |

## Column Mapping (Key Fields)
- Sede: Id, Codigo -> Code, Name -> Name
- Almacen: Id, CodigoSede -> SiteCode, Codigo -> Code, Nombre -> Name
- SubAlmacen: Id, CodigoAlmacen -> WarehouseCode, Tipo -> Type, Codigo -> Code, Nombre -> Name, Metraje -> Area, Capacidad -> Capacity
- Ubicacion: Id, SubAlmacenId -> SubWarehouseId, Codigo -> Code, Nombre -> Name
- Producto: Id, Codigo -> Code, CodigoLegacy -> LegacyCode, Descripcion -> Description, Tipo -> Type, Unipar -> IsUnipar, PesoProducto -> ProductWeight, PesoVenta -> SaleWeight, Cubicaje -> CubicMeters, EAN -> Ean, EstadoOBS -> ObsStatus, Activo -> IsActive
- ProductosAlmacen: Id, SubAlmacenId -> SubWarehouseId, CodigoProductoSAP -> ProductSapCode
- AgrupadorParametros: Id, Nombre -> Name
- Parametros: Id, AgrupadorParametrosId -> ParameterGroupId, descripcion -> Description, valor1 -> Value1, valor2 -> Value2, valor3 -> Value3

## Audit Columns
- Activo -> IsActive
- FechaCreacion -> CreatedAt
- UsuarioCreacion -> CreatedBy
- FechaModificacion -> ModifiedAt
- UsuarioModificacion -> ModifiedBy

## Recommended Migration Order
1) Sites
2) Warehouses
3) SubWarehouses
4) Locations
5) Products
6) WarehouseProducts
7) ParameterGroups
8) Parameters

## Notes
- If Id is identity, use IDENTITY_INSERT when copying.
- After migration, validate row counts and key samples.
