using UnityEngine;

// A forward shot can collect on the driver's behalf. Keeping the eligibility
// check live stops ricochets returned by a shield from crediting the wrong kart.
public sealed class ProjectilePickup : MonoBehaviour
{
    private Component shot;
    public static void Attach(Component projectile)
    {
        projectile.gameObject.AddComponent<ProjectilePickup>().shot = projectile;
    }

    public static ItemHolder Collector(Collider other)
    {
        var driver = other.GetComponentInParent<ItemHolder>();
        if (driver) return driver;
        if (!other.TryGetComponent<ProjectilePickup>(out var link) || !link.shot) return null;
        var owner = link.shot switch
        {
            CoconutProjectile c when c.CanCollectPickups => c.Owner,
            BubbleProjectile b when b.CanCollectPickups => b.Owner,
            JellyfishProjectile j when j.CanCollectPickups => j.Owner,
            _ => null
        };
        return owner && owner.isActiveAndEnabled && owner.TryGetComponent<RacerProgress>(out var progress)
            && progress.Director && progress.Director.RaceActive && !progress.Finished ? owner : null;
    }
}
