using UnityEngine;

// The HUD owns this mixer. Mix the player with the two nearest rivals,
// fading outgoing motors briefly as karts swap positions.
internal sealed class KartEngines
{
    readonly struct Tone
    {
        public readonly int cycles;
        public readonly float rasp, pulse, whine;
        public Tone(int cycles, float rasp, float pulse, float whine)
        {
            this.cycles = cycles;
            this.rasp = rasp;
            this.pulse = pulse;
            this.whine = whine;
        }
    }

    // Complete revolutions in a half-second loop, firing texture,
    // unevenness of the exhaust pulses, and transmission overtone.
    static readonly Tone[] Tones = {
        new(34,.35f,.24f,.25f), new(24,.42f,.74f,.08f),
        new(43,.17f,.11f,.52f), new(38,.31f,.25f,.44f),
        new(37,.57f,.53f,.12f), new(28,.55f,.79f,.32f),
        new(32,.23f,.39f,.13f), new(30,.76f,.23f,.09f),
        new(40,.25f,.43f,.25f), new(26,.68f,.56f,.18f),
        new(45,.44f,.19f,.36f), new(29,.31f,.66f,.28f),
        new(36,.10f,.06f,.72f)
    };

    sealed class Voice
    {
        public KartMotor motor;
        public AudioSource source;
        public AudioClip clip;
        public float distance;
    }

    readonly Voice[] voices;
    readonly Transform listener;

    public KartEngines(GameObject owner, RaceDirector race, KartMotor player)
    {
        listener = player.transform;
        voices = new Voice[race.Racers.Length];
        for (int i = 0; i < voices.Length; i++)
        {
            var racer = race.Racers[i];
            if (!racer || !racer.gameObject.activeInHierarchy ||
                !racer.TryGetComponent<KartMotor>(out var motor) ||
                !racer.TryGetComponent<RacerVisualIdentity>(out var identity)) continue;
            var source = owner.AddComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f;
            source.pitch = .75f;
            source.priority = motor == player ? 120 : 190;
            source.clip = MakeLoop(identity.RacerId);
            voices[i] = new Voice { motor = motor, source = source, clip = source.clip };
        }
    }

    public void Mix(RaceState state, bool paused)
    {
        if (!listener) return;
        Voice near = null, next = null;
        Vector3 origin = listener.position, right = listener.right;
        foreach (var voice in voices)
        {
            if (voice == null || !voice.motor || voice.motor.transform == listener) continue;
            voice.distance = (voice.motor.transform.position - origin).magnitude;
            if (!voice.motor.isActiveAndEnabled || voice.distance > 16f) continue;
            if (near == null || voice.distance < near.distance) { next = near; near = voice; }
            else if (next == null || voice.distance < next.distance) next = voice;
        }
        float dt = Time.deltaTime;
        foreach (var voice in voices)
        {
            if (voice == null) continue;
            var source = voice.source;
            var motor = voice.motor;
            if (paused || !motor || !motor.isActiveAndEnabled || state == RaceState.Menu)
            {
                if (source.isPlaying) source.Stop();
                source.volume = 0f;
                continue;
            }
            bool own = motor.transform == listener;
            float gain = own ? .115f : voice == near || voice == next ?
                .037f * Mathf.Clamp01(1f - voice.distance / 16f) : 0f;
            if (gain == 0f && source.volume == 0f) continue;
            float load = motor.IsStunned ? 0f : Mathf.Clamp01(motor.ThrottleInput);
            float speed = Mathf.Clamp(motor.SpeedMetersPerSecond / Mathf.Max(1f,motor.TopSpeed),0f,1.5f);
            // Smooth the rev drop after two upshifts. Under braking the
            // engine stays coupled to the wheels until almost stationary.
            float revs = .76f + speed * 1.48f + load * .19f;
            revs -= .17f * Mathf.SmoothStep(0,1,(speed - .42f) * 12f)
                  + .22f * Mathf.SmoothStep(0,1,(speed - .78f) * 12f);
            if (motor.IsAirborne) revs += load * .15f;
            if (motor.IsBoosting) revs += .14f;
            source.pitch = Mathf.Lerp(source.pitch, revs, 1f - Mathf.Exp(-dt * 9f));
            if (!own)
                source.panStereo = .72f * Mathf.Clamp(Vector3.Dot(right,motor.transform.position-origin)/5f,-1f,1f);
            gain *= (.44f + .4f * load + .16f * Mathf.Min(1f,speed));
            if (state == RaceState.Results) gain *= .22f;
            source.volume = Mathf.MoveTowards(source.volume, gain, dt * .48f);
            if (source.volume > 0f && !source.isPlaying) source.Play();
            else if (source.volume <= 0f && source.isPlaying) source.Stop();
        }
    }

    static AudioClip MakeLoop(int id)
    {
        const int rate = 12000;
        const int count = rate / 2;
        Tone timbre = Tones[Mathf.Clamp(id,0,Tones.Length-1)];
        var samples = new float[count];
        uint random = (uint)(973 + id);
        float low = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (2f*Mathf.PI/count) * i;
            float phase = timbre.cycles*t + timbre.pulse*(.63f * Mathf.Sin(t) + .22f * Mathf.Sin(3f*t));
            float pulse = Mathf.Sin(phase);
            random = unchecked(1664525u*random + 1013904223u);
            low += .31f * ((random >> 8) / 8388608f - 1f - low);
            // All partials wrap in phase. Taper just the filtered noise
            // across the seam to keep the exhaust continuous at idle.
            float breath = low * Mathf.Clamp01(Mathf.Min(i,count-1-i)/45f);
            float body = .29f*pulse + .28f*Mathf.Sin(phase*2f+.42f)
                + .15f*Mathf.Sin(phase*3f+.2f) + timbre.whine*.18f*Mathf.Sin(phase*5f-t);
            samples[i] = body * (.83f + .16f*timbre.pulse*Mathf.Sin(t*7f))
                + timbre.rasp * breath * (.33f + .21f*pulse);
        }
        var clip = AudioClip.Create("Kart engine " + id,count,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }

    public void Dispose()
    {
        foreach (var voice in voices)
        {
            if (voice == null) continue;
            if (voice.source) voice.source.Stop();
            // HUD teardown also releases its sources, in unspecified order.
            if (voice.clip) Object.Destroy(voice.clip);
        }
    }
}
