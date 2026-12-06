using UnityEngine;

/// <summary>Lightweight visual sway for the private undersea course.</summary>
public sealed class BikiniAmbientSway : MonoBehaviour
{
    [Range(0f, 15f)] public float Degrees = 5f;
    [Range(0.05f, 3f)] public float CyclesPerSecond = 0.5f;
    public float Phase;

    private Quaternion restRotation;

    private void Awake()
    {
        restRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        float wave = Mathf.Sin(Time.time * CyclesPerSecond * Mathf.PI * 2f + Phase);
        transform.localRotation = restRotation *
            Quaternion.Euler(wave * Degrees, wave * Degrees * 0.24f,
                wave * Degrees * 0.46f);
    }
}
