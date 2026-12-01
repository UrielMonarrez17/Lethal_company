using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Objectives")]
    public int requiredItems = 5;
    public string mainMenuSceneName = "MainMenu";
    public float returnToMenuDelay = 6.0f;

    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerEquipment playerEquipment;

    [Header("UI - In-Game HUD")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI itemsText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI weaponText;

    [Header("UI - Victory Panel")]
    public GameObject victoryPanel;

    private int collectedItems = 0;
    private bool gameWon = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (playerHealth == null) playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerEquipment == null) playerEquipment = FindAnyObjectByType<PlayerEquipment>();

        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (objectiveText != null)
        {
            objectiveText.text = $"Objective: Collect {requiredItems} items and survive the entities.";
        }

        UpdateHUD();
    }

    private void Update()
    {
        UpdateHUD();
    }

    public void RegisterItemCollected()
    {
        if (gameWon) return;

        collectedItems++;
        UpdateHUD();

        if (collectedItems >= requiredItems)
        {
            WinGame();
        }
    }

    private void UpdateHUD()
    {
        if (healthText != null && playerHealth != null)
        {
            healthText.text = $"Health: {playerHealth.CurrentHealth} / {playerHealth.maxHealth}";
        }

        if (itemsText != null)
        {
            itemsText.text = $"Items: {collectedItems} / {requiredItems}";
        }

        if (weaponText != null && playerEquipment != null)
        {
            if (playerEquipment.hasShotgun)
            {
                weaponText.text = $"Equipment: Shovel [1] | Shotgun [2] ({playerEquipment.loadedShells}/{playerEquipment.reserveShells})";
            }
            else
            {
                weaponText.text = "Equipment: Shovel [1]";
            }
        }
    }

    private void WinGame()
    {
        gameWon = true;

        if (victoryPanel != null) victoryPanel.SetActive(true);

        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) pc.SetControlsLocked(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(ReturnToMainMenuRoutine());
    }

    private IEnumerator ReturnToMainMenuRoutine()
    {
        yield return new WaitForSeconds(returnToMenuDelay);
        SceneManager.LoadScene(mainMenuSceneName);
    }
}