using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadButton : MonoBehaviour
{
    [SerializeField] private string sceneName = "Menu";

    public void Load()
    {
        SceneManager.LoadScene(sceneName);
    }
}
