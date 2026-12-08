
using UnityEngine;

public class CloseBookOnClick : MonoBehaviour
{
    public GameObject OpenBook;

    void OnMouseDown()
    {
        OpenBook.SetActive(false);
        Debug.Log("BOOK CLOSED");
    }
}
