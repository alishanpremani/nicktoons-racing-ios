using UnityEngine;

/// <summary>Original synthesized music and race cues; no source-game audio is used.</summary>
public sealed class RaceAudio : MonoBehaviour
{
    public RaceDirector Director;
    public RacerProgress Player;
    public KartMotor Motor;
    public BoostReserve Boost;
    public ItemHolder Item;

    private const int SampleRate = 22050;
    private AudioSource music;
    private AudioSource effects;
    private AudioSource drift;
    private AudioClip musicClip;
    private AudioClip tickClip;
    private AudioClip goClip;
    private AudioClip lapClip;
    private AudioClip pickupClip;
    private AudioClip itemClip;
    private AudioClip hitClip;
    private AudioClip blockedClip;
    private AudioClip finishClip;
    private AudioClip driftClip;
    private RaceState previousState = RaceState.Menu;
    private int previousCount = -1;
    private int previousLaps;
    private int previousHits;
    private int previousBlocks;
    private float previousStatusRemaining;
    private float previousReceivedHitTime = -100f;
    private float previousPickup = -100f;
    private float previousItemUse = float.NegativeInfinity;
    private bool wasPaused;

    private void Start()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = 0.16f;
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.42f;
        drift = gameObject.AddComponent<AudioSource>();
        drift.playOnAwake = false;
        drift.loop = true;
        drift.spatialBlend = 0f;
        drift.volume = 0f;

