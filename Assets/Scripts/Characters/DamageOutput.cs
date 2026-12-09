using System;

namespace DS
{
    /// <summary>
    /// All the damage one hit does, split by element. Weapons, abilities and fists build it with <see cref="Calculate"/>;
    /// the target takes the <see cref="Total"/> from its health (see <see cref="CharacterManager.TakeDamage"/>).
    /// </summary>
    [Serializable]
    public struct DamageOutput
    {
        /// <summary>Damage with no element: fists, and weapons and abilities whose element is None.</summary>
        public float physical;
        public float fire, water, earth, air, lightning, ice, light, dark;

        public float Total => physical + fire + water + earth + air + lightning + ice + light + dark;

        /// <summary>The damage in one element; None is physical. Several elements combined aren't allowed.</summary>
        public float this[AbilityElement element]
        {
            get => element switch
            {
                AbilityElement.None => physical,
                AbilityElement.Fire => fire,
                AbilityElement.Water => water,
                AbilityElement.Earth => earth,
                AbilityElement.Air => air,
                AbilityElement.Lightning => lightning,
                AbilityElement.Ice => ice,
                AbilityElement.Light => light,
                AbilityElement.Dark => dark,
                _ => throw new ArgumentException($"{element} is several elements; use one at a time.", nameof(element))
            };
            set
            {
                switch (element)
                {
                    case AbilityElement.None: physical = value; break;
                    case AbilityElement.Fire: fire = value; break;
                    case AbilityElement.Water: water = value; break;
                    case AbilityElement.Earth: earth = value; break;
                    case AbilityElement.Air: air = value; break;
                    case AbilityElement.Lightning: lightning = value; break;
                    case AbilityElement.Ice: ice = value; break;
                    case AbilityElement.Light: light = value; break;
                    case AbilityElement.Dark: dark = value; break;
                    default: throw new ArgumentException($"{element} is several elements; use one at a time.", nameof(element));
                }
            }
        }

        /// <summary>Scales every element by the same amount, such as the combat manager's damage multiplier.</summary>
        public static DamageOutput operator *(DamageOutput damage, float multiplier) => new DamageOutput
        {
            physical = damage.physical * multiplier,
            fire = damage.fire * multiplier,
            water = damage.water * multiplier,
            earth = damage.earth * multiplier,
            air = damage.air * multiplier,
            lightning = damage.lightning * multiplier,
            ice = damage.ice * multiplier,
            light = damage.light * multiplier,
            dark = damage.dark * multiplier,
        };

        /// <summary>
        /// The damage of a hit by <paramref name="attacker"/> with a weapon or ability that does
        /// <paramref name="itemDamage"/> in <paramref name="elements"/>. Every value starts at 0, then:
        /// 1. The attacker's base damage (<see cref="CharacterManager.BaseDamage"/>)
        /// 2. becomes elemental damage in the item's elements, multiplied by the attacker's points in each one;
        /// 3. the item's own damage is added in those elements, multiplied the same way;
        /// 4. the result is the DamageOutput. Elements the item doesn't have stay 0.
        /// An item with several elements splits its damage evenly between them. One with no element (None)
        /// does physical damage, which no stat multiplies. Without an attacker only the item's damage counts.
        /// </summary>
        public static DamageOutput Calculate(CharacterManager attacker, float itemDamage, AbilityElement elements)
        {
            var output = new DamageOutput();
            var damage = itemDamage + (attacker != null ? attacker.BaseDamage : 0f);

            var count = 0;
            foreach (var element in ElementStats.Elements)
            {
                if ((elements & element) != 0) count++;
            }

            if (count == 0)
            {
                output.physical = damage;
                return output;
            }

            var share = damage / count;
            foreach (var element in ElementStats.Elements)
            {
                if ((elements & element) == 0) continue;
                output[element] = share * (attacker != null ? attacker.GetElementMultiplier(element) : 1f);
            }
            return output;
        }
    }
}
