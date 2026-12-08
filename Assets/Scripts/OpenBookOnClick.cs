
using UnityEngine;

public class OpenBookOnClick : MonoBehaviour
{
    public GameObject OpenBook;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (spriteRenderer.bounds.Contains(mousePosition))
            {
                OpenBook.SetActive(true);
                Debug.Log("BOOK OPENED");
            }
        }
    }
}
