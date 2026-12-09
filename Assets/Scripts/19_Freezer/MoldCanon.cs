using NUnit.Framework;
using System.Threading;
using UnityEngine;

public class MoldCanon : MonoBehaviour
{
    public int id;
    public float bulletSpeed;
    public bool keepShooting = false;
    public float canonCoolDown, coolDownVariance;
    [SerializeField] float currCoolDown, timer = 0;

    MoldBullet currBullet;

    [SerializeField] Transform shootPos;
    [SerializeField] MoldManager manager;

    [SerializeField] Animator parentAnim;

    Vector2 bulletFiringDir;

    private void Start()
    {
        //parentAnim = transform.GetComponentInParent<Animator>();

        bulletFiringDir = transform.up.normalized;
        
    }

    public void Hit()
    {

    }

    private void FixedUpdate()
    {
        if (keepShooting)
        {
            if (timer < currCoolDown)
                timer += Time.fixedDeltaTime;
            else if (timer > currCoolDown)
                PrepareToFire();
        }

        
    }

    void PrepareToFire()
    {
        timer = 0;
        newCoolDown();

        currBullet = manager.GetMoldBullet();

        parentAnim.SetTrigger("Fire");
    }

    public void FireBullet() // called by animation
    {
        currBullet.gameObject.SetActive(true);
        currBullet.FIRE(shootPos.position, bulletFiringDir, bulletSpeed);
    }

    public void newCoolDown()
    {
        float r = Random.Range(canonCoolDown - coolDownVariance, canonCoolDown + coolDownVariance); ;
        if (r > 1) currCoolDown = r;
        else currCoolDown = 1f;
    }
}
