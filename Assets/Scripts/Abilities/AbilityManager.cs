using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Assemblies;

namespace DS
{
    /// <summary>
    /// Global ability registry. It is static, so nothing in the scene has to hold it.
    /// On first use it loads every AbilityObject under Resources/Ability and pairs each one with the Ability
    /// script that runs it: the script dragged into the asset's Ability Function slot, or, when that is empty,
    /// the script of the same name (asset "Ability_Storm_Tornado" is run by class Ability_Storm_Tornado).
    /// </summary>
    public static class AbilityManager
    {
        /// <summary>Folder under any Resources folder that holds the AbilityObject assets.</summary>
        public const string ResourceFolder = "Ability";

        [SerializeField] private static List<AbilityObject> abilities;
        [SerializeField] private static Dictionary<string, Type> scriptsByName;
        [SerializeField] private static Dictionary<Type, AbilityObject> abilitiesByScript;

        /// <summary>Every AbilityObject in Resources/Ability, including ones with no script yet.</summary>
        public static IReadOnlyList<AbilityObject> Abilities
        {
            get
            {
                Load();
                return abilities;
            }
        }

        /// <summary>
        /// The Ability script that runs this asset: its Ability Function, or the class with the asset's name when
        /// that is empty. Null if there is none.
        /// </summary>
        public static Type GetAbilityScript(AbilityObject ability)
        {
            if (ability == null) return null;

            Load();
            return FindScript(ability);
        }

        /// <summary>The asset this Ability script runs, or null if no asset in Resources/Ability uses the script.</summary>
        public static AbilityObject GetAbility(Type script)
        {
            if (script == null) return null;

            Load();
            return abilitiesByScript.TryGetValue(script, out var ability) ? ability : null;
        }

        public static AbilityObject GetAbility<T>() where T : Ability => GetAbility(typeof(T));

        /// <summary>The asset with this file name (not its abilityName), or null.</summary>
        public static AbilityObject GetAbility(string assetName)
        {
            Load();
            return abilities.Find(ability => ability.name == assetName);
        }

        // Static fields survive entering Play Mode when domain reload is turned off: start each session fresh.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear()
        {
            abilities = null;
            scriptsByName = null;
            abilitiesByScript = null;
        }

        private static void Load()
        {
            if (abilities != null) return;

            scriptsByName = FindAbilityScripts();
            abilitiesByScript = new Dictionary<Type, AbilityObject>();
            abilities = new List<AbilityObject>(Resources.LoadAll<AbilityObject>(ResourceFolder));

            foreach (var ability in abilities)
            {
                var script = FindScript(ability);
                if (script == null)
                {
                    if (!string.IsNullOrEmpty(ability.abilityFunction))
                    {
                        Debug.LogWarning($"{ability.name}'s Ability Function is {ability.abilityFunction}, which isn't an Ability script any more (renamed or deleted?).", ability);
                    }
                    // No script yet: it stays in the list but can't be given to a character.
                    continue;
                }

                if (abilitiesByScript.TryGetValue(script, out var first))
                {
                    Debug.LogWarning($"{first.name} and {ability.name} both use {script.Name}; it only finds {first.name} when it looks up its own asset.", ability);
                    continue;
                }
                abilitiesByScript[script] = ability;
            }
        }

        // The script in the asset's Ability Function slot, or the one named like the asset when the slot is empty
        private static Type FindScript(AbilityObject ability)
        {
            var scriptName = string.IsNullOrEmpty(ability.abilityFunction) ? ability.name : ability.abilityFunction;
            return scriptsByName.TryGetValue(scriptName, out var script) ? script : null;
        }

        private static Dictionary<string, Type> FindAbilityScripts()
        {
            var baseType = typeof(Ability);
            var baseAssembly = baseType.Assembly;
            var scripts = new Dictionary<string, Type>();

            // Unity's list, not AppDomain.GetAssemblies(), which can include assemblies unloaded by a script reload
            foreach (var assembly in CurrentAssemblies.GetLoadedAssemblies())
            {
                // Only assemblies that can see Ability can contain a subclass of it
                if (assembly != baseAssembly && !References(assembly, baseAssembly)) continue;

                foreach (var type in GetTypes(assembly))
                {
                    if (type == null || type.IsAbstract || !type.IsSubclassOf(baseType)) continue;
                    scripts[type.Name] = type;      // Matches asset names
                    scripts[type.FullName] = type;  // Matches Ability Function slots, which save the full name
                }
            }
            return scripts;
        }

        private static bool References(Assembly assembly, Assembly target)
        {
            var targetName = target.GetName().Name;
            foreach (var reference in assembly.GetReferencedAssemblies())
            {
                if (reference.Name == targetName) return true;
            }
            return false;
        }

        private static Type[] GetTypes(Assembly assembly)
        {
            try { return assembly.GetTypes(); }
            catch (ReflectionTypeLoadException e) { return e.Types; } // Types that did load; the rest are null
        }
    }
}
