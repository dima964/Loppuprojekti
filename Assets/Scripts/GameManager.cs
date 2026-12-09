
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Playing,
        Paused,
        Won,
        Lost
    }

    [Header("Game State")]
    public GameState currentState = GameState.Playing;

    [Header("Pause Menu")]
    public GameObject pauseMenu;

    [Header("Game Over Menu")]
    public GameObject gameOverMenu;

    public bool IsPlaying => currentState == GameState.Playing;

    void Awake()
    {
        // Make sure only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (QuestManager.Instance != null)
            QuestManager.Instance.onAllQuestsCompleted?.AddListener(WinGame);

        LockCursor();
        UnityEngine.Debug.Log("Game Started");

        if (gameOverMenu != null)
        {
            gameOverMenu.SetActive(false);
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Pause and resume
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }



        // Restart after winning or losing
        if (currentState == GameState.Won ||
            currentState == GameState.Lost)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }
    }


    public void TogglePause()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;

            // Show pause menu
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(true);
            }

            // Unlock mouse
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;

            // Hide pause menu
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(false);
            }

            // Lock mouse again
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    public void ReturnToMainMenu()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void WinGame()
    {
        if (!IsPlaying)
            return;

        currentState = GameState.Won;

        EndGame();

        AudioListener.pause = true;
        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        ShowWinPanel();
    }


    private void ShowWinPanel()
    {
        GameObject screen = new GameObject("WinPanel", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(UnityEngine.UI.Image));
        Canvas canvas = screen.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        CanvasScaler scaler = screen.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        screen.GetComponent<UnityEngine.UI.Image>().color = new Color32(7, 12, 12, 255);
        Transform panel = screen.transform;
        Color accent = new Color32(151, 221, 182, 255);
        AddText(panel, "D E A D   F R E Q U E N C Y", 26, 205, accent);
        AddText(panel, "YOU ESCAPED", 100, 88, Color.white);
        AddText(panel, "You survived all five days.", 32, -8, Color.white);
        AddButton(panel, "Play Again  [R]", -142, RestartGame);
        AddButton(panel, "Main Menu", -240, ReturnToMainMenu);
    }

    private static void AddText(Transform parent, string label, int size, float y, Color color)
    {
        GameObject line = new GameObject(label, typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform rect = line.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(-24f, size * 1.5f);
        rect.anchoredPosition = new Vector2(0f, y);

        TextMeshProUGUI text = line.GetComponent<TextMeshProUGUI>();
        text.text = label;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.enableAutoSizing = true;
        text.fontSizeMin = 12f;
        text.fontSizeMax = size;
        text.raycastTarget = false;
    }

    private static void AddButton(Transform parent, string label, float y,
        UnityEngine.Events.UnityAction action)
    {
        GameObject item = new GameObject(label, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
        RectTransform rect = item.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(360f, 78f);
        rect.anchoredPosition = new Vector2(0f, y);

        UnityEngine.UI.Image background = item.GetComponent<UnityEngine.UI.Image>();
        background.color = new Color32(181, 227, 203, 255);
        Button button = item.GetComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(action);
        AddText(rect, label, 30, 0f, Color.black);
    }

    public void LoseGame()
    {
        if (IsPlaying == false)
        {
            return;
        }

        // Change the game state
        currentState = GameState.Lost;

        // Stop gameplay and unlock cursor
        EndGame();

        // Show the Game Over screen
        if (gameOverMenu != null)
        {
            gameOverMenu.SetActive(true);
        }

        UnityEngine.Debug.Log("GAME OVER!");
    }


    void EndGame()
    {
        Time.timeScale = 0f;
        UnlockCursor();

        UnityEngine.Debug.Log("Press R to Restart");
    }

    public void RestartGame()
    {
        UnityEngine.Debug.Log("Restarting Game...");

        AudioListener.pause = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDestroy()
    {
        if (Instance != this)
            return;

        if (QuestManager.Instance != null)
            QuestManager.Instance.onAllQuestsCompleted?.RemoveListener(WinGame);

        if (currentState == GameState.Won)
        {
            AudioListener.pause = false;
            Time.timeScale = 1f;
        }

        Instance = null;
    }
}

