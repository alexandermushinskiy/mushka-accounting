using System.Reflection;
using System.Runtime.CompilerServices;

namespace Mushka.DataMigration;

/// <summary>
/// Builds domain objects exactly as they should be stored, bypassing constructors, so that
/// legacy rows are copied as is: no recalculated totals, no domain events, no validation.
///
/// Uses the private parameterless constructor (the one EF Core uses) when there is one, so field
/// initializers (private lists, event lists) run; otherwise creates an uninitialized instance.
/// </summary>
internal static class Raw
{
    private const BindingFlags Declared =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    public static T New<T>() where T : class
    {
        var type = typeof(T);
        var ctor = type.GetConstructor(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            Type.EmptyTypes,
            modifiers: null);

        return (T)(ctor is not null ? ctor.Invoke(null) : RuntimeHelpers.GetUninitializedObject(type));
    }

    public static T Make<T>(params (string Name, object? Value)[] values) where T : class
    {
        var instance = New<T>();

        foreach (var (name, value) in values)
        {
            instance.Set(name, value);
        }

        return instance;
    }

    /// <summary>Sets a property through its (possibly private) setter, or its auto-property backing field.</summary>
    public static T Set<T>(this T target, string name, object? value) where T : class
    {
        for (var type = target.GetType(); type is not null; type = type.BaseType)
        {
            var property = type.GetProperty(name, Declared);
            if (property is null)
            {
                continue;
            }

            var setter = property.GetSetMethod(nonPublic: true);
            if (setter is not null)
            {
                setter.Invoke(target, [value]);
                return target;
            }

            var backingField = type.GetField($"<{name}>k__BackingField", Declared);
            if (backingField is not null)
            {
                backingField.SetValue(target, value);
                return target;
            }

            throw new InvalidOperationException($"Property '{name}' of {type.Name} has no setter or backing field.");
        }

        throw new InvalidOperationException($"Property '{name}' was not found on {target.GetType().Name}.");
    }

    /// <summary>Adds an item to a private <see cref="List{T}"/> field of an aggregate.</summary>
    public static void AddTo<TItem>(object owner, string fieldName, TItem item)
    {
        for (var type = owner.GetType(); type is not null; type = type.BaseType)
        {
            var field = type.GetField(fieldName, Declared);
            if (field is null)
            {
                continue;
            }

            var list = (List<TItem>?)field.GetValue(owner)
                       ?? throw new InvalidOperationException($"Field '{fieldName}' of {type.Name} is null.");
            list.Add(item);
            return;
        }

        throw new InvalidOperationException($"Field '{fieldName}' was not found on {owner.GetType().Name}.");
    }
}
