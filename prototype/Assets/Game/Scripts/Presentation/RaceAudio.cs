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
    private AudioSource drift;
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
    private static int menuResumeSample = -1;
    private static string menuResumeClipName;
    private AudioClip tickClip;
    private AudioClip goClip;
    private AudioClip lapClip;
    private AudioClip pickupClip;
    private AudioClip itemClip;
    private AudioClip hitClip;
    private AudioClip blockedClip;
    private AudioClip finishClip;
    private AudioClip driftClip;
    private AudioClip boostIgnitionClip;
    private AudioClip landingClip;
    private KartRaceEffects kartEffects;
    private float previousBoostStart = -100f;
    private float previousLanding = -100f;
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
        music.volume = 0.11f;
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.42f;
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
        blockedClip = MakeTone("Shield Block", 930f, 0.26f, 0.56f);
        finishClip = MakeTone("Race Finish", 590f, 0.68f, 0.70f);
        driftClip = MakeDriftNoise();
        boostIgnitionClip = MakeBoostIgnition();
        landingClip = MakeLandingThump();
        if (Motor != null) kartEffects = Motor.GetComponent<KartRaceEffects>();
        drift.clip = driftClip;
        drift.Play();
        music.clip = musicClip;
        music.Play();
        // The menu reloads a different Unity scene for each track preview.
        // Resume the same song at its saved sample rather than restarting it.
        if (menuResumeSample >= 0 && menuResumeClipName == musicClip.name &&
            musicClip.samples > 0)
            music.timeSamples = Mathf.Clamp(menuResumeSample, 0,
                musicClip.samples - 1);
        menuResumeSample = -1;
        menuResumeClipName = null;
        musicStartedAt = Time.unscaledTime;
        musicTargetVolume = 0.11f;
    }

    public static void PreserveMenuPlaybackForPreview()
    {
        RaceAudio audio = FindFirstObjectByType<RaceAudio>();
        if (audio == null || audio.Director == null ||
            audio.Director.State != RaceState.Menu ||
            audio.music == null || audio.music.clip == null) return;
        menuResumeSample = audio.music.timeSamples;
        menuResumeClipName = audio.music.clip.name;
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
            effects.PlayOneShot(finishClip);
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
        if (receivedHit || newStatus) effects.PlayOneShot(hitClip);
        if (Motor != null) previousReceivedHitTime = Motor.LastHitTime;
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
        if (ownsMusicClip) Destroy(musicClip);
        Destroy(tickClip); Destroy(goClip);
        Destroy(lapClip); Destroy(pickupClip); Destroy(itemClip);
        Destroy(hitClip); Destroy(blockedClip); Destroy(finishClip);
        Destroy(driftClip);
        Destroy(boostIgnitionClip); Destroy(landingClip);
    }
}
