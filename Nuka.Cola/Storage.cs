using System.Collections.Concurrent;
using System.Linq.Expressions;
using Fallout.Common.Utilities;

namespace Nuka.Cola;

/// <summary>
/// Store objects associated with other object instances. This is useful for build component interfaces which cannot
/// have native states (of course, as interfaces shouldn't have them, but we're exploiting the default implementation
/// language feature here), or storing metadata for objects.
/// </summary>
public static class Storage
{
    private static ConcurrentDictionary<int, StorageInstance> _objects = new();

    private static void Prune()
    {
        var removables = new List<int>();
        foreach (var kvp in _objects)
        {
            if (!kvp.Value.Context.IsAlive)
                removables.Add(kvp.Key);
        }

        foreach (var removing in removables) _objects.Remove(removing, out _);
    }

    private static StorageInstance UpdateStorageInstance(object context, string member, object value)
    {
        return _objects.AddOrUpdate(
            context.GetHashCode(),
            c => new StorageInstance(new(context), new() { [member] = value }),
            (c, i) =>
            {
                i.Objects.AddOrUpdate(member, m => value, (m, v) => value);
                return i;
            }
        );
    }
    
    /// <summary>
    /// <para>
    ///     Get an object associated with a context. If this is done the first time initialize it lazily.
    /// </para>
    /// <para>
    ///     Intended usage:
    /// </para>
    /// <code>
    /// <![CDATA[
    ///     // Exploiting default interface member implementation feature for C#
    ///     public interface IMyStuff
    ///     {
    ///         MyState State => this.StorageGet(nameof(State), () => new MyState());
    ///     }
    /// ]]>
    /// </code>
    /// </summary>
    /// <param name="context">The object, input data will be associated with</param>
    /// <param name="member">Unique ID for input data</param>
    /// <param name="initializer">
    ///     Make a new instance of input data the first time it is requested. Null is not allowed.
    /// </param>
    public static T StorageGet<T>(this object context, string member, Func<T> initializer)
    {
        if (_objects.TryGetValue(context.GetHashCode(), out var instance) && instance.Objects.TryGetValue(member, out var value))
        {
            return (T)value;
        }
        
        Prune();
        
        var initial = initializer()!;
        UpdateStorageInstance(context, member, initial);
        return initial;
    }

    /// <summary>
    /// <para>
    ///     Get an object associated with a context. If this is done the first time initialize it lazily.
    /// </para>
    /// <para>
    ///     Intended usage:
    /// </para>
    /// <code>
    /// <![CDATA[
    ///     // Exploiting default interface member implementation feature for C#
    ///     public interface IMyStuff
    ///     {
    ///         MyState State => this.StorageGet(() => State, () => new());
    ///     }
    /// ]]>
    /// </code>
    /// </summary>
    /// <param name="context">The object, input data will be associated with</param>
    /// <param name="member">Unique ID for input data</param>
    /// <param name="initializer">
    ///     Make a new instance of input data the first time it is requested. Null is not allowed.
    /// </param>
    public static T StorageGet<T>(this object context, Expression<Func<T>> member, Func<T> initializer)
        => StorageGet(context, member.GetMemberInfo().Name, initializer);

    /// <summary>
    /// <para>
    ///     Set an object associated with a context. Null input is not allowed
    /// </para>
    /// <para>
    ///     Intended usage:
    /// </para>
    /// <code>
    /// <![CDATA[
    ///     // Exploiting default interface member implementation feature for C#
    ///     public interface IMyStuff
    ///     {
    ///         MyState State
    ///         {
    ///             get => this.StorageGet(nameof(State), () => new MyState());
    ///             set => this.StorageSet(nameof(State), value);
    ///         }
    ///     }
    /// ]]>
    /// </code>
    /// </summary>
    /// <param name="context">The object, input data will be associated with</param>
    /// <param name="member">Unique ID for input data</param>
    /// <param name="value">Input data</param>
    public static T StorageSet<T>(this object context, string member, T value)
    {
        if (_objects.TryGetValue(context.GetHashCode(), out var instance))
        {
            instance.Objects[member] = value!;
        }

        UpdateStorageInstance(context, member, value!);
        return value;
    }

    /// <summary>
    /// <para>
    ///     Set an object associated with a context. Null input is not allowed
    /// </para>
    /// <para>
    ///     Intended usage:
    /// </para>
    /// <code>
    /// <![CDATA[
    ///     // Exploiting default interface member implementation feature for C#
    ///     public interface IMyStuff
    ///     {
    ///         MyState State
    ///         {
    ///             get => this.StorageGet(() => State, () => new());
    ///             set => this.StorageSet(() => State, value);
    ///         }
    ///     }
    /// ]]>
    /// </code>
    /// </summary>
    /// <param name="context">The object, input data will be associated with</param>
    /// <param name="member">Unique ID for input data</param>
    /// <param name="value">Input data</param>
    public static T StorageSet<T>(this object context, Expression<Func<T>> member, T value)
        => StorageSet(context, member.GetMemberInfo().Name, value);
}

internal record StorageInstance(WeakReference Context, ConcurrentDictionary<string, object> Objects);
