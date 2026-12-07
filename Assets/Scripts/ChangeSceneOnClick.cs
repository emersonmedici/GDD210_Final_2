
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneOnClick : MonoBehaviour
{
    void OnMouseDown()
    {
        SceneManager.LoadScene(2);
    }
}
