using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManagerScript : MonoBehaviour
{
    //[SerializeField] string titleSceneName;

    [SerializeField] string gameSceneName;

    public void sceneChangeGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
