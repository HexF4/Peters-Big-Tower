using System.Collections;
using UnityEngine;

// Spawns waves of enemies. Each wave has more enemies than the last.
// If no enemy prefab is set it makes a plain red capsule so you can test right away.
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    [Tooltip("Where enemies appear. If empty, they spawn on a circle around this object.")]
    public Transform[] spawnPoints;
    public float spawnRadius = 25f;

    public int firstWaveSize = 3;
    public int extraPerWave = 2;
    public float timeBetweenSpawns = 0.75f;
    public float timeBetweenWaves = 15f;
    public float firstWaveDelay = 10f;
    [Tooltip("Enemy health goes up by this much each wave.")]
    public float healthPerWave = 10f;
    public float coinsPerKill = 5f;

    public int CurrentWave { get; private set; }

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        yield return new WaitForSeconds(firstWaveDelay);

        while (Core.Instance != null && !Core.Instance.Health.IsDead)
        {
            CurrentWave++;
            int count = firstWaveSize + extraPerWave * (CurrentWave - 1);
            Debug.Log($"Wave {CurrentWave}: {count} enemies");

            for (int i = 0; i < count; i++)
            {
                SpawnOne();
                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            // Wait for the wave to be cleared, then the break.
            while (Enemy.All.Count > 0) yield return null;
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnOne()
    {
        Vector3 pos;
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            pos = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        }
        else
        {
            Vector2 c = Random.insideUnitCircle.normalized * spawnRadius;
            pos = transform.position + new Vector3(c.x, 1f, c.y);
        }

        GameObject go = enemyPrefab != null
            ? Instantiate(enemyPrefab, pos, Quaternion.identity)
            : MakeDefaultEnemy(pos);

        var health = go.GetComponent<Health>();
        if (health == null) health = go.AddComponent<Health>();
        health.SetMaxHealth(health.maxHealth + healthPerWave * (CurrentWave - 1));
        if (health.coinReward <= 0f) health.coinReward = coinsPerKill;

        if (go.GetComponent<Enemy>() == null) go.AddComponent<Enemy>();
    }

    GameObject MakeDefaultEnemy(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Enemy";
        go.transform.position = pos;
        var rend = go.GetComponent<Renderer>();
        rend.material.color = new Color(0.85f, 0.15f, 0.15f);
        var h = go.AddComponent<Health>();
        h.SetMaxHealth(30f);
        return go;
    }
}
