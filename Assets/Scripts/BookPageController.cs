
using UnityEngine;

public class BookPageController : MonoBehaviour
{
    public GameObject OpeningSpread;
    public GameObject[] CharacterSpreads;

    void Start()
    {
        OpeningSpread.SetActive(true);

        foreach (GameObject spread in CharacterSpreads)
        {
            spread.SetActive(false);
        }
    }

    public void ShowSpread(GameObject selectedSpread)
    {
        Debug.Log("CONTROLLER RECEIVED: " + selectedSpread.name);

        OpeningSpread.SetActive(false);

        foreach (GameObject spread in CharacterSpreads)
        {
            spread.SetActive(spread == selectedSpread);
        }
    }

    public void BackToSelection()
    {
        foreach (GameObject spread in CharacterSpreads)
        {
            spread.SetActive(false);
        }

        OpeningSpread.SetActive(true);
    }
}
