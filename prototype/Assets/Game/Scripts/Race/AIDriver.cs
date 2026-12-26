using UnityEngine;

/// <summary>Follows the shared route using the same kart motor as the player.</summary>
public sealed class AIDriver : MonoBehaviour
{
    public KartMotor Motor;
    public RaceDirector Director;
    public BoostReserve Boost;
    public ItemHolder Items;
    public Transform[] Waypoints;
    public float PreferredSpeed = 19.47f;
    public float WaypointReachDistance = 7f;
    public bool ResultsOnly;

    private Rigidbody body;
    private float stuckTime;
    private float reverseTime;
    private float nextItemSearch;
    private float itemHeldSince = -1f;
    private ItemBox targetItemBox;

    private void Start()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (Boost == null) Boost = GetComponent<BoostReserve>();
        if (Items == null) Items = GetComponent<ItemHolder>();
        body = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (Motor == null || Waypoints == null || Waypoints.Length < 3) return;
        if (ResultsOnly && (Director == null || Director.State != RaceState.Results))
            return;
        if (Director != null && !Director.RaceMotionActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }

        // A forced landing is not a traffic jam. Restart forward after recovery.
        if (Motor.IsFlipping)
        {
            stuckTime = reverseTime = 0f;
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }
        if (Director == null || Director.RaceActive) HandleItems();

        int nearest = FindNearestWaypoint();
        if (nearest < 0) return;

        // Look one marker ahead through tighter bends so the faster AI does
        // not cut across the widened road's inside edge.
        int next = (nearest + 1) % Waypoints.Length;
        int far = (nearest + 2) % Waypoints.Length;
        float upcomingBend = Vector3.Angle(Waypoints[next].forward,
            Waypoints[far].forward);
        int targetIndex = upcomingBend > 19f ? next : far;
        Transform target = Waypoints[targetIndex];
        if (target == null) return;
        Vector3 offset = target.position - transform.position;
        // Pull into an available item lane when the box is just ahead. The
        // normal route remains authoritative after pickup or a missed box.
        if ((Director == null || Director.RaceActive) &&
            Items != null && Items.FlashRemaining <= 0f &&
            !Items.HasItem && targetItemBox != null &&
            targetItemBox.isActiveAndEnabled &&
            targetItemBox.GetComponent<Collider>().enabled)
        {
            Vector3 toBox = targetItemBox.transform.position - transform.position;
            toBox.y = 0f;
            if (toBox.sqrMagnitude < 24f * 24f &&
                Vector3.Dot(transform.forward, toBox.normalized) > 0.25f)
                offset = toBox;
        }
        offset.y = 0f;
        if (offset.sqrMagnitude < 0.01f) return;

        float angle = Vector3.SignedAngle(transform.forward, offset.normalized, Vector3.up);
        float steer = Mathf.Clamp(angle / 35f, -1f, 1f);
        // A flashed AI loses route guidance for 0.25 seconds, then regains
        // it gradually over three. Wobble is deterministic and bounded.
        float blind = Items == null ? 0f :
            Mathf.Max(Mathf.Clamp01(Items.FlashRemaining / 3f),
                .28f * Mathf.Clamp01(Items.PowderFogRemaining / 2f));
        if (blind > 0f)
        {
            float wander = Mathf.Sin(Time.time * 3.7f + GetInstanceID() * 0.1f) *
                0.8f;
            steer = Mathf.Lerp(steer, wander, blind);
        }
        float turn = Mathf.Abs(angle);
        float targetSpeed = (PreferredSpeed + Motor.PineappleBonus) *
            Mathf.Lerp(1f, 0.58f, Mathf.InverseLerp(15f, 65f, turn));
        targetSpeed *= Mathf.Lerp(1f, 0.72f, blind);
        float horizontalSpeed = body == null ? Motor.SpeedMetersPerSecond :
            new Vector2(body.linearVelocity.x, body.linearVelocity.z).magnitude;

        if (reverseTime > 0f)
        {
            reverseTime -= Time.fixedDeltaTime;
            // Back out of contact instead of repeatedly teleporting upward.
            Motor.SetCommand(-Mathf.Sign(angle == 0f ? 1f : angle), 0f, 1f, false,
                true);
            return;
        }

        bool boosting = (Director == null || Director.RaceActive) &&
                        !Motor.TurboDisabled && !Motor.IsStunned && Boost != null && turn < 12f && horizontalSpeed > 7f &&
                        horizontalSpeed < targetSpeed * Motor.BoostSpeedMultiplier &&
                        Boost.TrySpend(Time.fixedDeltaTime);
        if (boosting)
            targetSpeed = Mathf.Min(Motor.MaximumHorizontalSpeed,
                targetSpeed * Motor.BoostSpeedMultiplier);
        float throttle = horizontalSpeed < targetSpeed ? 1f : 0f;
        float brake = horizontalSpeed > targetSpeed + 2f ? 0.45f : 0f;
        Motor.SetCommand(steer, throttle, brake, boosting);

        if (horizontalSpeed < 0.75f && throttle > 0f) stuckTime += Time.fixedDeltaTime;
        else stuckTime = Mathf.Max(0f, stuckTime - 2f * Time.fixedDeltaTime);

