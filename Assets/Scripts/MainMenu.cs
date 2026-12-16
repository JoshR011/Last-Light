using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenu : MonoBehaviour
{
    private const string MapScene = "Assets/Scenes/Map.unity";

    [SerializeField] private Button play;
    [SerializeField] private Button quit;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        quit.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
        play.Select();
    }

    public void Play()
    {
        if (!play.interactable) return;

        play.interactable = false;
        quit.interactable = false;
        SceneManager.LoadSceneAsync(MapScene, LoadSceneMode.Single);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
