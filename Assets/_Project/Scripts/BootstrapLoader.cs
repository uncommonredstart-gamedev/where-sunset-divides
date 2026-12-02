using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    [Header("Какую сцену загрузить после инициализации")]
    public string targetSceneName = "Day";

    void Start()
    {
        SceneManager.LoadScene(targetSceneName);
        Destroy(gameObject);
    }
}
