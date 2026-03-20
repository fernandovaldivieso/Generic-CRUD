using System.Reflection;

namespace Generic_Crud.BusinessLogic.Mapping;

public static class MappingHelper
{
    /// <summary>
    /// Mapea todas las propiedades públicas con nombre coincidente de source a un nuevo TTarget.
    /// </summary>
    public static TTarget MapTo<TTarget>(object source) where TTarget : new()
    {
        var target = new TTarget();
        MapProperties(source, target, partialUpdate: false);
        return target;
    }

    /// <summary>
    /// Mapea de source a un TTarget existente. Versión no genérica.
    /// </summary>
    public static object MapTo(object source, Type targetType)
    {
        var target = Activator.CreateInstance(targetType)!;
        MapProperties(source, target, partialUpdate: false);
        return target;
    }

    /// <summary>
    /// Aplica update parcial: solo copia propiedades del DTO que NO sean null al entity existente.
    /// Esto permite enviar solo los campos que se quieren cambiar.
    /// </summary>
    public static void ApplyPartialUpdate(object source, object target)
    {
        MapProperties(source, target, partialUpdate: true);
    }

    private static void MapProperties(object source, object target, bool partialUpdate)
    {
        var sourceProps = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var targetProps = target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var sourceProp in sourceProps)
        {
            if (!sourceProp.CanRead) continue;

            var value = sourceProp.GetValue(source);

            // En update parcial, si el valor es null, no se sobrescribe
            if (partialUpdate && value is null) continue;

            var targetProp = Array.Find(targetProps, p =>
                p.Name.Equals(sourceProp.Name, StringComparison.OrdinalIgnoreCase) && p.CanWrite);

            if (targetProp is null) continue;

            // Convertir tipos nullable a su tipo subyacente si es necesario
            var targetType = Nullable.GetUnderlyingType(targetProp.PropertyType) ?? targetProp.PropertyType;
            var sourceType = Nullable.GetUnderlyingType(sourceProp.PropertyType) ?? sourceProp.PropertyType;

            if (targetType.IsAssignableFrom(sourceType))
            {
                targetProp.SetValue(target, value);
            }
            else if (value is not null)
            {
                try
                {
                    var converted = Convert.ChangeType(value, targetType);
                    targetProp.SetValue(target, converted);
                }
                catch
                {
                    // Si no se puede convertir, se ignora silenciosamente
                }
            }
        }
    }
}
