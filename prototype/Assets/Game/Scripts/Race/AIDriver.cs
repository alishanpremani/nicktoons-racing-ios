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

    // Hard pilots use the same motor limits, fruit and inventory as everyone else.
    private bool Expert => Director && Director.HardRivals && !ResultsOnly && progress && !progress.IsPlayer;
    private Rigidbody body;
    private float stuckTime;
    private float reverseTime;
    private KartPace pace;
    private RacerProgress progress;
    private float nextScan;
    private float lane, targetLane;
    private bool threatened, leading, drifting, onGrid;
    private readonly Collider[] nearby = new Collider[96];
    private readonly float[] costs = new float[5];
    private const float LaneStep = 3f;
    private float itemHeldSince = -1f;

    private void Start()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (Boost == null) Boost = GetComponent<BoostReserve>();
        if (Items == null) Items = GetComponent<ItemHolder>();
        body = GetComponent<Rigidbody>();
        progress = GetComponent<RacerProgress>();
    }

    private void FixedUpdate()
    {
        if (Motor == null || Waypoints == null || Waypoints.Length < 3) return;
        if (ResultsOnly && (Director == null || Director.State != RaceState.Results))
            return;
        if (Director != null && !Director.RaceMotionActive)
        {
            onGrid = Director.State == RaceState.Countdown;
            Motor.SetJumpHeld(false);
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }

        // A forced landing is not a traffic jam. Restart forward after recovery.
        if (Motor.IsFlipping)
        {
            stuckTime = reverseTime = 0f;
            Motor.SetJumpHeld(false);
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }
        bool racing = Director == null || Director.RaceActive;
        if (!pace) pace = GetComponent<KartPace>();
        if (onGrid && racing)
        {
            onGrid = false;
            if (progress)
            {
                nextScan = Time.time + progress.RacerIndex * .014f;
                // A rotating subset of the grid times the green correctly.
                // Leave the weapon selection random stream untouched.
                if (pace && (Expert ? progress.RacerIndex % 4 != 0 : Mathf.Abs(Director.GetInstanceID() + progress.RacerIndex) % 3 == 0))
                    pace.Launch();
            }
        }

        int nearest = FindNearestWaypoint();
        if (nearest < 0) return;

        // Look one marker ahead through tighter bends so the faster AI does
        // not cut across the widened road's inside edge.
        int next = (nearest + 1) % Waypoints.Length;
        int far = (nearest + 2) % Waypoints.Length;
        if (!Waypoints[next] || !Waypoints[far]) return;
        float upcomingBend = Vector3.Angle(Waypoints[next].forward,
            Waypoints[far].forward);
        int targetIndex = upcomingBend > 19f ? next : far;
        Transform target = Waypoints[targetIndex];

        bool canPlan = racing && !Motor.OffTrack && reverseTime <= 0f &&
            Items && Items.FlashRemaining <= 0f && Items.StatusRemaining <= 0f;
        if (canPlan && Time.time >= nextScan)
        {
            ScanLanes(Waypoints[nearest]);
            nextScan = Time.time + (Expert ? .075f : .11f);
        }
        if (!canPlan)
        {
            threatened = false;
            targetLane = 0f;
        }
        if (racing && !ResultsOnly && (!progress || !progress.IsPlayer)) HandleItems();
        lane = Mathf.MoveTowards(lane, targetLane, Time.fixedDeltaTime * (threatened ? 18f : 10f));
        Vector3 offset = target.position + target.right * lane - transform.position;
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
        float targetSpeed = PreferredSpeed *
            Mathf.Lerp(1f, Expert ? .66f : .58f, Mathf.InverseLerp(Expert ? 20f : 15f, 65f, turn));
        targetSpeed *= Mathf.Lerp(1f, 0.72f, blind);
        float horizontalSpeed = body == null ? Motor.SpeedMetersPerSecond :
            new Vector2(body.linearVelocity.x, body.linearVelocity.z).magnitude;

        if (reverseTime > 0f)
        {
            reverseTime -= Time.fixedDeltaTime;
            Motor.SetJumpHeld(false);
            // Back out of contact instead of repeatedly teleporting upward.
            Motor.SetCommand(-Mathf.Sign(angle == 0f ? 1f : angle), 0f, 1f, false,
                true);
            return;
        }

        // Only hold a slide into a sustained bend, never for an evasive
        // lane change. Keeping throttle positive lets the shared motor build
        // charge and release it naturally as the road straightens.
        float bend = Vector3.SignedAngle(Waypoints[nearest].forward, Waypoints[far].forward, Vector3.up);
        drifting = canPlan && !Motor.IsStunned && !threatened && horizontalSpeed > 9f &&
            Motor.DriftTurboLevel == 0 && Mathf.Abs(bend) > (drifting ? 12f : 23f) &&
            steer * Mathf.Sign(bend) > (drifting ? .17f : .29f) && turn < 48f;
        Motor.SetJumpHeld(drifting);
        float paceFactor = pace ? pace.SpeedFactor : 1f;
        bool freeBurst = Motor.DriftTurboLevel > 0 || paceFactor > 1f;
        bool boosting = racing && !freeBurst && !drifting && !Motor.IsSliding &&
                        !Motor.TurboDisabled && !Motor.IsAirborne && !Motor.IsStunned && Boost != null &&
                        turn < 12f && horizontalSpeed > 7f &&
                        horizontalSpeed < targetSpeed * Motor.BoostSpeedMultiplier &&
                        Boost.TrySpend(Time.fixedDeltaTime);
        if (boosting || freeBurst)
            targetSpeed = Mathf.Min(Motor.MaximumHorizontalSpeed, targetSpeed *
                (boosting || Motor.DriftTurboLevel > 0 ? Motor.BoostSpeedMultiplier : paceFactor));
        targetSpeed = Mathf.Min(Motor.MaximumHorizontalSpeed, targetSpeed + Motor.PineappleBonus);
        bool releasing = Motor.IsSliding && Motor.DriftLevel > 0 && turn < 40f;
        // At cruise speed keep throttle engaged. Pulsing it at equality
        // would reset draft charge even when tucked directly behind a rival.
        float throttle = drifting || releasing || horizontalSpeed <= targetSpeed + .03f ? 1f : 0f;
        float brake = !drifting && !releasing && horizontalSpeed > targetSpeed + 2f ? 0.45f : 0f;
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
            return;
        }
        if (Items.IsShuffling)
        {
            itemHeldSince = -1f;
            return;
        }

        if (itemHeldSince < 0f) itemHeldSince = Time.time;
        float heldSeconds = (Time.time - itemHeldSince) * (Expert ? 1.32f : 1f);
        // In front, save protection for an actual threat. Aim a rear
        // weapon down the pursuer's lane before spending it on a lapped kart.
        bool defensive = leading && Items.FlashRemaining <= 0f;
        if (defensive && Items.CanFireBackward)
        {
            if (heldSeconds > .2f && HasRivalBehind(19f, -.91f))
                Items.FireBackward();
            return;
        }
        if (Items.HeldItem == HeldItemKind.Coconut)
        {
            if (heldSeconds > 0.3f && HasRivalAhead(35f, 0.62f))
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
            if (heldSeconds > 0.6f && (!leading || HasRivalAhead(45f, 0.35f)))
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
            if (Items.ShieldRemaining <= 0f &&
                (threatened || (defensive ? HasRivalBehind(6f, -.7f) :
                 HasRivalNearby(14f) || heldSeconds > 5f)))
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
                Director.GetPlace(progress) > 1)
                Items.UseHeldItem();
        }
    }

    // Five candidate lines, centred on the local road tangent. A small
    // commitment cost prevents weaving when two passing lanes are equally good.
    private void ScanLanes(Transform road)
    {
        leading = progress && Director && Director.GetPlace(progress) == 1;
        threatened = false;
        Vector3 origin = transform.position;
        Vector3 right = road.right;
        Vector3 along = road.forward;
        float current = Vector3.Dot(origin - road.position, right);
        bool drafting = pace && pace.DraftFraction > 0f && !pace.DraftBurst;
        bool protectedNow = Items.ShieldRemaining > .3f;
        for (int i = 0; i < costs.Length; i++)
        {
            float line = (i - 2) * LaneStep;
            costs[i] = .14f * Mathf.Abs(line) + .08f * Mathf.Abs(line - targetLane) +
                .035f * Mathf.Abs(line - current);
        }

        // No scene-wide searches. Trigger pickups and live hazards share
        // one bounded query, staggered by kart to spread the physics work.
        int count = Physics.OverlapSphereNonAlloc(origin, 25f, nearby, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            Collider c = nearby[i];
            Vector3 delta = c.transform.position - origin;
            if (Mathf.Abs(delta.y) > 3f) continue;
            delta.y = 0f;
            float distance = Vector3.Dot(delta, along);
            float side = Vector3.Dot(delta, right);
            float line = current + side;
            Rigidbody other = c.attachedRigidbody;
            if (other)
            {
                if (other == body) continue;
                if (other.TryGetComponent<KartMotor>(out _))
                {
                    if (distance < -3f || distance > 16f) continue;
                    float closing = Vector3.Dot(body.linearVelocity - other.linearVelocity, along);
                    if (drafting && distance > 4f + Mathf.Max(0f, closing)*.6f && Mathf.Abs(side) < 2.5f)
                    {
                        Score(line, 2.7f, -3f);
                        continue;
                    }
                    // Commit to passing slower traffic while still clear.
                    // Leave room beside the kart until its nose falls behind.
                    if (distance < 8f || closing > .4f || (pace && pace.DraftBurst))
                        Score(line, 3f, distance < 5f ? 9f : 5f);
                    continue;
                }
                continue;
            }
            if (!c.isTrigger || distance < 1f || distance > 23f || Mathf.Abs(line) > 8f) continue;
            if (c.TryGetComponent<RearStatusHazard>(out _) || c.TryGetComponent<RearPowderHazard>(out _))
            {
                if (protectedNow) continue;
                float width = Mathf.Max(c.bounds.extents.x,c.bounds.extents.z) + 1.15f;
                if (Mathf.Abs(side) < width && distance < 17f) threatened = true;
                Score(line,width,16f);
            }
            else if (distance > 4f && Mathf.Abs(side) < distance * .43f)
            {
                if (!Items.Powered && c.TryGetComponent<PineappleCrate>(out var fruit) && fruit.Available)
                    Score(line, 2.6f, Items.Pineapples >= 8 ? -8f : -5f);
                else if (!Items.Powered && c.TryGetComponent<ScatteredPineapple>(out var drop) && drop.CanCollect(Items))
                    Score(line, 2f, -2.6f);
                else if (Expert && Boost && Boost.Current < Boost.Capacity && c.TryGetComponent<BoostToken>(out var token))
                    Score(line, 2.4f, token.Amount > 1 ? -6f : -2.8f);
                else if (Expert && c.TryGetComponent<TrackBoostPad>(out _))
                    Score(line, 3f, -5f);
                else if (!Items.HasItem && c.TryGetComponent<ItemBox>(out _))
                    Score(line, 2.6f, -4f);
            }
        }
        if (!protectedNow && ProjectileThreat.TryFind(Items, body, out var threat))
        {
            threatened = true;
            Score(current + Vector3.Dot(threat.Miss, right), threat.Radius + 1f, 15f);
        }
        int best = 2;
        for (int i=0; i<costs.Length; i++)
            if (costs[i] < costs[best]) best = i;
        targetLane = (best - 2) * LaneStep;
    }

    private void Score(float center, float radius, float weight)
    {
        for (int i=0; i<costs.Length; i++)
        {
            float separation = Mathf.Abs((i-2)*LaneStep - center);
            costs[i] += weight * Mathf.Clamp01((radius - separation) / 1.5f);
        }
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
            if (target == null || target.HeldItem == HeldItemKind.None || target.ShieldRemaining > 0f) continue;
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
