using UnityEngine;

public class CatchController : MonoBehaviour
{
    [Header("Настройки")]
    public AudioClip catchSound;

    [Header("Ссылки")]
    public GameManagerTMP gameManager;  // Ссылка на GameManager

    private AudioSource audioSource;

    void Start()
    {
        // AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Автоматически находим GameManager
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManagerTMP>();
            if (gameManager != null)
            {
                Debug.Log("Найден GameManager в CatchController");
            }
        }
    }

    void Update()
    {
        // Для мобильных
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TryCatchObject(Input.GetTouch(0).position);
        }

        // Для редактора
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TryCatchObject(Input.mousePosition);
        }
#endif
    }

    void TryCatchObject(Vector2 screenPosition)
    {
        Camera cam = GetComponent<Camera>();
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 20f))
        {
            if (hit.collider.CompareTag("Catchable"))
            {
                CatchObject(hit.collider.gameObject);
            }
        }
    }

    void CatchObject(GameObject obj)
    {
        // Звук
        if (catchSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(catchSound);
        }

        // Добавляем очки
        if (gameManager != null)
        {
            gameManager.AddScore(10);
            Debug.Log("Пойман объект! +10 очков");
        }
        else
        {
            Debug.Log("Пойман объект! (GameManager не найден)");
        }

        // Уничтожаем
        Destroy(obj);
    }
}