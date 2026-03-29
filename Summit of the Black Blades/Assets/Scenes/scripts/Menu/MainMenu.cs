using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject fadeObject;
    public Button startButton;
    public Button quitButton;

    [Header("Settings")]
    public float fadeDelay = 1.3f;
    public string sceneToLoad = "GameScene";

    public void OnStartButton()
    {
        startButton.interactable = false;
        quitButton.interactable = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        StartCoroutine(FadeAndLoad());
    }

    public void OnQuitButton()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    IEnumerator FadeAndLoad()
    {
        if (fadeObject != null)
            fadeObject.SetActive(true);

        // 🔥 IMPORTANT FIX
        yield return new WaitForSecondsRealtime(fadeDelay);

        SceneManager.LoadScene(sceneToLoad);
    }
}