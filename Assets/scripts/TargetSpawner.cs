using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public float spawnInterval = 2f;
    public Vector3 spawnArea = new Vector3(20, 5, 20);

    void Start()
    {
        InvokeRepeating(nameof(SpawnTarget), 1f, spawnInterval);
    }

    void SpawnTarget()
    {
        Vector3 randomPos = transform.position + new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            Random.Range(0, spawnArea.y),
            Random.Range(-spawnArea.z, spawnArea.z)
        );

        GameObject targetObj = Instantiate(targetPrefab, randomPos, Quaternion.identity);
        Target targetScript = targetObj.GetComponent<Target>();

        // Случайные параметры для мишени
        float randomMass = Random.Range(1f, 5f);
        float randomRadius = Random.Range(0.4f, 1f);
        targetScript.SetParameters(randomMass, randomRadius);

        // Задаём начальную горизонтальную скорость
        Rigidbody rb = targetObj.GetComponent<Rigidbody>();
        rb.linearVelocity = new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));
    }
}
