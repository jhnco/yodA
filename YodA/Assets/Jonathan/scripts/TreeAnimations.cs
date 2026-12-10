using UnityEngine;

public class TreeAnimations : MonoBehaviour
{
    Animator anim;
    string currentAnimation;

    public bool isHappy = false;
    public bool bNoLeaf = false;
    [SerializeField] string sad;
    [SerializeField] string happy;
    [SerializeField] string sNoLeaf;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        if(bNoLeaf)
        {
            noLeaf();
        }
        else if (isHappy)
        {
            makeHappy();
        }
        else if(!isHappy)
        {
            makeSad();
        }
    }

    void makeHappy()
    {
        ChangeAnimationState(happy);
    }

    void makeSad()
    {
        ChangeAnimationState(sad);
    }

    public void noLeaf()
    {
        ChangeAnimationState(sNoLeaf);
    }

    public void ChangeAnimationState(string newAnimation)
    {
        if (currentAnimation == newAnimation) return;
        anim.Play(newAnimation);
        currentAnimation = newAnimation;
    }
}
