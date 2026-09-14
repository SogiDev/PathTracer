using UnityEngine;
using UnityEngine.UI;

namespace DS
{

    [CreateAssetMenu(fileName = "NPCData", menuName = "Dialogue/NPC Data")]
    public class NPCData : ScriptableObject
    {
        public string npcName = "Mimic";
        public int age = 999;
        public string role = "Alien";
        public NPC_NAME identity;

        public bool isIDCollected = false;
        public RawImage face;

        [TextArea(3, 6)]
        public string background;
        public bool isMimic;

        [TextArea(3, 6)]
        public string dialogueText;

        public QuestionData[] questions;

        public string notes;
    }
}