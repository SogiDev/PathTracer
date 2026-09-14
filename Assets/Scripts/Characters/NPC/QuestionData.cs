using UnityEngine;


namespace DS {

    public enum NPC_NAME
    {
        None = 0,
        Harper,
        Rickie,
        Diana,

    }

    [System.Serializable]
    public class QuestionData
    {

        [TextArea(2, 4)]
        public string question;

        [TextArea(3, 6)]
        public string answer;

        [TextArea(3, 6)]
        public string answerMinic;
        public NPC_NAME assignedNPC;

    public int cooldown = 3;
    }
}