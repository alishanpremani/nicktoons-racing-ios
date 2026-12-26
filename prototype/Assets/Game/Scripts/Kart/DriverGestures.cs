using UnityEngine;

/// <summary>Driver-local offsets sampled against scaled race time. No changes to kart travel.</summary>
internal static class DriverGestures
{
    // Slots share the same wheel rig. The animator resolves shoulder-to-rim
    // reach after applying these offsets, even during a hard turn.
    public static Vector3 Drive(int id, float clock, float turn, float boost, float slide, float lean)
    {
        float beat = Mathf.Sin(clock * (3.4f + .19f * id));
        return id switch
        {
            0 => new Vector3(3f*beat, 12f*turn, -3f*turn),             // rhythmic nod
            1 => new Vector3(-7f*boost, 4f*turn, 6f*beat+5f*turn),    // loose sway
            2 => new Vector3(7f+5f*boost, 19f*turn, -4f*turn),         // low tuck
            3 => new Vector3(-5f, -8f*turn, -7f*turn+2f*beat),        // outside glance
            4 => new Vector3(4f*lean, 17f*turn+5f*beat, 4f*turn),     // scout the exit
            5 => new Vector3(2f*beat, 9f*beat, 7f*turn),              // left-right scan
            6 => new Vector3(3f, 9f*turn, 8f*turn),                   // stay level
            7 => new Vector3(8f*lean, 13f*turn, -6f*turn),            // shoulder lead
            8 => new Vector3(4f+4f*slide, 22f*turn, -6f*turn),        // dive into bends
            9 => new Vector3(-4f*lean, -7f*beat, 5f*beat+3f*turn),    // counterbalance
            10 => new Vector3(4f*beat, 8f*turn, -9f*turn*slide),       // drift lean
            11 => new Vector3(-7f*lean, 3f*turn, 4f*turn+3f*beat),    // heavy recoil
            12 => new Vector3(9f*boost, 24f*turn*slide, 3f*turn),      // apex lock
            _ => Vector3.zero
        };
    }

    public static Vector3 Finish(int id, float age, bool podium)
    {
        float swing = Mathf.Sin(age * (4f + .24f * id));
        float pulse = Mathf.Sin(age * 8f);
        float settle = Mathf.Exp(-age * .58f);
        if (!podium)
        {
            // Layer onto the shared slumped pose. Let the strongest gesture
            // subside so the pose is readable through the results screen.
            return id switch
            {
                0 => new Vector3(7f*pulse,0,0)*settle,               // sob
                1 => new Vector3(-8f,0,13f+3f*swing),                // tip sideways
                2 => new Vector3(11f,0,5f*swing*settle),             // curl down
                3 => new Vector3(-8f,30f,6f),                        // look away
                4 => new Vector3(4f,18f*swing*settle,0),             // disbelief
                5 => new Vector3(-3f,12f*swing,6f*swing),            // exchange glances
                6 => new Vector3(9f*swing*settle,-12f,0),            // quiet nod
                7 => new Vector3(10f*pulse,5f,4f*swing)*settle,      // frustrated shudder
                8 => new Vector3(-11f, -25f, -7f),                   // glance off left
                9 => new Vector3(3f,-18f*swing*settle,9f*swing),     // rocking slump
                10 => new Vector3(9f,7f*pulse*settle,-12f),          // recoil
                11 => new Vector3(-6f+5f*swing,0,-8f),               // sigh
                _ => new Vector3(-15f,0,0)                           // restrained bow
            };
        }
        return id switch
        {
            0 => new Vector3(-4f*pulse,9f*swing,9f*swing),
            1 => new Vector3(-5f,0,15f*swing),
            2 => new Vector3(6f*swing,18f,6f),
            3 => new Vector3(-5f,-25f,9f),
            4 => new Vector3(3f,26f*swing,-5f*swing),
            5 => new Vector3(1f,14f*pulse,10f*swing),
            6 => new Vector3(8f*swing,12f,0),
            7 => new Vector3(8f*pulse,8f,8f*pulse),
            8 => new Vector3(-3f,22f,-9f*swing),
            9 => new Vector3(6f*swing,-14f*swing,13f*swing),
            10 => new Vector3(-7f*pulse,11f*swing,-7f*pulse),
            11 => new Vector3(-6f,0,8f*Mathf.Sin(3f*age)),
            _ => new Vector3(-3f, -14f, 0f)
        };
    }

    // Magnitude controls how far each hand leaves its exact steering target.
    // A zero vector keeps a hand on the wheel throughout a one-handed salute.
    public static Vector3 Salute(int id, float age, float side)
    {
        float wave = Mathf.Sin(age*8f + side);
        float pump = .7f + .3f*Mathf.Sin(age*10f);
        bool right = side > 0f;
        return id switch
        {
            0 => new Vector3(side*(.48f+.25f*wave),.94f,.3f), // double wave
            1 => new Vector3(side,.24f+.12f*wave,.24f),       // wings
            2 => right ? new Vector3(.32f,1f,.24f)*pump : Vector3.zero,
            3 => right ? Vector3.zero : new Vector3(-.48f+.3f*wave,.9f,.3f),
            4 => right ? new Vector3(.94f,.49f,.24f) : Vector3.zero,
            5 => new Vector3(side*.5f,.89f,.34f)*(.65f+.34f*side*Mathf.Sin(age*7f)),
            6 => right ? new Vector3(.46f,.74f,.53f) : Vector3.zero,
            7 => right ? Vector3.zero : new Vector3(-.47f,.93f,.18f)*pump,
            8 => new Vector3(side*.77f,.78f,.15f),
            9 => new Vector3(side*(.82f+.14f*wave),.57f,.3f)*pump,
            10 => new Vector3(side*.29f,1f,.13f)*pump,
            11 => new Vector3(side*.94f,.5f+.28f*wave,.16f),
            _ => right ? Vector3.zero : new Vector3(-.2f,1f,.24f)
        };
    }
}
