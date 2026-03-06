using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TMP_Text statusText;

    [Header("Rules")]
    public int killsToWin = 25;

    int kills;
    bool ended;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (statusText != null)
            statusText.text = "";

        Time.timeScale = 1f;
    }

    public void RegisterKill()
    {
        if (ended) return;

        kills++;
        if (kills >= killsToWin)
            Win();
    }

    public void GameOver()
    {
        if (ended) return;
        ended = true;

        if (statusText != null)
            statusText.text = "GAME OVER\nPress R to Restart";

        Time.timeScale = 0f;
    }

    void Win()
    {
        ended = true;

        if (statusText != null)
            statusText.text = "YOU WIN!\nPress R to Restart";

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!ended) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
