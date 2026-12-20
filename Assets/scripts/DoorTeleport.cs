using System.Collections;
using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    public Transform destination; // Вторая дверь
    public GameObject hintText;   // Подсказка [E] (если нужна)
    public Sprite openDoorSprite; // Сюда можно закинуть спрайт открытой двери (если есть в папке)

    private bool isPlayerNear = false;
    private bool isTeleporting = false;
    private Transform playerTransform;
    private Vector3 closedScale;
    private SpriteRenderer sr;
    private Sprite closedDoorSprite;

    void Start()
    {
        if (hintText != null) hintText.SetActive(false);
        closedScale = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) closedDoorSprite = sr.sprite;
    }

    void Update()
    {
        if (isPlayerNear && !isTeleporting && Input.GetKeyDown(KeyCode.E))
        {
            if (destination != null && playerTransform != null)
            {
                StartCoroutine(OpenAndTeleport());
            }
        }
    }

    private IEnumerator OpenAndTeleport()
    {
        isTeleporting = true;

        // 1. Анимация открытия двери (0.25 сек)
        if (sr != null && openDoorSprite != null)
        {
            sr.sprite = openDoorSprite; // Если есть спрайт открытой двери — меняем его
        }
        else
        {
            // Если спрайта нет — красиво распахиваем дверь внутрь (сжимаем по ширине)
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 4f;
                float newX = Mathf.Lerp(closedScale.x, closedScale.x * 0.2f, t);
                transform.localScale = new Vector3(newX, closedScale.y, closedScale.z);
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.15f);

        // 2. Переносим игрока ко второй двери
        playerTransform.position = destination.position + new Vector3(0f, 0.3f, 0f);

        // 3. Анимация закрытия двери обратно
        if (sr != null && openDoorSprite != null)
        {
            sr.sprite = closedDoorSprite;
        }
        else
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 4f;
                float newX = Mathf.Lerp(closedScale.x * 0.2f, closedScale.x, t);
                transform.localScale = new Vector3(newX, closedScale.y, closedScale.z);
                yield return null;
            }
            transform.localScale = closedScale;
        }

        isTeleporting = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            playerTransform = other.transform;
            if (hintText != null) hintText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (hintText != null) hintText.SetActive(false);
        }
    }
}

