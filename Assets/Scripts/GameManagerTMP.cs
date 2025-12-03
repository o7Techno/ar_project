using UnityEngine;
using TMPro;

public class GameManagerTMP : MonoBehaviour
{
    [Header("UI элементы")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text finalScoreText;

    [Header("Настройки игры")]
    public float gameTime = 5f;  // 60 секунд
    public GameObject gameOverPanel;


    private int score = 0;
    private float currentTime;
    private bool isGameActive = true;

    void Start()
    {
        currentTime = gameTime;
        UpdateUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (!isGameActive) return;

        // Таймер
        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver();
        }

        UpdateTimer();
    }

    void UpdateUI()
    {
        UpdateScore();
        UpdateTimer();
    }

    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateTimer()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(currentTime);
            timerText.text = "Time left: " + seconds + "sec";
        }
    }

    public void AddScore(int points)
    {
        if (!isGameActive) return;

        score += points;
        UpdateScore();
    }

    void GameOver()
    {
        isGameActive = false;
        Debug.Log("=== ИГРА ОКОНЧЕНА! Очки: " + score + " ===");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            finalScoreText.text = "Final score: " + score.ToString();
        }
            

        // Отключаем спавнер
        ObjectSpawner spawner = FindObjectOfType<ObjectSpawner>();
        if (spawner != null)
            spawner.enabled = false;
    }

    public void RestartGame()
    {
        Debug.Log("Перезапуск игры!");

        // Сброс значений
        score = 0;
        currentTime = gameTime;
        isGameActive = true;

        // Обновляем UI
        UpdateUI();

        // Скрываем панель Game Over
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Включаем спавнер
        ObjectSpawner spawner = FindObjectOfType<ObjectSpawner>();
        if (spawner != null)
            spawner.enabled = true;

        // Удаляем все объекты
        GameObject[] objects = GameObject.FindGameObjectsWithTag("Catchable");
        foreach (GameObject obj in objects)
        {
            Destroy(obj);
        }

        Debug.Log("Удалено объектов: " + objects.Length);
    }
}