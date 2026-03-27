using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    private Coroutine goodByeRoutine;

    void Start()
    {
        ////InvokeRepeating(nameof(RandomSpawn), 0, 0.1f);
        //goodByeRoutine= StartCoroutine(Goodbye());
        StartCoroutine(SpawnRoutine());
    }
    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
            RandomSpawn();

            yield return new WaitForSeconds(3);
        }
    }
    private void Update()
    {
        if (Time.time > 0)
        {
            if(goodByeRoutine != null)
            {
                StopCoroutine(Goodbye());
            }
            
        }
    }

    IEnumerator Goodbye()
    {
        while (true)
        {
            //yield return new WaitForSeconds(1);
            Debug.Log("Bye" + Time.frameCount + " " + Time.time);
            yield return null;
            yield return Hello();
        }
    }
    IEnumerator Hello()
    {
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
    }

}
