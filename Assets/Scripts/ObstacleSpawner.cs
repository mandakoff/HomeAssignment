using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float spawnDistance = 30f;
    [SerializeField] private float timeBetweenSpawns = 1.5f;
    [SerializeField] private float laneOffset = 2f;

    [Header("Spawn Timing")]
    [SerializeField] private float startSpawnInterval = 1.0f;
    [SerializeField] private float minSpawnInterval = 0.4f;
    [SerializeField] private float spawnAcceleration = 0.02f; 
    // на сколько секунд уменьшаем интервал в секунду

    [Header("Bonuses")]
    [SerializeField] private GameObject[] bonusPrefabs;          // сюда добавим префабы бонусов
    [SerializeField] [Range(0f, 1f)] private float bonusChance = 0.25f; // шанс заспавнить бонус вместо препятствия

    private float timer;
    private float[] lanes;

    private float currentSpawnInterval;
    private float spawnTimer;

    private void Awake()
    {
        lanes = new float[] { -laneOffset, 0f, laneOffset };
    }

    private void Start()
    {
        // если игрок не задан вручную — найдём по тегу Player
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                player = p.transform;
            }
            else
            {
                Debug.LogError("ObstacleSpawner: не найден объект с тегом Player");
            }
        }

        currentSpawnInterval = startSpawnInterval;
        spawnTimer = 0f;
    }

    private void Update()
    {
        // уменьшаем интервал со временем
        currentSpawnInterval -= spawnAcceleration * Time.deltaTime;
        currentSpawnInterval = Mathf.Max(currentSpawnInterval, minSpawnInterval);

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= currentSpawnInterval)
        {
            SpawnSomething(); // у тебя уже есть этот метод
            spawnTimer = 0f;
        }
    }


    private void SpawnSomething()
    {
        if (player == null)
            return;

        // Выбираем линию
        int laneIndex = Random.Range(0, lanes.Length);
        float laneX = lanes[laneIndex];

        Vector3 spawnPos = new Vector3(laneX, 1f, player.position.z + spawnDistance);

        // Решаем: бонус или препятствие
        bool canSpawnBonus = bonusPrefabs != null && bonusPrefabs.Length > 0;
        bool spawnBonus = canSpawnBonus && Random.value < bonusChance;

        if (spawnBonus)
        {
            int bonusIndex = Random.Range(0, bonusPrefabs.Length);
            Instantiate(bonusPrefabs[bonusIndex], spawnPos, Quaternion.identity);
        }
        else
        {
            if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
                return;

            int prefabIndex = Random.Range(0, obstaclePrefabs.Length);
            Instantiate(obstaclePrefabs[prefabIndex], spawnPos, Quaternion.identity);
        }
    }
}
