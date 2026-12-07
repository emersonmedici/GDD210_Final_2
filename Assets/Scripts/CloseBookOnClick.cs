using UnityEngine;

public class CloseBookOnClick : MonoBehaviour
{
    public OpenBookOnClick BookScript;

    void OnMouseDown()
    {
        BookScript.CloseBook();
    }
}