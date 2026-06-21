using UnityEngine;
using UnityEngine.UI;

// Koppelt GameManager events aan UI-teksten en panelen (win/lose)
public class UIManager : MonoBehaviour
{
    [SerializeField] private Text crystalCountText;
    [SerializeField] private Text roleText;
    [SerializeField] private Text healthText;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    private void Start()
    {
        HidePanels();
        SubscribeToGameManager();
        SubscribeToPlayerHealth();
        UpdateCrystalDisplay(0, 5);
        UpdateRoleDisplay("Warrior  [Tab to switch]");
    }

    private void OnDestroy()
    {
        UnsubscribeFromGameManager();
    }

    private void SubscribeToGameManager()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnCrystalCollected += UpdateCrystalDisplay;
        GameManager.Instance.OnGameEnd += ShowEndPanel;
        GameManager.Instance.OnRoleUpdate += UpdateRoleDisplay;
    }

    private void UnsubscribeFromGameManager()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnCrystalCollected -= UpdateCrystalDisplay;
        GameManager.Instance.OnGameEnd -= ShowEndPanel;
        GameManager.Instance.OnRoleUpdate -= UpdateRoleDisplay;
    }

    private void SubscribeToPlayerHealth()
    {
        var player = FindAnyObjectByType<PlayerController>();
        if (player == null) return;

        var health = player.GetComponent<IHealth>();
        if (health == null) return;

        health.OnHealthChanged += UpdateHealthDisplay;
        UpdateHealthDisplay(health.CurrentHealth, health.MaxHealth);
    }

    private void UpdateCrystalDisplay(int collected, int total)
    {
        if (crystalCountText != null)
            crystalCountText.text = $"Crystals: {collected} / {total}";
    }

    private void UpdateHealthDisplay(int current, int max)
    {
        if (healthText != null)
            healthText.text = $"HP: {current} / {max}";

        // Shrink the fill bar by moving its right anchor — no Image.Type.Filled needed
        if (healthFillImage != null)
        {
            float ratio = max > 0 ? (float)current / max : 0f;
            var rt = healthFillImage.rectTransform;
            rt.anchorMax = new Vector2(ratio, rt.anchorMax.y);
        }
    }

    private void UpdateRoleDisplay(string roleName)
    {
        if (roleText != null)
            roleText.text = $"Role: {roleName}";
    }

    private void ShowEndPanel(bool playerWon)
    {
        HidePanels();

        if (playerWon)
            winPanel?.SetActive(true);
        else
            losePanel?.SetActive(true);
    }

    private void HidePanels()
    {
        winPanel?.SetActive(false);
        losePanel?.SetActive(false);
    }

    public void OnRestartButton() => GameManager.Instance?.RestartGame();
    public void OnMenuButton() => GameManager.Instance?.GoToMainMenu();
}
