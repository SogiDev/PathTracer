using System;
using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// A number of points in each element. On a character these are its elemental stats: each point raises the damage
    /// it does in that element (see <see cref="CharacterManager.GetElementMultiplier"/>). On a weapon or ability they
    /// are the points a character needs to use it (see <see cref="CharacterManager.MeetsRequirements"/>).
    /// </summary>
    [Serializable]
    public class ElementStats
    {
        /// <summary>Every single element, in enum order. AbilityElement is [Flags], so None and combinations aren't listed.</summary>
        public static readonly AbilityElement[] Elements =
        {
            AbilityElement.Fire, AbilityElement.Water, AbilityElement.Earth, AbilityElement.Air,
            AbilityElement.Lightning, AbilityElement.Ice, AbilityElement.Light, AbilityElement.Dark
        };

        [Min(0)] public int fire, water, earth, air, lightning, ice, light, dark;

        /// <summary>The points in one element. None, or several elements combined, gives 0.</summary>
        public int this[AbilityElement element] => element switch
        {
            AbilityElement.Fire => fire,
            AbilityElement.Water => water,
            AbilityElement.Earth => earth,
            AbilityElement.Air => air,
            AbilityElement.Lightning => lightning,
            AbilityElement.Ice => ice,
            AbilityElement.Light => light,
            AbilityElement.Dark => dark,
            _ => 0
        };

        /// <summary>The elements that have points, such as "Fire 10, Dark 5". For log messages.</summary>
        public override string ToString()
        {
            var parts = new List<string>();
            foreach (var element in Elements)
            {
                if (this[element] > 0) parts.Add($"{element} {this[element]}");
            }
            return parts.Count > 0 ? string.Join(", ", parts) : "no element points";
        }
    }
}
