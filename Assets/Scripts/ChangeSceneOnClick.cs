
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneOnClick : MonoBehaviour
{
    [SerializeField] string gameSceneName;
    void OnMouseDown()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