        musicClip = MakeMusic();
        tickClip = MakeTone("Countdown Tick", 660f, 0.13f, 0.50f);
        goClip = MakeTone("Race Go", 880f, 0.38f, 0.65f);
        lapClip = MakeTone("Lap Complete", 740f, 0.34f, 0.54f);
        pickupClip = MakeTone("Boost Pickup", 1040f, 0.16f, 0.45f);
        itemClip = MakeTone("Item Fire", 430f, 0.22f, 0.48f);
        hitClip = MakeTone("Weapon Hit", 180f, 0.30f, 0.68f);
        blockedClip = MakeTone("Shield Block", 930f, 0.26f, 0.56f);
        finishClip = MakeTone("Race Finish", 590f, 0.68f, 0.70f);
        driftClip = MakeDriftNoise();
        drift.clip = driftClip;
        drift.Play();
        music.clip = musicClip;
        music.Play();
    }

    private void Update()
    {
        if (Director == null) return;
        bool paused = Time.timeScale < 0.01f;
        if (paused != wasPaused)
        {
            if (paused) { music.Pause(); effects.Pause(); drift.Pause(); }
            else { music.UnPause(); effects.UnPause(); drift.UnPause(); }
            wasPaused = paused;
        }
        if (paused) return;
        drift.volume = Mathf.MoveTowards(drift.volume,
            Director.State == RaceState.Racing && Motor != null && Motor.IsSliding
                ? 0.10f : 0f, Time.deltaTime * 0.65f);

        if (Director.State == RaceState.Countdown)
        {
            int count = Mathf.CeilToInt(Director.CountdownRemaining);
            if (count > 0 && count != previousCount)
            {
                effects.PlayOneShot(tickClip);
                previousCount = count;
            }
        }
        if (previousState == RaceState.Countdown && Director.State == RaceState.Racing)
            effects.PlayOneShot(goClip);
        if (previousState != RaceState.Results && Director.State == RaceState.Results)
        {
            effects.PlayOneShot(finishClip);
            music.volume = 0.09f;
        }
        music.volume = Director.State == RaceState.Menu ? 0.11f :
            Director.State == RaceState.Results ? 0.09f : 0.16f;

        if (Player != null && Player.LapsCompleted > previousLaps)
        {
            if (Director.State != RaceState.Results) effects.PlayOneShot(lapClip);
            previousLaps = Player.LapsCompleted;
        }
        bool receivedHit = Motor != null &&
            Motor.LastHitTime > previousReceivedHitTime;
        bool newStatus = Item != null &&
            Item.StatusRemaining > previousStatusRemaining + 0.25f;
        if (receivedHit || newStatus) effects.PlayOneShot(hitClip);
        if (Motor != null) previousReceivedHitTime = Motor.LastHitTime;
        if (Boost != null && Boost.LastPickupTime > previousPickup)
        {
            effects.PlayOneShot(pickupClip);
            previousPickup = Boost.LastPickupTime;
        }
        if (Item != null)
        {
            if (Item.LastUsedItemTime > previousItemUse)
            {
                effects.PlayOneShot(itemClip);
                previousItemUse = Item.LastUsedItemTime;
            }
            if (Item.SuccessfulWeaponHits > previousHits)
            {
                effects.PlayOneShot(hitClip);
                previousHits = Item.SuccessfulWeaponHits;
            }
            if (Item.BlockedWeaponHits > previousBlocks)
            {
                effects.PlayOneShot(blockedClip);
                previousBlocks = Item.BlockedWeaponHits;
            }
            previousStatusRemaining = Item.StatusRemaining;
        }
        previousState = Director.State;
    }

    private static AudioClip MakeTone(string name, float frequency, float seconds,
        float strength)
    {
        int count = Mathf.CeilToInt(SampleRate * seconds);
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float envelope = Mathf.Exp(-5f * t / seconds);
            float bend = frequency * (1f + 0.14f * (1f - t / seconds));
            samples[i] = strength * envelope *
                (Mathf.Sin(2f * Mathf.PI * bend * t) * 0.75f +
                 Mathf.Sin(2f * Mathf.PI * bend * 2f * t) * 0.25f);
        }
        AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip MakeDriftNoise()
    {
        // A soft tire brush with a low squeal. The old short, bright-noise loop
        // sounded raspy; this longer filtered loop sits beneath the music.
        const int count = SampleRate;
        float[] samples = new float[count];
        float filtered = 0f;
        uint noiseState = 0x6C8E9CF5u;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            noiseState = noiseState * 1664525u + 1013904223u;
            float noise = ((noiseState >> 8) / 16777216f) * 2f - 1f;
            filtered = filtered * 0.85f + noise * 0.15f;
            float brush = filtered * (0.48f + 0.09f *
                Mathf.Sin(2f * Mathf.PI * 3f * t));
            float squeal = Mathf.Sin(2f * Mathf.PI * 290f * t) * 0.07f;
            float loopFade = Mathf.Min(1f, i / 300f, (count - i) / 300f);
            samples[i] = (brush + squeal) * loopFade;
        }
        AudioClip clip = AudioClip.Create("Soft Kart Tire Scrub", count,
            1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip MakeMusic()
    {
        // Four original two-second bars: a simple arcade motif with bass,
        // chiming lead, and a soft beat. Generated once and looped in memory.
        const float seconds = 8f;
        int count = (int)(SampleRate * seconds);
        float[] samples = new float[count];
        float[] melody = { 392f, 494f, 587f, 494f, 440f, 523f, 659f, 523f,
                           392f, 494f, 587f, 784f, 659f, 587f, 523f, 440f };
        float[] roots = { 130.81f, 146.83f, 164.81f, 146.83f };
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            int note = Mathf.FloorToInt(t * 2f) % melody.Length;
            float notePhase = t % 0.5f;
            float leadEnv = Mathf.Exp(-5f * notePhase);
            float lead = Mathf.Sin(2f * Mathf.PI * melody[note] * t) * leadEnv * 0.15f;
            float root = roots[Mathf.FloorToInt(t / 2f) % roots.Length];
            float bass = Mathf.Sin(2f * Mathf.PI * root * t) * 0.12f;
            float beatPhase = t % 0.5f;
            float kick = Mathf.Sin(2f * Mathf.PI * (60f - beatPhase * 45f) * t) *
                Mathf.Exp(-22f * beatPhase) * 0.18f;
            float loopFade = Mathf.Min(1f, t * 20f, (seconds - t) * 20f);
            samples[i] = Mathf.Clamp((lead + bass + kick) * loopFade,
                -0.65f, 0.65f);
        }
        AudioClip clip = AudioClip.Create("Original Prototype Race Loop", count,
            1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        Destroy(musicClip); Destroy(tickClip); Destroy(goClip);
        Destroy(lapClip); Destroy(pickupClip); Destroy(itemClip);
        Destroy(hitClip); Destroy(blockedClip); Destroy(finishClip);
        Destroy(driftClip);
    }
}
