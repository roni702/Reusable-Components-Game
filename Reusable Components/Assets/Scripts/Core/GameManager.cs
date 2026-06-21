using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Beheert de globale spelstatus: kristallen, win/lose en role-wisselingen.
/// Erft van Singleton&lt;GameManager&gt; zodat er altijd precies één instantie is.
/// </summary>
public class GameManager : Singleton<GameManager>
{
    // ── Instellingen ──────────────────────────────────────────────────────────

    [SerializeField] private int totalCrystals = 5;

    // ── State ─────────────────────────────────────────────────────────────────

    private int  _collectedCrystals;
    private bool _gameEnded;

    // ── Properties ────────────────────────────────────────────────────────────

    /// <summary>Referentie naar de speler, gezet in Start nadat alle objecten geladen zijn.</summary>
    public PlayerController Player { get; private set; }

    // ── Events ────────────────────────────────────────────────────────────────

    /// <summary>Gevuurd wanneer de speler een kristal oppakt (huidig, totaal).</summary>
    public event Action<int, int> OnCrystalCollected;

    /// <summary>Gevuurd aan het einde van een sessie (true = gewonnen).</summary>
    public event Action<bool> OnGameEnd;

    /// <summary>Gevuurd wanneer de speler van rol wisselt.</summary>
    public event Action<string> OnRoleUpdate;

    // ── Unity events ──────────────────────────────────────────────────────────

    private void Start()
    {
        // Zoek de speler nadat alle Awake()-aanroepen zijn afgerond
        Player = FindAnyObjectByType<PlayerController>();
    }

    // ── Publieke methoden ─────────────────────────────────────────────────────

    /// <summary>Roep aan wanneer de speler een kristal oppakt.</summary>
    public void OnCrystalPickup()
    {
        if (_gameEnded) return;

        _collectedCrystals++;
        OnCrystalCollected?.Invoke(_collectedCrystals, totalCrystals);

        // Ontgrendel de uitgang zodra alle kristallen verzameld zijn
        if (_collectedCrystals >= totalCrystals)
            FindAnyObjectByType<ExitDoor>()?.Unlock();
    }

    /// <summary>Roep aan wanneer de speler de uitgang bereikt.</summary>
    public void OnPlayerReachExit()
    {
        if (_gameEnded) return;
        EndGame(true);
    }

    /// <summary>Roep aan wanneer de speler sterft.</summary>
    public void OnPlayerDeath()
    {
        if (_gameEnded) return;
        EndGame(false);
    }

    /// <summary>Informeert luisteraars over de nieuwe rol van de speler.</summary>
    public void OnRoleChanged(string roleName)
    {
        OnRoleUpdate?.Invoke(roleName);
    }

    /// <summary>Herlaad de huidige scene om een nieuwe sessie te starten.</summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Laad scene 0 (hoofdmenu).</summary>
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    // ── Private methoden ──────────────────────────────────────────────────────

    /// <summary>Sluit de spelronde af en vuurt het eindresultaat.</summary>
    private void EndGame(bool playerWon)
    {
        _gameEnded = true;
        OnGameEnd?.Invoke(playerWon);
    }
}
