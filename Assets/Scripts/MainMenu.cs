/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Handles starting the game or quitting from the main menu.
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenu : MonoBehaviour
{
    private const string MapScene = "Assets/Scenes/Map.unity";

    [Header("Menu Buttons")]
    [SerializeField] private Button play;
    [SerializeField] private Button quit;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // A WebGL player cannot close its host browser tab.
        quit.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
        play.Select();
    }

    public void Play()
    {
        if (!play.interactable) return;

        // The buttons stay disabled while the map loads to prevent overlapping menu actions.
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
