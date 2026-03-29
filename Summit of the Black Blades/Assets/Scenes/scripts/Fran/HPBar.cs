using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    public PlayerHitbox player;   // drag Player here
    public Slider slider;         // drag Slider here
    public GameMenu gameMenu;     // drag GameMenu here

    private bool isDead = false;  // prevent multiple calls

    private void Start()
    {
        if (slider == null)
            Debug.LogError("Slider not assigned in HPBar!");

        if (player == null)
            Debug.LogError("Player not assigned in HPBar!");

        if (gameMenu == null)
            Debug.LogError("GameMenu not assigned in HPBar!");

        slider.minValue = 0f;
        slider.maxValue = 1f;

        UpdateHPBar();
    }

    private void Update()
    {
        UpdateHPBar();
    }

    void UpdateHPBar()
    {
        if (player == null || slider == null) return;

        // update slider
        slider.value = (float)player.playerHealth / 100f;

        // 🔴 check death
        if (!isDead && player.playerHealth <= 0)
        {
            isDead = true;

            if (gameMenu != null)
                gameMenu.ShowLose();
        }
    }
}