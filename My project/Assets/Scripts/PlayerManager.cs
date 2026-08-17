using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    public static bool gameOver;
    public GameObject gameOverPanel;

    public static bool isGameStarted;
    public GameObject startingText;

    public static bool isGamePaused;

    void Start()
    {
        gameOver = isGameStarted = isGamePaused = false;

    }

    void Update()
    {
        if (gameOver)
        {
            Time.timeScale = 0;
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
            Destroy(gameObject);
            return;
        }

        if (!isGameStarted)
        {
            if (SwipeManager.tap)
            {
                isGameStarted = true;
                if (startingText != null)
                    Destroy(startingText);
            }
        }
    }
}