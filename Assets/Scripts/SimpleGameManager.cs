using UnityEngine;
using UnityEngine.UI;

public class SimpleGameManager : MonoBehaviour
{
    public Text scoreText;  // Сюда перетащи Text объект
    private int score = 0;

    void Start()
    {
        // Если текстовое поле не назначено в редакторе - найдем автоматически
        if (scoreText == null)
        {
            // Ищем Text на сцене
            scoreText = GameObject.Find("ScoreText")?.GetComponent<Text>();

            if (scoreText == null)
            {
                Debug.LogError("Не найден Text объект с именем ScoreText!");
            }
            else
            {
                Debug.Log("Найден ScoreText: " + scoreText.name);
            }
        }

        UpdateScore();
    }

    // Вызывается когда объект пойман
    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
        Debug.Log("Добавлено очков: " + points + ". Всего: " + score);
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Очки: " + score;
        }
        else
        {
            Debug.LogWarning("scoreText не назначен!");
        }
    }

    // Простой метод для теста
    public void TestAddScore()
    {
        AddScore(10);
    }
}