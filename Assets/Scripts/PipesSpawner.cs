using System.Collections;
using UnityEngine;

public class PipesSpawner : MonoBehaviour
{
    [SerializeField] float spawnRate = 1f;
    [SerializeField] GameObject pipePrefab;
    [SerializeField] float maxHeight = 5f;
    [SerializeField] float minHeight = -5f;
    [SerializeField] GameObject Player;
    Player playerScript;

    private void Start() 
    {
        playerScript = Player.GetComponent<Player>();
        StartCoroutine(SpawnPipes());
    }

    IEnumerator SpawnPipes()
    {
        
        for(int i = 0; i < 1000; i++)
        {
            if(playerScript.gameOver) {break;}
            GameObject pipe = Instantiate(pipePrefab , transform.position, Quaternion.identity);
            pipe.transform.position += Vector3.up * Random.Range(minHeight , maxHeight);
            yield return new WaitForSeconds(spawnRate);
        }
    }
}
