using UnityEngine;

public class MMbackground : MonoBehaviour
{
    [SerializeField] float scrollingSpeed = 5f;
    Vector2 offset;
    Material myMaterial;
    

    private void Start() 
    {
        
        myMaterial = GetComponent<Renderer>().material;
        offset = new Vector2(scrollingSpeed , 0);
    }

    private void Update() 
    {
        
        myMaterial.mainTextureOffset += offset * Time.deltaTime;
    }
}
