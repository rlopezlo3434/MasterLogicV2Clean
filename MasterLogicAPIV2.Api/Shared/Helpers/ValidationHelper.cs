namespace MasterLogicAPIV2.Shared.Helpers
{
    // Utilitario de validaciones comunes para controladores y servicios.
    public static class ValidationHelper
    {
        // Valida que un identificador sea mayor a cero.
        public static bool IsPositiveId(int id)
        {
            return id > 0;
        }

        // Valida que un texto no sea nulo, vacio o solo espacios.
        public static bool IsNullOrWhiteSpace(string? value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        // Valida si una referencia es nula.
        public static bool IsNull(object? value)
        {
            return value == null;
        }

        // Valida que una coleccion tenga elementos.
        public static bool HasItems<T>(ICollection<T>? values)
        {
            return values != null && values.Count > 0;
        }

        // Valida que un valor decimal no sea negativo.
        public static bool IsNonNegative(decimal? value)
        {
            return !value.HasValue || value.Value >= 0;
        }

        // Valida que un valor entero no sea negativo.
        public static bool IsNonNegative(int? value)
        {
            return !value.HasValue || value.Value >= 0;
        }
    }
}
