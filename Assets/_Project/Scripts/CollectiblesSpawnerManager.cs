using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;

public class CollectiblesSpawnerManager : MonoBehaviour
{
    [Serializable]
    public class FixedSpawnEntry
    {
        [Tooltip("Точка спавна ресурса")]
        public Transform point;

        [Tooltip("Какой именно ресурс вырастет в этой точке")]
        public List<CollectibleItemData> itemsData;
    }

    //[Serializable]
    //public class BushSpawnEntry
    //{
    //    [Tooltip("Точка на кусте, расставленная вручную")]
    //    public Transform point;

    //    [Tooltip("Какой именно предмет вырастет в этой точке")]
    //    public List<CollectibleItemData> itemsData;
    //}

    //[Serializable]
    //public class BoulderSpawnEntry
    //{
    //    [Tooltip("Точка на валуне, расставленная вручную")]
    //    public Transform point;

    //    [Tooltip("Какой именно предмет вырастет в этой точке")]
    //    public List<CollectibleItemData> itemsData;
    //}

    //[Serializable]
    //public class UnderTreesSpawnEntry
    //{
    //    [Tooltip("Точка под деревом, расставленная вручную")]
    //    public Transform point;

    //    [Tooltip("Какой именно предмет вырастет в этой точке")]
    //    public List<CollectibleItemData> itemsData;
    //}


    [Header("Спавн НА ДЕРЕВЬЯХ")]
    [Tooltip("Префаб для объектов на дереве")]
    public Collectible treeCollectiblePrefab;

    [Tooltip("Точка + конкретный предмет")]
    public List<FixedSpawnEntry> treeSpawnEntries = new List<FixedSpawnEntry>();

    [Header("Спавн НА КУСТАХ")]
    [Tooltip("Префаб для объектов на кусте")]
    public Collectible bushCollectiblePrefab;

    [Tooltip("Точка + конкретный предмет")]
    public List<FixedSpawnEntry> bushSpawnEntries = new List<FixedSpawnEntry>();

    [Header("Спавн НА ВАЛУНЕ")]
    [Tooltip("Префаб для объектов на валуне")]
    public Collectible boulderCollectiblePrefab;

    [Tooltip("Точка + конкретный предмет")]
    public List<FixedSpawnEntry> boulderSpawnEntries = new List<FixedSpawnEntry>();

    [Header("Спавн ПОД ДЕРЕВЬЯМИ")]
    [Tooltip("Префаб для объектов под деревьями")]
    public Collectible underTreesCollectiblePrefab;

    [Tooltip("Точка + конкретный предмет")]
    public List<FixedSpawnEntry> underTreesSpawnEntries = new List<FixedSpawnEntry>();



    [Header("Спавн НА ЗЕМЛЕ")]
    [Tooltip("Триггер, очерчивающий область спавна НА ЗЕМЛЕ (за исключением зон под деревьями)")]
    public PolygonCollider2D grassSpawnZone;
    [Tooltip("Файлы ItemData ресурсов, спавнящихся на земле")]
    public List<CollectibleItemData> grassItemPool = new List<CollectibleItemData>();
    [Tooltip("Сколько предметов на земле нужно заспавнить")]
    public int grassSpawnCount = 10;


    [Header("Спавн НА ПОБЕРЕЖЬЕ")]
    [Tooltip("Триггер, очерчивающий область спавна НА ПОБЕРЕЖЬЕ")]
    public PolygonCollider2D lakeShoreSpawnZone;
    [Tooltip("Файлы ItemData ресурсов, спавнящихся на побережье")]
    public List<CollectibleItemData> lakeShoreItemPool = new List<CollectibleItemData>();
    [Tooltip("Сколько предметов на побережье нужно заспавнить")]
    public int lakeShoreSpawnCount = 2;



    [Header("Слои препятствий и собираемых ресурсов")]
    [Tooltip("Слой деревьев, камней и прочих препятствий")]
    public LayerMask obstacleLayer;
    [Tooltip("Слой, на котором находятся префабы ресурсов (чтобы они не спавнились друг на друге)")]
    public LayerMask collectiblesLayer;



