using UnityEngine;

public class DestroyPipes : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.tag == "Obstacle" || other.tag == "Scoring")
        {
            Destroy(other.gameObject);
        }
    }
}
