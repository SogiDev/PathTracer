using System;

namespace DS
{
    [Serializable]
    public class GameData
    {
        public string name;
        public int level = 1;
        public int difficulty = 1;

        public NPCData[] npcDataNotes;
        public string[] notes;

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
            this.npcDataNotes = data.npcDataNotes;
            this.notes = data.notes;
        }

    }
}