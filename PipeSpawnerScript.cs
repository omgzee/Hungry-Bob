using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public GameObject worm;
    public float spawnTimer = 5f;
    private float timer;
    public float heightoffset = 10;

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnTimer)
        {
            SpawnPipe();
            timer = 0;
        }
    }

    public void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightoffset;
        float highestPoint = transform.position.y + heightoffset;

        
        Vector3 spawnPos = new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0);
        GameObject newPipe = Instantiate(pipe, spawnPos, transform.rotation);

        
        if (Random.value < 0.3f) 
        {
            Vector3 wormPos = new Vector3(spawnPos.x, spawnPos.y + Random.Range(-2f, 2f), 0);
            Instantiate(worm, wormPos, Quaternion.identity, newPipe.transform);
        }
    }

}
