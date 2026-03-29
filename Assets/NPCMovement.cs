using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    public float baseSpeed = 3f;
    public float rightBoundary = 8f;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        float currentSpeed = baseSpeed * GameManager.Instance.difficultyMultiplier;
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);

        // כשהדמות יוצאת מהמסך בצד ימין
        if (transform.position.x > rightBoundary)
        {
            // בדיקה: האם יש עדיין "ילד" שנקרא MessageBubble?
            TargetMessage messageScript = GetComponentInChildren<TargetMessage>();
            
            if (messageScript != null)
            {
                // אם מצאנו הודעה - סימן שהשחקן פספס! שולחים את התמונה לגלריה
                Sprite missedSprite = messageScript.GetComponent<SpriteRenderer>().sprite;
                FailGalleryManager.Instance.AddMissedMessage(missedSprite);
            }

            Destroy(gameObject);
        }
    }
}