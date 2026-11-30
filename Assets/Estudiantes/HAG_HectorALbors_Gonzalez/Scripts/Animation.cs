using UnityEngine;

public class Animation : MonoBehaviour
{
    public Animator animator;
    void Start()
    {
        animator.speed = 0;
    }

    // Update is called once per frame
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            animator.speed = 2;
            animator.Play("Anim2", 0, 0);

        }
    }
}
