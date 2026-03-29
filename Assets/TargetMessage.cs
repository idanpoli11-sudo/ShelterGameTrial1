using UnityEngine;
using UnityEngine.EventSystems; // הוספנו את זה

// הוספנו IPointerDownHandler - זו הדרך הכי בטוחה ללחיצות ביוניטי 6
public class TargetMessage : MonoBehaviour, IPointerDownHandler
{
    public Sprite[] messageSprites;
    public float minPopupX = -8f;
    public float maxPopupX = 2f;
    public float animationDuration = 0.5f;

    private SpriteRenderer spriteRenderer;
    private bool isAnimating = false;
    private float animationTimer = 0f;
    private Vector3 targetScale;
    private Vector3 startScale;
    private float myPopupTriggerX;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (messageSprites != null && messageSprites.Length > 0)
        {
            spriteRenderer.sprite = messageSprites[Random.Range(0, messageSprites.Length)];
        }

        myPopupTriggerX = Random.Range(minPopupX, maxPopupX);
        Color c = spriteRenderer.color;
        c.a = 0f;
        spriteRenderer.color = c;

        targetScale = transform.localScale;
        startScale = targetScale * 0.98f;
        transform.localScale = startScale;
    }

    private void Update()
    {
        if (!isAnimating && transform.position.x > myPopupTriggerX)
        {
            if (spriteRenderer.color.a < 1f) isAnimating = true;
        }

        if (isAnimating)
        {
            animationTimer += Time.deltaTime;
            float progress = animationTimer / animationDuration;
            Color c = spriteRenderer.color;
            c.a = Mathf.Lerp(0f, 1f, progress);
            spriteRenderer.color = c;
            transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            if (progress >= 1f) isAnimating = false;
        }
    }

    // זו הפונקציה החדשה שתחליף את OnMouseDown
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Message Clicked!"); // זה יופיע בקונסולה כשנלחץ
        Destroy(gameObject);
    }
}