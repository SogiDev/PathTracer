using System.Collections.Generic;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// The abilities a character has. Each AbilityObject in the list gets the component that runs it
    /// (the Ability script named like the asset, found through AbilityManager).
    /// </summary>
    public class CharacterAbilityManager : MonoBehaviour
    {
        [Header("Abilities")]
        [Tooltip("Abilities this character has. Each entry gets the component that runs it (the Ability script named like the asset). Ability inputs 1-4 use the first four entries.")]
        [SerializeField] private List<AbilityObject> abilityDataList = new();
        [Tooltip("Read only. The component running each entry above, in the same order (empty for an entry with no script).")]
        [SerializeField] private List<Ability> abilityList = new();
        public IReadOnlyList<AbilityObject> AbilityData => abilityDataList;
        public IReadOnlyList<Ability> AbilityList => abilityList;

        // Every ability component on this character, each once (abilityList can repeat one or hold empty slots)
        private readonly List<Ability> ownedAbilities = new();
        private bool abilitiesChanged;

        protected virtual void Start()
        {
            // In Start, not Awake: an ability's OnEnable can use the other managers, which are only ready after their Awake
            SyncAbilities();
        }

        protected virtual void Update()
        {
            if (abilitiesChanged)
            {
                abilitiesChanged = false;
                SyncAbilities();
            }
        }

        /// <summary>
        /// Gives the character an ability: adds it to the ability list and adds the component that runs it.
        /// Returns that component (the existing one if the character already has the ability), or null when the
        /// ability has no script.
        /// </summary>
        public Ability AddAbility(AbilityObject ability)
        {
            if (ability == null) return null;

            if (!abilityDataList.Contains(ability))
            {
                abilityDataList.Add(ability);
                Debug.Log(ability.name + " was added.", gameObject);
            }

            var component = GetOrAddAbilityComponent(ability);
            RebuildAbilityList();
            return component;
        }

        /// <summary>Gives the character the ability run by script T, looked up in AbilityManager.</summary>
        public T AddAbility<T>() where T : Ability
        {
            var ability = AbilityManager.GetAbility<T>();
            if (ability == null)
            {
                Debug.LogWarning($"No AbilityObject in Resources/{AbilityManager.ResourceFolder} uses {typeof(T).Name}: drag it into an asset's Ability Function, or name the asset {typeof(T).Name}.", gameObject);
                return null;
            }
            return AddAbility(ability) as T;
        }

        /// <summary>Takes the ability away: removes it from the list and destroys its component.</summary>
        public void RemoveAbility(AbilityObject ability)
        {
            if (ability == null) return;

            if (abilityDataList.RemoveAll(entry => entry == ability) > 0)
            {
                Debug.Log(ability.name + " was removed.", gameObject);
            }

            var component = GetAbility(ability);
            if (component != null)
            {
                ownedAbilities.Remove(component); // Destroy only happens at the end of the frame
                Destroy(component);
            }
            RebuildAbilityList();
        }

        public bool HasAbility(AbilityObject ability) => GetAbility(ability) != null;

        /// <summary>The component running this ability, or null.</summary>
        public Ability GetAbility(AbilityObject ability)
        {
            if (ability == null) return null;

            foreach (var component in ownedAbilities)
            {
                if (component != null && component.ability == ability) return component;
            }
            return null;
        }

        /// <summary>The component of type T on this character, or null.</summary>
        public T GetAbility<T>() where T : Ability
        {
            foreach (var component in ownedAbilities)
            {
                if (component != null && component is T match) return match;
            }
            return null;
        }

        /// <summary>Called by an Ability from its Awake. A component put on the character by hand joins the list too.</summary>
        internal void RegisterAbility(Ability component)
        {
            if (component == null || ownedAbilities.Contains(component)) return;

            ownedAbilities.Add(component);
            if (component.ability != null && !abilityDataList.Contains(component.ability))
            {
                abilityDataList.Add(component.ability);
            }
            RebuildAbilityList();
        }

        /// <summary>Called by an Ability from its OnDestroy. Destroying the component directly also removes the ability.</summary>
        internal void UnregisterAbility(Ability component)
        {
            if (!ownedAbilities.Remove(component)) return; // Already removed through RemoveAbility

            if (component.ability != null) abilityDataList.RemoveAll(entry => entry == component.ability);
            RebuildAbilityList();
        }

        /// <summary>Makes the components match the ability list: entries taken out lose theirs, new entries get one.</summary>
        private void SyncAbilities()
        {
            for (int i = ownedAbilities.Count - 1; i >= 0; i--)
            {
                var component = ownedAbilities[i];
                if (component == null)
                {
                    ownedAbilities.RemoveAt(i);
                }
                else if (component.ability != null && !abilityDataList.Contains(component.ability))
                {
                    ownedAbilities.RemoveAt(i);
                    Destroy(component);
                }
            }

            // A copy: adding a component can add to the list (an ability that adds another as it starts)
            foreach (var ability in abilityDataList.ToArray())
            {
                GetOrAddAbilityComponent(ability);
            }
            RebuildAbilityList();
        }

        private Ability GetOrAddAbilityComponent(AbilityObject ability)
        {
            if (ability == null) return null;

            var component = GetAbility(ability);
            if (component != null) return component;

            var script = AbilityManager.GetAbilityScript(ability);
            if (script == null)
            {
                Debug.LogWarning(string.IsNullOrEmpty(ability.abilityFunction)
                    ? $"{ability.name} has no Ability script yet. Drag one into its Ability Function, or add a class named {ability.name} that derives from Ability."
                    : $"{ability.name}'s Ability Function is {ability.abilityFunction}, which isn't an Ability script any more. Drag the script in again.", ability);
                return null;
            }

            // Awake (which registers it) and OnEnable run inside AddComponent; Initialize hands over the exact asset after
            component = (Ability)gameObject.AddComponent(script);
            component.Initialize(this, ability);
            if (!ownedAbilities.Contains(component)) ownedAbilities.Add(component);
            return component;
        }

        // Slot i is the component for abilityDataList[i], so ability input 1 uses the first entry, and so on
        private void RebuildAbilityList()
        {
            abilityList.Clear();
            foreach (var ability in abilityDataList)
            {
                abilityList.Add(GetAbility(ability));
            }
        }

        // Adding or removing entries in the Inspector during Play Mode updates the components on the next Update
        protected virtual void OnValidate()
        {
            if (Application.isPlaying) abilitiesChanged = true;
        }
    }
}
