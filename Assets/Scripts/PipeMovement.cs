using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    Vector3 movement;
    
    Player playerScript;

    private void Start() {
        playerScript = FindAnyObjectByType<Player>();
    }

    
    private void Update() 
    {
        Move();
    }

    void Move()
    {
        if(playerScript.gameOver)
        {
            
            movement = Vector3.zero;
        }
        else{
        movement = new Vector3(-movementSpeed , 0,0);
        }
        transform.Translate(movement * Time.deltaTime);
    }
}