        if (stuckTime > 2f)
        {
            reverseTime = 0.8f;
            stuckTime = 0f;
        }
    }

    private void HandleItems()
    {
        if (Items == null) return;
        if (!Items.HasItem)
        {
            itemHeldSince = -1f;
            if (Time.time >= nextItemSearch)
            {
                targetItemBox = FindUpcomingItemBox();
                nextItemSearch = Time.time + 0.35f;
            }
            return;
        }

        targetItemBox = null;
        if (itemHeldSince < 0f) itemHeldSince = Time.time;
        float heldSeconds = Time.time - itemHeldSince;
        bool rivalClose = HasRivalAhead(35f, 0.62f);
        if (Items.HeldItem == HeldItemKind.Coconut)
        {
            if (rivalClose && heldSeconds > 0.3f)
                Items.UseHeldItem();
            else if (heldSeconds > 1.5f && HasRivalBehind(25f, -0.66f))
                Items.UseHeldItem(true);
        }
        else if (Items.HeldItem == HeldItemKind.Bubble)
        {
            if (heldSeconds > 0.45f && HasRivalAhead(30f, 0.72f))
                Items.UseHeldItem();
            else if (heldSeconds > 1.5f && HasRivalBehind(24f, -0.72f))
                Items.UseHeldItem(true);
        }
        else if (Items.HeldItem == HeldItemKind.Jellyfish)
        {
            if (heldSeconds > 0.6f && HasRivalAhead(45f, 0.35f))
                Items.UseHeldItem();
            else if (heldSeconds > 1.5f && HasRivalBehind(24f, -0.92f))
                Items.FireBackward();
        }
        else if (Items.HeldItem == HeldItemKind.Powder)
        {
            if (heldSeconds > 0.6f && HasRivalBehind(17f, -0.35f))
                Items.UseHeldItem();
        }
        else if (Items.HeldItem == HeldItemKind.Shield)
        {
            if (HasRivalNearby(14f) || heldSeconds > 5f)
                Items.UseHeldItem();
        }
        else if (Items.HeldItem == HeldItemKind.Crouton)
        {
            if (heldSeconds > 0.5f && HasRivalAhead(28f, 0.4f))
                Items.UseHeldItem();
            else if (heldSeconds > 1.5f && HasRivalBehind(24f, -0.4f))
                Items.UseHeldItem(true);
        }
        else if (Items.HeldItem == HeldItemKind.Trashcan ||
                 Items.HeldItem == HeldItemKind.GrittyLitter ||
                 Items.HeldItem == HeldItemKind.Goooze)
        {
            if (heldSeconds > 0.5f && HasRivalBehind(18f, -0.3f))
                Items.UseHeldItem();
        }
        else if (Items.HeldItem == HeldItemKind.TotemMagic)
        {
            if (heldSeconds > 0.5f && HasRivalWithItem(float.PositiveInfinity))
                Items.UseHeldItem();
        }
        else if (Items.HeldItem == HeldItemKind.CameraFlash ||
                 Items.HeldItem == HeldItemKind.Stumpy)
        {
            if (heldSeconds > 1f && HasRivalNearby(45f))
                Items.UseHeldItem();
        }
        else if (Items.HeldItem == HeldItemKind.TimeMachine)
        {
            if (heldSeconds > 0.8f && Director != null &&
                Director.GetPlace(GetComponent<RacerProgress>()) > 1)
                Items.UseHeldItem();
        }
    }

    private ItemBox FindUpcomingItemBox()
    {
        ItemBox nearest = null;
        float best = 24f * 24f;
        foreach (ItemBox box in FindObjectsByType<ItemBox>(FindObjectsSortMode.None))
        {
            if (!box.isActiveAndEnabled || !box.GetComponent<Collider>().enabled) continue;
            Vector3 offset = box.transform.position - transform.position;
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            if (distance >= best || distance < 1f) continue;
            if (Vector3.Dot(transform.forward, offset.normalized) < 0.5f) continue;
            nearest = box;
            best = distance;
        }
        return nearest;
    }

    private bool HasRivalAhead(float range, float forwardDot)
    {
        if (Director == null || Director.Racers == null) return false;
        foreach (RacerProgress racer in Director.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            Vector3 offset = racer.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > range * range || offset.sqrMagnitude < 0.01f) continue;
            if (Vector3.Dot(transform.forward, offset.normalized) >= forwardDot) return true;
        }
        return false;
    }

    private bool HasRivalNearby(float range)
    {
        if (Director == null || Director.Racers == null) return false;
        foreach (RacerProgress racer in Director.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            Vector3 offset = racer.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude < range * range) return true;
        }
        return false;
    }

    private bool HasRivalWithItem(float range)
    {
        if (Director == null || Director.Racers == null) return false;
        foreach (RacerProgress racer in Director.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            ItemHolder target = racer.GetComponent<ItemHolder>();
            if (target == null || !target.HasItem || target.ShieldRemaining > 0f) continue;
            Vector3 offset = target.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude < range * range) return true;
        }
        return false;
    }

    private bool HasRivalBehind(float range, float backwardDot)
    {
        if (Director == null || Director.Racers == null) return false;
        foreach (RacerProgress racer in Director.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            Vector3 offset = racer.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > range * range || offset.sqrMagnitude < 0.01f) continue;
            if (Vector3.Dot(transform.forward, offset.normalized) <= backwardDot) return true;
        }
        return false;
    }

    private int FindNearestWaypoint()
    {
        int nearest = -1;
        float best = float.PositiveInfinity;
        for (int i = 0; i < Waypoints.Length; i++)
        {
            Transform marker = Waypoints[i];
            if (marker == null) continue;
            Vector3 delta = marker.position - transform.position;
            delta.y = 0f;
            float distance = delta.sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            nearest = i;
        }
        return nearest;
    }
}
