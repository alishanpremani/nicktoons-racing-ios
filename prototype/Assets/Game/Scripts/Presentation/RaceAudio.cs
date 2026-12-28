using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Private-prototype music playlist and original race cues.</summary>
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
    private AudioSource reaction;
    private AudioSource drift;
    private KartEngines engines;
    private AudioClip musicClip;
    private bool ownsMusicClip;
    private AudioClip[] raceSongs;
    private AudioClip pendingMusic;
    private bool pendingLoop;
    private bool changingMusic;
    private float musicTargetVolume;
    private float musicStartedAt;
    private static readonly HashSet<string> playedRaceSongs =
        new HashSet<string>(StringComparer.Ordinal);
    private static string lastRaceSong;
    private AudioClip tickClip;
    private AudioClip goClip;
    private AudioClip lapClip;
    private AudioClip pickupClip;
    private AudioClip itemClip;
    private AudioClip hitClip;
    private AudioClip finishClip;
    private AudioClip driftClip;
    private AudioClip boostIgnitionClip;
    private AudioClip landingClip;
    private readonly AudioClip[] flipClips = new AudioClip[3];
    private readonly List<KartRaceEffects> impactSources = new List<KartRaceEffects>();
    private KartRaceEffects kartEffects;
    private float previousBoostStart = -100f;
    private float previousLanding = -100f;
    private RaceState previousState = RaceState.Menu;
    private int previousCount = -1;
    private int previousLaps;
    private float previousStatusRemaining;
    private float previousReceivedHitTime = -100f;
    private int previousFruit;
    private float previousPickup = -100f;
    private float previousItemUse = float.NegativeInfinity;
    private bool wasPaused;

    private void Start()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = 0.11f;
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.42f;
        reaction = gameObject.AddComponent<AudioSource>();
        reaction.playOnAwake = false;
        reaction.volume = .43f;
        reaction.spatialBlend = 0f;
        drift = gameObject.AddComponent<AudioSource>();
        drift.playOnAwake = false;
        drift.loop = true;
        drift.spatialBlend = 0f;
        drift.volume = 0f;

        raceSongs = Resources.LoadAll<AudioClip>("TrackMusic/Race");
        Array.Sort(raceSongs, (a, b) =>
            string.CompareOrdinal(a.name, b.name));
        musicClip = Resources.Load<AudioClip>("TrackMusic/Menu/ShoppingMallNine");
        if (musicClip == null || raceSongs.Length == 0)
        {
            // Keep a fallback only for an incomplete local audio import.
            musicClip = MakeMusic();
            ownsMusicClip = true;
        }
        tickClip = MakeTone("Countdown Tick", 660f, 0.13f, 0.50f);
        goClip = MakeTone("Race Go", 880f, 0.38f, 0.65f);
        lapClip = MakeTone("Lap Complete", 740f, 0.34f, 0.54f);
        pickupClip = MakeTone("Boost Pickup", 1040f, 0.16f, 0.45f);
        itemClip = MakeTone("Item Fire", 430f, 0.22f, 0.48f);
        hitClip = MakeTone("Weapon Hit", 180f, 0.30f, 0.68f);
        finishClip = MakeTone("Race Finish", 590f, 0.68f, 0.70f);
        driftClip = MakeDriftNoise();
        boostIgnitionClip = MakeBoostIgnition();
        landingClip = MakeLandingThump();
        for (int i = 0; i < flipClips.Length; i++) flipClips[i] = MakeFlipImpact(i);
        if (Director && Director.Racers != null)
        {
            foreach (var racer in Director.Racers)
            {
                if (!racer || !racer.TryGetComponent<KartRaceEffects>(out var source)) continue;
                source.FlipImpact += PlayFlipImpact;
                impactSources.Add(source);
            }
        }
        if (Motor != null) kartEffects = Motor.GetComponent<KartRaceEffects>();
        drift.clip = driftClip;
        drift.Play();
        music.clip = musicClip;
        music.Play();
        musicStartedAt = Time.unscaledTime;
        musicTargetVolume = 0.11f;
    }

    private int voiceId = -1;
    private AudioClip cheer, hurt, win, lose;
    private float previousDirect = float.NegativeInfinity;
    private void LoadReactions()
    {
        RacerVisualIdentity racer = Player ? Player.GetComponent<RacerVisualIdentity>() : null;
        if (!racer || voiceId == racer.RacerId) return;
        voiceId = racer.RacerId;
        // Optional original performances. Missing takes stay silent, including
        // when only one reaction has been recorded for a racer.
        string prefix = "RecordedVoices/" + voiceId + "_";
        cheer = Resources.Load<AudioClip>(prefix + "cheer");
        hurt = Resources.Load<AudioClip>(prefix + "hurt");
        win = Resources.Load<AudioClip>(prefix + "win") ?? cheer;
        lose = Resources.Load<AudioClip>(prefix + "lose") ?? hurt;
    }

    private void Update()
    {
        if (Director == null) return;
        bool paused = Time.timeScale < 0.01f;
        if (paused != wasPaused)
        {
            if (paused) { music.Pause(); effects.Pause(); drift.Pause(); reaction.Pause(); }
            else { music.UnPause(); effects.UnPause(); drift.UnPause(); reaction.UnPause(); }
            wasPaused = paused;
        }
        // Only bind after the roster is locked and Time Trial rivals are hidden.
        if (engines == null && !paused && Motor && Director.Racers != null &&
            (Director.State == RaceState.Countdown || Director.RaceActive))
            engines = new KartEngines(gameObject, Director, Motor);
        engines?.Mix(Director.State, paused);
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
        if (Director.State != previousState)
        {
            if (Director.State == RaceState.Menu)
                ChangeMusic(Resources.Load<AudioClip>(
                    "TrackMusic/Menu/ShoppingMallNine") ?? musicClip, true, 0.11f);
            else if (Director.State == RaceState.Countdown)
                ChangeMusic(NextRaceSong(), false, 0.16f);
            else if (Director.State == RaceState.Results)
                ChangeMusic(ResultSong(), true, 0.13f);
        }
        if (previousState != RaceState.Results && Director.State == RaceState.Results)
        {
            effects.PlayOneShot(finishClip);
            int place = Director.PlayerFinishPlace;
            if (Director.Mode != RaceMode.TimeTrial && place > 0)
            {
                LoadReactions();
                reaction.Stop();
                reaction.clip = place == 1 ? win : place <= 3 ? cheer : lose;
                if (reaction.clip) reaction.PlayDelayed(.4f);
            }
        }
        UpdateMusicTransition();
        if (!changingMusic &&
            (Director.State == RaceState.Countdown ||
             Director.State == RaceState.Racing) &&
            music.clip != null &&
            Time.unscaledTime - musicStartedAt > 1f &&
            (music.time >= music.clip.length - 0.15f ||
             (!music.isPlaying &&
              music.clip.loadState == AudioDataLoadState.Loaded)))
            ChangeMusic(NextRaceSong(), false, 0.16f);

        if (Player != null && Player.LapsCompleted > previousLaps)
        {
            if (Director.State != RaceState.Results) effects.PlayOneShot(lapClip);
            previousLaps = Player.LapsCompleted;
        }
        bool receivedHit = Motor != null &&
            Motor.LastHitTime > previousReceivedHitTime;
        bool newStatus = Item != null &&
            Item.StatusRemaining > previousStatusRemaining + 0.25f;
        if (Director.State == RaceState.Countdown) LoadReactions();
        if (receivedHit || newStatus)
        {
            effects.PlayOneShot(hitClip,.38f);
            if (hurt && Director.RaceActive && (!reaction.isPlaying || reaction.clip != hurt))
            {
                reaction.clip = hurt;
                reaction.Play();
            }
        }
        if (Motor != null) previousReceivedHitTime = Motor.LastHitTime;
        if (Item && Item.Pineapples != previousFruit)
        {
            if (Item.Pineapples > previousFruit)
                effects.PlayOneShot(Item.Powered ? goClip : pickupClip, .75f);
            previousFruit = Item.Pineapples;
        }
        if (Boost != null && Boost.LastPickupTime > previousPickup)
        {
            effects.PlayOneShot(pickupClip);
            previousPickup = Boost.LastPickupTime;
        }
        if (kartEffects != null && Director.State == RaceState.Racing)
        {
            if (kartEffects.LastBoostStartTime > previousBoostStart)
            {
                effects.PlayOneShot(boostIgnitionClip, 0.38f);
                previousBoostStart = kartEffects.LastBoostStartTime;
            }
            if (kartEffects.LastLandingTime > previousLanding)
            {
                effects.PlayOneShot(landingClip, 0.30f);
                previousLanding = kartEffects.LastLandingTime;
            }
        }
        if (Item != null)
        {
            if (Item.LastUsedItemTime > previousItemUse)
            {
                effects.PlayOneShot(itemClip);
                previousItemUse = Item.LastUsedItemTime;
            }
            if (Item.LastDirectSuccess > previousDirect)
            {
                previousDirect = Item.LastDirectSuccess;
                if (cheer && !receivedHit && !newStatus && Director.RaceActive && !reaction.isPlaying)
                {
                    reaction.clip = cheer;
                    reaction.Play();
                }
            }
            previousStatusRemaining = Item.StatusRemaining;
        }
        previousState = Director.State;
    }

    private AudioClip NextRaceSong()
    {
        if (raceSongs == null || raceSongs.Length == 0) return musicClip;
        if (playedRaceSongs.Count >= raceSongs.Length)
            playedRaceSongs.Clear();
        List<AudioClip> eligible = new List<AudioClip>();
        foreach (AudioClip clip in raceSongs)
            if (clip != null && !playedRaceSongs.Contains(clip.name) &&
                (raceSongs.Length == 1 || clip.name != lastRaceSong))
                eligible.Add(clip);
        if (eligible.Count == 0)
        {
            playedRaceSongs.Clear();
            foreach (AudioClip clip in raceSongs)
                if (clip != null && (raceSongs.Length == 1 ||
                    clip.name != lastRaceSong)) eligible.Add(clip);
        }
        if (eligible.Count == 0) return musicClip;
        AudioClip selected = eligible[UnityEngine.Random.Range(0, eligible.Count)];
        playedRaceSongs.Add(selected.name);
        lastRaceSong = selected.name;
        return selected;
    }

    private AudioClip ResultSong()
    {
        int place = Director == null ? 0 : Director.PlayerFinishPlace;
        string song = place == 1 ? "VictoryTrainer" :
            place == 2 || place == 3 ? "Route4Summer" :
            UnityEngine.Random.value < 0.5f ? "UnwaveringHeart" : "ColdStorage";
        return Resources.Load<AudioClip>("TrackMusic/Results/" + song) ??
            musicClip;
    }

    private void ChangeMusic(AudioClip clip, bool loop, float volume)
    {
        if (clip == null) return;
        pendingMusic = clip;
        pendingLoop = loop;
        musicTargetVolume = volume;
        changingMusic = true;
    }

    private void UpdateMusicTransition()
    {
        if (changingMusic)
        {
            music.volume = Mathf.MoveTowards(music.volume, 0f,
                Time.deltaTime * 0.55f);
            if (music.volume > 0.001f) return;
            music.Stop();
            music.clip = pendingMusic;
            music.loop = pendingLoop;
            music.Play();
            musicStartedAt = Time.unscaledTime;
            pendingMusic = null;
            changingMusic = false;
        }
        music.volume = Mathf.MoveTowards(music.volume, musicTargetVolume,
            Time.deltaTime * 0.45f);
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

    private static AudioClip MakeBoostIgnition()
    {
        const float seconds = 0.32f;
        int count = Mathf.CeilToInt(SampleRate * seconds);
        float[] samples = new float[count];
        float filtered = 0f;
        uint noiseState = 0xD3C4B671u;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float phase = t / seconds;
            noiseState = noiseState * 1664525u + 1013904223u;
            float noise = ((noiseState >> 8) / 16777216f) * 2f - 1f;
            filtered = filtered * 0.72f + noise * 0.28f;
            float engine = Mathf.Sin(2f * Mathf.PI * (155f + phase * 165f) * t);
            float envelope = Mathf.Sin(Mathf.PI * phase) * (1f - phase * 0.35f);
            samples[i] = (engine * 0.20f + filtered * 0.13f) * envelope;
        }
        AudioClip clip = AudioClip.Create("Turbo Ignition", count, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void PlayFlipImpact(KartRaceEffects source, int index)
    {
        if (!Director || !Director.RaceActive || !Motor || Time.timeScale == 0f) return;
        float volume = index == 0 ? .92f : index == 1 ? .66f : .45f;
        if (source != kartEffects)
        {
            float distance = Vector3.Distance(Motor.transform.position, source.transform.position);
            if (distance >= 18f) return;
            volume *= .55f * (1f - distance / 18f);
        }
        effects.PlayOneShot(flipClips[index], volume);
    }

    private static AudioClip MakeFlipImpact(int index)
    {
        // Falling rubber resonance, a short gritty tire transient, then a
        // delayed suspension knock. Upper partials carry on phone speakers.
        float frequency = 118f + 29f * index;
        int count = Mathf.RoundToInt(SampleRate * (.215f - .036f * index));
        var samples = new float[count];
        uint seed = 0x9345ABCu + (uint)index;
        float filtered = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            float phase = 2f * Mathf.PI * (frequency * t + 2.1f * (1f - Mathf.Exp(-62f * t)));
            float ring = (.48f * Mathf.Sin(phase) + .24f * Mathf.Sin(2.07f * phase)) *
                Mathf.Exp(-(24f + 6f * index) * t);
            seed = unchecked(seed * 1664525u + 1013904223u);
            filtered = filtered * .52f + .48f * ((seed >> 8) / 8388608f - 1f);
            float slap = .35f * filtered * Mathf.Exp(-112f * t);
            float delay = Mathf.Max(0f, t - .026f);
            float knock = .16f * Mathf.Sin(2f * Mathf.PI * 391f * delay) * Mathf.Exp(-85f * delay);
            float envelope = Mathf.Clamp01(Mathf.Min(i / 24f, (count - 1 - i) / 144f));
            samples[i] = Mathf.Clamp((ring + slap + knock) * envelope, -1f, 1f);
        }
        var clip = AudioClip.Create("Flip landing " + index, count, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip MakeLandingThump()
    {
        const float seconds = 0.20f;
        int count = Mathf.CeilToInt(SampleRate * seconds);
        float[] samples = new float[count];
        uint noiseState = 0x1B71A90Fu;
        float filtered = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)SampleRate;
            noiseState = noiseState * 1664525u + 1013904223u;
            float noise = ((noiseState >> 8) / 16777216f) * 2f - 1f;
            filtered = filtered * 0.80f + noise * 0.20f;
            float envelope = Mathf.Exp(-20f * t);
            samples[i] = envelope * (Mathf.Sin(2f * Mathf.PI * 95f * t) * 0.25f +
                filtered * 0.08f);
        }
        AudioClip clip = AudioClip.Create("Kart Landing Thump", count,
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
        engines?.Dispose();
        foreach (var source in impactSources)
            if (source) source.FlipImpact -= PlayFlipImpact;
        foreach (var clip in flipClips) if (clip) Destroy(clip);
        if (ownsMusicClip) Destroy(musicClip);
        Destroy(tickClip); Destroy(goClip);
        Destroy(lapClip); Destroy(pickupClip); Destroy(itemClip);
        Destroy(hitClip); Destroy(finishClip);
        Destroy(driftClip);
        Destroy(boostIgnitionClip); Destroy(landingClip);
    }
}
