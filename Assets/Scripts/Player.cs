using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb2d;
    [SerializeField] float jump = 5f;
    public bool gameOver = false;
    [SerializeField] GameObject gameManager;
    GameManager gameManagerScript;
    
    private void Start() 
    {
        gameManagerScript = gameManager.GetComponent<GameManager>();
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("IsFlying" , true);
    }
    
    void Update()
    {

        if(gameOver) 
        {
            rb2d.gravityScale = 0;
            rb2d.linearVelocity = Vector2.zero;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    void Jump()
    {
        rb2d.linearVelocity = Vector2.up * jump;
        //new Vector2(rb2d.linearVelocityX , jump * Time.deltaTime);
        
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.tag == "Obstacle")
        {
            gameOver = true;
            animator.SetBool("IsFlying" , false);
        }

        if(other.tag == "Scoring")
        {
            gameManagerScript.score++;
        }
    }
}
