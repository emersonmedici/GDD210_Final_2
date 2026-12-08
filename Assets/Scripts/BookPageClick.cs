
using UnityEngine;

public class BookPageClick : MonoBehaviour
{
    public BookPageController Book;
    public GameObject SpreadToOpen;
    public bool IsBackButton;

    void OnMouseDown()
    {
        Debug.Log("CLICKED: " + gameObject.name);
        Debug.Log("ASSIGNED SPREAD: " + (SpreadToOpen != null ? SpreadToOpen.name : "NONE"));

        if (IsBackButton)
        {
            Book.BackToSelection();
        }
        else
        {
            Book.ShowSpread(SpreadToOpen);
        }
    }
}
