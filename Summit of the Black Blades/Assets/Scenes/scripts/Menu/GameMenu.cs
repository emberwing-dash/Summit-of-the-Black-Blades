using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class GameMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject winUI;
    public GameObject loseUI;

    [Header("Buttons")]
    public GameObject tryAgainButton;
    public GameObject backButton;

    [Header("Player")]
    public GameObject playerObject;      // full player
    public PlayerInput playerInput;      // NEW INPUT SYSTEM

    [Header("Settings")]
    public string menuSceneName = "Menu";

    [Header("Animation")]
    public float animSpeed = 2f;
    public float animScaleAmount = 0.1f;

    // 🔴 LOSE
    public void ShowLose()
    {
        if (loseUI == null) return;

        // UI ON
        loseUI.SetActive(true);
        if (tryAgainButton != null) tryAgainButton.SetActive(true);
        if (backButton != null) backButton.SetActive(true);

        // ❌ Disable player completely
        if (playerObject != null)
            playerObject.SetActive(false);

        // ❌ Disable input system
        if (playerInput != null)
            playerInput.enabled = false;

        // 🖱️ Cursor visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // ⚡ Ensure UI gets focus
        EventSystem.current.SetSelectedGameObject(null);

        // ⏸ Pause game
        Time.timeScale = 0f;

        // 🎞 Animate UI + buttons
        StopAllCoroutines();
        StartCoroutine(ScaleLoop(loseUI.transform));

        if (tryAgainButton != null)
            StartCoroutine(ScaleLoop(tryAgainButton.transform));

        if (backButton != null)
            StartCoroutine(ScaleLoop(backButton.transform));
    }

    // 🟢 WIN
    public void ShowWin()
    {
        if (winUI == null) return;

        winUI.SetActive(true);

        if (tryAgainButton != null) tryAgainButton.SetActive(false);
        if (backButton != null) backButton.SetActive(true);

        if (playerObject != null)
            playerObject.SetActive(false);

        if (playerInput != null)
            playerInput.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        EventSystem.current.SetSelectedGameObject(null);

        Time.timeScale = 0f;

        StopAllCoroutines();
        StartCoroutine(ScaleLoop(winUI.transform));

        if (backButton != null)
            StartCoroutine(ScaleLoop(backButton.transform));
    }

    // 🔄 Try Again
    public void TryAgain()
    {
        Debug.Log("Try Again Clicked");

        // 🔒 Hide + lock cursor again
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Debug.Log("Back Clicked");

        // (Optional) keep cursor visible in menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    // 🔁 Scale animation (works even when paused)
    IEnumerator ScaleLoop(Transform target)
    {
        Vector3 baseScale = target.localScale;

        while (true)
        {
            float scale = 1 + Mathf.Sin(Time.unscaledTime * animSpeed) * animScaleAmount;
            target.localScale = baseScale * scale;
            yield return null;
        }
    }
}