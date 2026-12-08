
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PatronNameDisplay : MonoBehaviour
{
    public Image PatronVisual;
    public TMP_Text PatronName;

    public Sprite WerewolfSprite;
    public Sprite VampireSprite;
    public Sprite ZombieSprite;

    void Update()
    {
        if (PatronVisual.sprite == WerewolfSprite)
            PatronName.text = "The Werewolf";

        else if (PatronVisual.sprite == VampireSprite)
            PatronName.text = "The Vampire";

        else if (PatronVisual.sprite == ZombieSprite)
            PatronName.text = "The Zombie";
    }
}
