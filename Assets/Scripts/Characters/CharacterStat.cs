using System;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// A value between 0 and a maximum that can regenerate over time. Used for Health, Stamina and Energy.
    /// </summary>
    [Serializable]
    public class CharacterStat
    {
        [SerializeField, Min(1f)] private float max = 100f;
        [SerializeField, Min(0f)] private float regenPerSecond;
        [Tooltip("Seconds after the stat goes down before it starts regenerating.")]
        [SerializeField, Min(0f)] private float regenDelay;
        [SerializeField] private float current; // Serialized so it can be watched in the Inspector

        private float delayTimer;

        public float Max => max;
        public float Current => current;
        public float Normalized => max > 0f ? current / max : 0f; // For UI bars
        public bool IsEmpty => current <= 0f;

        public CharacterStat() { }

        public CharacterStat(float max, float regenPerSecond = 0f, float regenDelay = 0f)
        {
            this.max = max;
            this.regenPerSecond = regenPerSecond;
            this.regenDelay = regenDelay;
            current = max;
        }

        public void Refill()
        {
            current = max;
            delayTimer = 0f;
        }

        /// <summary>Takes away up to <paramref name="amount"/>, stopping at zero.</summary>
        public void Reduce(float amount)
        {
            if (amount <= 0f) return;

            current = Mathf.Max(0f, current - amount);
            delayTimer = regenDelay;
        }

        /// <summary>For costs: spends the whole amount, or nothing and returns false if there isn't enough.</summary>
        public bool TrySpend(float amount)
        {
            if (amount < 0f || amount > current) return false;

            Reduce(amount);
            return true;
        }

        public void Restore(float amount)
        {
            if (amount <= 0f) return;

            current = Mathf.Min(max, current + amount);
        }

        public void Tick(float deltaTime)
        {
            if (delayTimer > 0f)
            {
                delayTimer -= deltaTime;
                return;
            }

            Restore(regenPerSecond * deltaTime);
        }
    }
}
