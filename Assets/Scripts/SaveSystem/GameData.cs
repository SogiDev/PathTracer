using System;

namespace DS
{
    [Serializable]
    public class GameData
    {
        public string name;
        public int level = 1; // Last Scene Level Index
        public int difficulty = 1;

        public PlayerData playerData;

        public GameData(string name, int level, int difficulty)
        {
            this.name = name;
            this.level = level;
            this.difficulty = difficulty;
        }

        public GameData(GameData data)
        {
            this.name = data.name;
            this.level = data.level;
            this.difficulty = data.difficulty;
        }

    }

    [Serializable]
    public struct WeaponData
    {
        public string weaponName;
        public int ID;
    }

    [Serializable]
    public struct AbilityData
    {
        public string abilityName;
        public int ID;
    }

    [Serializable]
    public struct PlayerData
    {
        public string playerName;
        public int playerLevel;
        public int playerHealth;
        public int playerMana;
        public int playerStamina;
        public int playerExperience;

        public WeaponData[] weaponData;
        public AbilityData[] abilityData;

        public PlayerData(
            string name, 
            int level, 
            int health, 
            int mana, 
            int stamina, 
            int experience,
            WeaponData[] weaponData,
            AbilityData[] abilityData
        )
        {
            this.playerName = name;
            this.playerLevel = level;
            this.playerHealth = health;
            this.playerMana = mana;
            this.playerStamina = stamina;
            this.playerExperience = experience;
            this.weaponData = weaponData;
            this.abilityData = abilityData;
        }
        public PlayerData(PlayerData data)
        {
            this.playerName = data.playerName;
            this.playerLevel = data.playerLevel;
            this.playerHealth = data.playerHealth;
            this.playerMana = data.playerMana;
            this.playerStamina = data.playerStamina;
            this.playerExperience = data.playerExperience;
            this.weaponData = data.weaponData;
            this.abilityData = data.abilityData;
        }
    }
}