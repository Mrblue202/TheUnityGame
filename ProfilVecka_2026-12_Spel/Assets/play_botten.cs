using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(Button))]
public class PlayButtonScene : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset targetScene;
#endif
    [SerializeField, HideInInspector] private string sceneName = "GameScene";

    private Button button;
    private bool isLoading;

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (targetScene != null)
        {
            sceneName = targetScene.name;
        }
#endif
    }

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(LoadTargetScene);
    }

    private void OnEnable()
    {
        isLoading = false;
        if (button != null)
        {
            button.interactable = true;
        }
    }

    private void LoadTargetScene()
    {
        if (isLoading) return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("PlayButtonScene: No target scene name is set.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"PlayButtonScene: Scene '{sceneName}' cannot be loaded. Add it to Build Settings.", this);
            return;
        }

        isLoading = true;
        if (button != null)
        {
            button.interactable = false;
        }

        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PrepareFreshRound();
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        SceneManager.LoadScene(sceneName);
    }
}