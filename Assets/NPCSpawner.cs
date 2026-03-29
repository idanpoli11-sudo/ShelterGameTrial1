using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject npcPrefab;
    public int maxNPCs = 7;
    public float baseSpawnInterval = 2f; // זמן המתנה התחלתי
    public float spawnX = -12f;
    public float spawnY = -2.5f;

    private float timer = 0f;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        timer += Time.deltaTime;

        // ככל שה-Multiplier גדול יותר, זמן ההמתנה קטן יותר!
        float currentInterval = baseSpawnInterval / GameManager.Instance.difficultyMultiplier;

        if (timer >= currentInterval)
        {
            SpawnNPC();
            timer = 0f; // איפוס הטיימר
        }
    }

    private void SpawnNPC()
    {
        int currentCount = GameObject.FindGameObjectsWithTag("NPC").Length;

        if (currentCount < maxNPCs && npcPrefab != null)
        {
            Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);
            GameObject newNPC = Instantiate(npcPrefab, spawnPos, Quaternion.identity);
            
            float randomScale = Random.Range(0.6f, 1.4f);
            newNPC.transform.localScale = new Vector3(randomScale, randomScale, 1);
        }
    }
}