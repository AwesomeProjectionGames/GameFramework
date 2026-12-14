#nullable enable

using System;
using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// Marks an <see cref="int"/> field representing a damage type so a game-specific
    /// <c>PropertyDrawer</c> can render it as an enum dropdown in the Unity Inspector
    /// without coupling the framework to the game's <c>DamageType</c> enum.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class DamageTypeAttribute : PropertyAttribute
    {
    }
}
