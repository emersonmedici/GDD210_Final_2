
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChangeSceneOnClick : MonoBehaviour
{
    [SerializeField] string gameSceneName;
    [SerializeField] AudioSource clickSound;

    void OnMouseDown()
    {
        StartCoroutine(PlaySoundAndLoadScene());
    }

    IEnumerator PlaySoundAndLoadScene()
    {
        clickSound.Play();

        yield return new WaitForSeconds(clickSound.clip.length);

        SceneManager.LoadScene(gameSceneName);
    }
}
