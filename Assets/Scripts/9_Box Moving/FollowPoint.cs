using UnityEngine;

public class FollowPoint : MonoBehaviour
{
    public bool follow = true;
    [SerializeField] Transform followingTransf;

    private void Start()
    {
        if (followingTransf != null)
            transform.position = followingTransf.position;
    }

    public void SetFollowingTransform(Transform t)
    {
        followingTransf = t;
    }

    private void FixedUpdate()
    {
        if (follow)
            transform.position = followingTransf.position;
    }
}
