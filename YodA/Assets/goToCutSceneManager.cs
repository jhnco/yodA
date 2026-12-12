using UnityEngine;
using UnityEngine.SceneManagement;


public class goToCutSceneManager : MonoBehaviour
{
    PlayerMovement PlayerMovement;
    [SerializeField] GameObject black;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        PlayerMovement = FindFirstObjectByType<PlayerMovement>();
        PlayerMovement.canMove = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        
        if(other.gameObject.tag == "Player")
        {
            black.GetComponent<SpriteRenderer>().enabled = true;
            Invoke("SwitchScene", 1f);
        }
    }

    private void SwitchScene()
    {
        SceneManager.LoadScene(7);
    }
}
