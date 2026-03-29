using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            // שואל את המנהל מה הזמן ומציג אותו
            timerText.text = Mathf.CeilToInt(GameManager.Instance.TimeRemaining).ToString("00");
        }
    }
}