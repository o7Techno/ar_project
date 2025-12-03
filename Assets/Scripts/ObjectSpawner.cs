using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    public GameObject[] objectPrefabs;  // Префабы
    public float spawnInterval = 2f;    // Интервал
    public float spawnDistance = 2f;    // Дистанция

    [Header("Ссылки")]
    public Camera arCamera;             // AR камера
    public GameManagerTMP gameManager;  // Ссылка на GameManager

    private float timer = 0f;

    void Start()
    {
        Debug.Log("ObjectSpawner запущен!");

        // Автоматически находим камеру если не назначена
        if (arCamera == null)
        {
            arCamera = Camera.main;
            Debug.Log("Найдена камера: " + arCamera.name);
        }

        // Автоматически находим GameManager
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManagerTMP>();
            if (gameManager != null)
            {
                Debug.Log("Найден GameManager: " + gameManager.name);
            }
        }
    }

    void Update()
    {
        if (!enabled) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0f;
        }
    }

    void SpawnObject()
    {
        if (objectPrefabs == null || objectPrefabs.Length == 0)
        {
            Debug.LogError("Нет префабов!");
            return;
        }

        if (arCamera == null)
        {
            Debug.LogError("Нет камеры!");
            return;
        }

        // Выбираем случайный префаб
        GameObject prefab = objectPrefabs[Random.Range(0, objectPrefabs.Length)];

        // Позиция спавна
        Vector3 spawnPosition = arCamera.transform.position +
                               arCamera.transform.forward * spawnDistance +
                               Vector3.up * 1f;

        // Немного случайности
        spawnPosition += new Vector3(
            Random.Range(-0.5f, 0.5f),
            0,
            Random.Range(-0.5f, 0.5f)
        );

        // Создаем объект
        GameObject newObject = Instantiate(prefab, spawnPosition, Random.rotation);

        // Добавляем физику
        Rigidbody rb = newObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(arCamera.transform.forward * 0.5f, ForceMode.Impulse);
            rb.AddTorque(Random.onUnitSphere * 2f, ForceMode.Impulse);
        }

        // Автоуничтожение
        Destroy(newObject, 10f);

        Debug.Log("Создан объект: " + prefab.name);
    }
}