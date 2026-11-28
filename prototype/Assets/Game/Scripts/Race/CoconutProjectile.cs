using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float HitDuration = 0.9f;
    public float Lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, Lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ItemHolder target = collision.collider.GetComponentInParent<ItemHolder>();
        if (target == Owner) return;
        if (target != null) target.TryApplyHit(HitDuration);
        Destroy(gameObject);
    }
}
