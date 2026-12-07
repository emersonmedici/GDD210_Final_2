using UnityEngine;

public class OpenBookOnClick : MonoBehaviour
{
    public GameObject OpenBook;
    public GameObject CloseButton;

    void Start()
    {
        OpenBook.SetActive(false);
        CloseButton.SetActive(false);
    }

    void OnMouseDown()
    {
        OpenBook.SetActive(true);
        CloseButton.SetActive(true);
    }

    public void CloseBook()
    {
        OpenBook.SetActive(false);
        CloseButton.SetActive(false);
    }
}