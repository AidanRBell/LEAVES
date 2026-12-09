using UnityEngine;

public class MoldCanonParent : MonoBehaviour
{
    [SerializeField] MoldCanon child;

    void TellCanonChildToFire()
    {
        child.FireBullet();
    }
}
