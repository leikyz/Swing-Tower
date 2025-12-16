using UnityEngine;
using System.Collections;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private GameObject indicatorPrefab;

    [SerializeField] private float spawnHeight = 20f;
    [SerializeField] private float warningTime = 2f;
    [SerializeField] private float timeBetweenSpawns = 2f;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private int maxSpawnAttempts = 10;

    private Camera cam;
    public Color[] cubeColors;

    // Get main camera and start spawning loop
    void Start()
    {
        cam = Camera.main;
        StartCoroutine(SpawnLoop());
    }

    // Main loop that controls cube spawning
    public IEnumerator SpawnLoop()
    {
        while (!GameManager.Instance.IsFinished)
        {
            Vector3 targetPosition = Vector3.zero;
            bool validPositionFound = false;

            // Try several times to find a valid ground position
            for (int i = 0; i < maxSpawnAttempts; i++)
            {
                if (GetRandomGroundPosition(out targetPosition))
                {
                    validPositionFound = true;
                    break;
                }
            }

            if (validPositionFound)
            {
                // Show warning indicator before the cube falls
                GameObject indicator = Instantiate(
                    indicatorPrefab,
                    targetPosition + Vector3.up * 0.05f,
                    Quaternion.Euler(90, 0, 0)
                );

                if (indicator != null && cubePrefab != null)
                    indicator.transform.localScale = new Vector3(
                        cubePrefab.transform.localScale.x,
                        cubePrefab.transform.localScale.z,
                        1
                    );

                yield return new WaitForSeconds(warningTime);

                if (indicator != null) Destroy(indicator);

                SpawnFallingCube(targetPosition);

                yield return new WaitForSeconds(timeBetweenSpawns);
            }
            else
            {
                yield return null;
            }
        }
    }

    // Restart spawning (useful on reset or restart)
    public void StartSpawning()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnLoop());
    }

    // Spawn a cube above the ground with a random color
    void SpawnFallingCube(Vector3 groundPos)
    {
        Vector3 spawnPos = new Vector3(groundPos.x, spawnHeight, groundPos.z);
        GameObject cube = Instantiate(cubePrefab, spawnPos, Quaternion.identity);

        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer != null && cubeColors.Length > 0)
        {
            renderer.material.color = cubeColors[Random.Range(0, cubeColors.Length)];
        }
    }

    // Find a valid ground position using a raycast from the camera
    bool GetRandomGroundPosition(out Vector3 hitPosition)
    {
        float randomX = Random.Range(0.1f, 0.9f);
        float randomY = Random.Range(0.1f, 0.9f);

        Ray ray = cam.ViewportPointToRay(new Vector3(randomX, randomY, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            if (hit.collider.CompareTag("Ground"))
            {
                hitPosition = hit.point;
                return true;
            }
        }

        hitPosition = Vector3.zero;
        return false;
    }
}
