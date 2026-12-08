
using UnityEngine;

public class MouseTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Collider2D[] hits =
                Physics2D.OverlapPointAll(mousePosition);

            Debug.Log("CLICK POSITION: " + mousePosition);
            Debug.Log("OBJECTS FOUND: " + hits.Length);

            foreach (Collider2D hit in hits)
            {
                Debug.Log("FOUND OBJECT: " +
                    hit.gameObject.name +
                    " | Layer: " + hit.gameObject.layer);
            }
        }
    }
}
