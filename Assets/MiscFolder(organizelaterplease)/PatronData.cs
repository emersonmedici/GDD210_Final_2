using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bar/Patron Data")]
public class PatronData : ScriptableObject
{
    public string patronName;
    public Color placeholderColor = Color.white;
    public Sprite portrait;
    public List<NightDialogue> nights;   // element 0 = night 1

    //notebook stuffs
    [TextArea(3, 10)] public string description;
    [TextArea(3, 10)] public string causeOfDeath;
}

[System.Serializable]
public class NightDialogue
{
    public DrinkOrder order;
    public List<DialogueLine> greeting;

    public List<DialogueLine> incorrectDrink;

    public List<Exchange> exchanges;


}

[System.Serializable]
public class Exchange
{
    public List<DialogueLine> lines;

    public List<Reply> replies;

}

[System.Serializable]
public class Reply
{
    public string text;

    public bool isCorrect;

    public List<DialogueLine> reaction;

}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea] public string text;
}