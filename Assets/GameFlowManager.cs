using UnityEngine;
using UnityEngine.SceneManagement; // חשוב מאוד בשביל להתחיל מחדש

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject startMenu;
    public GameObject gameOverMenu;

    private void Awake()
    {
        Instance = this;
        
        // בתחילת המשחק: הכל קפוא, מסך התחלה דלוק
        Time.timeScale = 0; 
        startMenu.SetActive(true);
        gameOverMenu.SetActive(false);
    }

    // הפונקציה שתופעל כשלוחצים על "התחל משחק"
    public void StartGame()
    {
        startMenu.SetActive(false);
        Time.timeScale = 1; // המשחק מתחיל לרוץ
    }

    // הפונקציה שתופעל כשיש 3 פסילות
    public void ShowGameOver()
    {
        gameOverMenu.SetActive(true);
        Time.timeScale = 0; // מקפיא את המשחק
    }

    // הפונקציה שתופעל כשלוחצים על "נסה שוב"
    public void RestartGame()
    {
        Time.timeScale = 1; // מחזיר את הזמן למהירות רגילה
        // טוען מחדש את הסצנה הנוכחית מהתחלה
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}