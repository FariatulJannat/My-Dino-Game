using UnityEngine;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnableObject
    {
        public GameObject prefab;
        [Range(0f, 1f)]
        public float spawnChance;
    }

    public SpawnableObject[] objects;
    public float minSpawnRate = 1f;
    public float maxSpawnRate = 2f;

    private void OnEnable()
    {
        Invoke(nameof(Spawn), Random.Range(minSpawnRate, maxSpawnRate));
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Spawn()
    {
        if (objects == null || objects.Length == 0)
        {
            Debug.LogWarning("Spawner has no objects assigned.");
            return;
        }

        float totalChance = 0f;
        foreach (var obj in objects)
            totalChance += obj.spawnChance;

        if (totalChance <= 0f)
        {
            Debug.LogWarning("Spawner has no spawnChance values greater than zero.");
            return;
        }

        float spawnChance = Random.Range(0f, totalChance);

        foreach (var obj in objects)
        {
            if (spawnChance < obj.spawnChance)
            {
                if (obj.prefab != null)
                {
                    GameObject obstacle = Instantiate(obj.prefab, transform.position, Quaternion.identity);
                    obstacle.transform.SetParent(transform.parent);
                }
                break;
            }
            spawnChance -= obj.spawnChance;
        }

        Invoke(nameof(Spawn), Random.Range(minSpawnRate, maxSpawnRate));
    }
}