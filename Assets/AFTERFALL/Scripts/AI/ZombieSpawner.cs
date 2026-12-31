// ZombieSpawner.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// Keeps a limited number of zombies alive. New ones appear at spawn points
// that are far from the player and not on screen.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    // One kind of zombie and how often it appears compared with the others.
    [System.Serializable]
    private class SpawnType
    {
        public ZombieType type;
        [Min(0f)] public float weight = 1f;
    }

    [Header("References")]
    [SerializeField] private ZombieAI zombiePrefab;
    [SerializeField] private SpawnType[] zombieTypes;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Rules")]
    [SerializeField, Min(1)] private int maxAlive = 6;
    [SerializeField, Min(0)] private int startCount = 3;
    [SerializeField] private float spawnInterval = 8f;          // seconds
    [SerializeField] private float minPlayerDistance = 15f;     // metres
    [SerializeField] private float corpseLifetime = 20f;        // seconds
    [SerializeField] private LayerMask viewBlockers = ~0;       // what hides a spawn point

    // The living zombies spawned by this script.
    private readonly List<Health> alive = new List<Health>();
    private float timer;

    private void Start()
    {
        Debug.Log("ZombieSpawner started with " + spawnPoints.Length + " spawn points.", this);
        for (int i = 0; i < Mathf.Min(startCount, maxAlive); i++)
        {
            TrySpawn();
        }
    }

    private void Update()
    {
        if (playerHealth.IsDead) return;

        RemoveDead();

        if (alive.Count >= maxAlive)
        {
            timer = 0f;          // wait a full interval after a zombie dies
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawn();
        }
    }

    // Takes dead zombies off the list and clears their bodies later.
    private void RemoveDead()
    {
        // Backwards, because we remove while looping.
        for (int i = alive.Count - 1; i >= 0; i--)
        {
            if (!alive[i].IsDead) continue;

            Destroy(alive[i].gameObject, corpseLifetime);
            alive.RemoveAt(i);
        }
    }

    private void TrySpawn()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("ZombieSpawner: the Spawn Points list is empty.", this);
            return;
        }

        // Start at a random point, then try the others in order.
        int first = Random.Range(0, spawnPoints.Length);

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Transform point = spawnPoints[(first + i) % spawnPoints.Length];

            if (!IsGoodPoint(point)) continue;

            // Snap onto the NavMesh, otherwise the zombie cannot walk.
            if (!NavMesh.SamplePosition(point.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                Debug.LogWarning(point.name + " skipped: no NavMesh within 2 m.", point);
                continue;
            }

            Quaternion facing = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            // The type is chosen first, because it decides which prefab to use.
            ZombieType type = PickType();
            ZombieAI wanted = type != null && type.Prefab != null ? type.Prefab : zombiePrefab;

            ZombieAI zombie = Instantiate(wanted, hit.position, facing);
            if (type != null) zombie.SetType(type);

            alive.Add(zombie.GetComponent<Health>());
            return;
        }
    }

    // Weighted random: weights 3 and 1 give about 75% and 25%.
    private ZombieType PickType()
    {
        float total = 0f;
        foreach (SpawnType entry in zombieTypes) total += entry.weight;

        float roll = Random.value * total;

        foreach (SpawnType entry in zombieTypes)
        {
            roll -= entry.weight;
            if (roll <= 0f && entry.weight > 0f) return entry.type;
        }

        return null;          // empty list: the prefab's own type is kept
    }

    // Says why a point is refused, so problems show up in the Console.
    private bool IsGoodPoint(Transform point)
    {
        float distance = Vector3.Distance(point.position, playerHealth.transform.position);

        if (distance < minPlayerDistance)
        {
            Debug.Log(point.name + " skipped: " + distance.ToString("F1")
                + " m from the player, minimum is " + minPlayerDistance + ".", point);
            return false;
        }

        // About 1 metre up, roughly the middle of a zombie.
        Vector3 middle = point.position + Vector3.up;

        // Viewport coordinates: 0..1 is on screen, z > 0 is in front of the camera.
        Vector3 view = viewCamera.WorldToViewportPoint(middle);
        bool inFront = view.z > 0f && view.x > 0f && view.x < 1f
            && view.y > 0f && view.y < 1f;

        // A point behind a wall is not visible, even when the camera faces it.
        bool behindWall = Physics.Linecast(viewCamera.transform.position, middle,
            viewBlockers, QueryTriggerInteraction.Ignore);

        if (inFront && !behindWall)
        {
            Debug.Log(point.name + " skipped: the camera can see it.", point);
            return false;
        }

        return true;
    }
}