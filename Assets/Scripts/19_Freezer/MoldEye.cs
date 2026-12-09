using UnityEngine;
using UnityEngine.UIElements;

public class MoldEye : MonoBehaviour
{
    public int id;
    public int health = 4;

    bool finishedBlinkAnim = false;

    [SerializeField] MoldManager manager;

    public float hitShrinkDurr = 0.4f;
    float shrinkTimer = 0, blinkTimer = 0;

    Animator anim;

    enum EyeState
    {
        idle,
        hit,
        dying,
        dead
    } [SerializeField] EyeState state;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if (state == EyeState.hit)
        {
            if (shrinkTimer < hitShrinkDurr)
            {
                shrinkTimer += Time.fixedDeltaTime;
            }
            else
            {
                state = EyeState.idle;
                shrinkTimer = 0;
                GrowNormalSize();
            }
        }
    }


    public void Hit()
    {
        if (state == EyeState.dying || state == EyeState.dead)
            return;

        if (state == EyeState.idle || state == EyeState.hit)
        {
            health--;

            if (state == EyeState.idle)
                anim.SetTrigger("Blink");
            else
                anim.SetTrigger("BlinkAgain");

            if (health <= 0)
            {
                health = 0;
                Die();
            }
            else
            {
                state = EyeState.hit;
                shrinkTimer = 0;
                GrowSmaller();
            }
        }

        
    }

    void Die()
    {
        state = EyeState.dying;
        manager.EyeDied(id);

        GrowNormalSize();
        anim.SetTrigger("Die");
    }

    void EndOfDeathAnimation()
    {
        state = EyeState.dead;
        manager.DeactivateEye(id);
    }

    void EndOfBlinkAnimation()
    {
        state = EyeState.idle;
        anim.ResetTrigger("Blink");
    }

    void GrowSmaller()
    {
        transform.localScale = transform.localScale * 0.9f; // will grow even smaller if hit multiple times in a row
    }

    void GrowNormalSize()
    {
        transform.localScale = Vector3.one;
    }
}
