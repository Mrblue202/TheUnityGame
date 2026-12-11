using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootToStartScene
{
    public static string StartSceneName = "StartScreen";
    private static bool booted = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        if (booted) return;
        booted = true;

        if (Application.CanStreamedLevelBeLoaded(StartSceneName) &&
            SceneManager.GetActiveScene().name != StartSceneName)
        {
            SceneManager.LoadScene(StartSceneName);
        }
    }
}