    [Header("Префаб собираемого ресурса для случайного спавна на земле и на побережье")]
    [Tooltip("Префаб с компонентом Collectible.cs")]
    public Collectible groundPrefab;

    [Tooltip("Радиус проверки свободности точки (чуть больше коллайдера предмета)")]
    public float spawnCheckRadius = 1.5f;


    [Header("Максимальное число попыток спавна")]
    [Tooltip("Необходимо для защиты от зацикливания")]
    public int maxSpawnAttempt = 50;


    private void Start()
    {
        SpawnAllCollectibles();
    }

    public void SpawnAllCollectibles()
    {
        SpawnGroundCollectibles(grassSpawnZone, grassItemPool, grassSpawnCount);
        SpawnGroundCollectibles(lakeShoreSpawnZone, lakeShoreItemPool, lakeShoreSpawnCount);
        SpawnFixedCollectibles(treeCollectiblePrefab, treeSpawnEntries);
        SpawnFixedCollectibles(bushCollectiblePrefab, bushSpawnEntries);
        Debug.Log("Ресурсы заспавнены.");
    }

    private void SpawnGroundCollectibles(
        PolygonCollider2D spawnZone,
        List<CollectibleItemData> itemPool,
        int spawnCount
    )
    {
        if (spawnZone == null || groundPrefab == null || itemPool.Count == 0)
        {
            Debug.LogWarning("Спавнер земли не настроен: нет зоны, префаба или пула ItemData.");
            return;
        }

        Bounds bounds = spawnZone.bounds;
        int spawnedCount = 0;
        int attempts = 0;

        while (spawnedCount < spawnCount && attempts < maxSpawnAttempt)
        {
            attempts++;
            Vector2 candidate = new Vector2(
                UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
                UnityEngine.Random.Range(bounds.min.y, bounds.max.y)
            );

            // Попытка спавна в допустимой зоне спавна
            if (!spawnZone.OverlapPoint(candidate)) continue;

            // Не спавним внутри деревьев и камней
            if (Physics2D.OverlapCircle(candidate, spawnCheckRadius, obstacleLayer) != null) continue;

            // Не спавним поверх уже созданного ресурса
            if (Physics2D.OverlapCircle(candidate, spawnCheckRadius, collectiblesLayer) != null) continue;

            CollectibleItemData chosen = itemPool[UnityEngine.Random.Range(0, itemPool.Count)];
            Collectible spawned = Instantiate(groundPrefab, candidate, Quaternion.identity, transform);
            spawned.SetItemData(chosen);

            spawnedCount++;
        }

        if (spawnedCount < spawnCount)
        {
            Debug.LogWarning($"Заспавнено {spawnedCount} из {spawnCount}. " +
                             "Зона мала или слишком занята. Попробуй увеличить maxSpawnAttempts или зону.");
        }
    }

    private void SpawnFixedCollectibles(
        Collectible collectiblePrefab,
        List<FixedSpawnEntry> spawnEntries
    )
    {
        if (collectiblePrefab == null || spawnEntries.Count == 0) return;

        foreach (var entry in spawnEntries)
        {
            if (entry.point == null || entry.itemsData == null) continue;

            // Берем случайный ресурс из допустимых для спавна в этой конкретной точке entry.point
            CollectibleItemData chosen = entry.itemsData[UnityEngine.Random.Range(0, entry.itemsData.Count)];

            foreach (var itemData in entry.itemsData)
            {
                if (itemData == null) continue;

                Collectible spawned = Instantiate(
                    collectiblePrefab,
                    entry.point.position,
                    entry.point.rotation,
                    transform
                );

                spawned.SetItemData(chosen);
            }
        }
    }

    //private void OnDrawGizmosSelected()
    //{
    //    if (spawnZone != null)
    //    {
    //        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
    //        Gizmos.DrawWireCube(spawnZone.bounds.center, spawnZone.bounds.size);
    //    }

    //    Gizmos.color = Color.magenta;
    //    foreach (var entry in fixedSpawnEntries)
    //    {
    //        if (entry.point != null)
    //            Gizmos.DrawWireSphere(entry.point.position, 0.15f);
    //    }
    //}
}
