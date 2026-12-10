using UnityEngine;

public class arrowTrigger : MonoBehaviour
{
    LeafPickup leafPickup;
    TreeCollManager treeCollManager;
    [SerializeField] GameObject wall;
    bool wallDest = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        treeCollManager = FindFirstObjectByType<TreeCollManager>();

    }

    // Update is called once per frame
    void Update()
    {
        if(treeCollManager.gaveLeaf)
        {
            if(!wallDest)
            {
                leafPickup = FindFirstObjectByType<LeafPickup>();
                if (leafPickup.collected)
                {
                    GetComponent<SpriteRenderer>().enabled = true;
                    Destroy(wall);
                    wallDest = true;
                }
            }
        }
        
    }
}
