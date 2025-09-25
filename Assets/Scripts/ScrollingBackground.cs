using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] float scrollingSpeed = 5f;
    Vector2 offset;
    Material myMaterial;
    [SerializeField] GameObject Player;
    Player playerScript;

    private void Start() 
    {
        playerScript = Player.GetComponent<Player>();
        myMaterial = GetComponent<Renderer>().material;
        offset = new Vector2(scrollingSpeed , 0);
    }

    private void Update() 
    {
        if(playerScript.gameOver)
        {
            return;
        }
        myMaterial.mainTextureOffset += offset * Time.deltaTime;
    }
}
