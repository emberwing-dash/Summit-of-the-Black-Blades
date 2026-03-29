using UnityEngine;
using System.Collections;

public class flagCaptured : MonoBehaviour
{
    public GameMenu gameMenu;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // show win UI
        gameMenu.ShowWin();

        // start delay → go to menu
        StartCoroutine(LoadMenuAfterDelay());
    }

    IEnumerator LoadMenuAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        gameMenu.BackToMenu();
    }
}