using UnityEngine;
using UnityEngine.UI;

public class FailGalleryManager : MonoBehaviour
{
    public static FailGalleryManager Instance { get; private set; }

    [Header("UI Settings")]
    public GameObject galleryItemPrefab; // התבנית של התמונה הקטנה
    public Transform galleryContainer;   // ה-FailGallery עצמו (האבא)
    
    private int missedCount = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void AddMissedMessage(Sprite missedSprite)
    {
        missedCount++;
        Debug.Log("Missed! Total fails: " + missedCount);

        // 1. יצירת האייקון בגלריה
        if (galleryItemPrefab != null && galleryContainer != null)
        {
            GameObject newItem = Instantiate(galleryItemPrefab, galleryContainer);
            Image img = newItem.GetComponent<Image>();
            if (img != null) img.sprite = missedSprite;
        }

        // 2. בדיקה אם הגענו ל-3 פסילות
        if (missedCount >= 3)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.ShowGameOver();
        }
        else
        {
            Debug.LogError("GameFlowManager Instance not found! Make sure it's in the scene.");
            Time.timeScale = 0; // Fallback to freeze game if manager is missing
        }
    }
}