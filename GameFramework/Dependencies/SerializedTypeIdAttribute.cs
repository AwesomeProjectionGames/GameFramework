#nullable enable

using System;

namespace GameFramework.Dependencies
{
    /// <summary>
    /// Assigns a stable persistence key to a component declaring <see cref="GameFramework.Persistence.IPersistentField"/>s,
    /// decoupled from its C# class name and namespace so renaming or moving the type does not
    /// orphan existing savegame data.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false, AllowMultiple = false)]
    public sealed class SerializedTypeIdAttribute : Attribute
    {
        public string Id { get; }

        public SerializedTypeIdAttribute(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("SerializedTypeId cannot be null or whitespace.", nameof(id));
            }
            Id = id;
        }
    }
}
