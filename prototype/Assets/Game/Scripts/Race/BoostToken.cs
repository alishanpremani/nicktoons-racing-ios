using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class BoostToken : MonoBehaviour
{
    public float Amount = 1f;
    public float RespawnSeconds = 3f;

    private Collider trigger;
    private Renderer[] renderers;
    private Transform art;
    private Vector3 artRestPosition;
    private Vector3 artRestScale;
    private Quaternion artRestRotation;
    private bool available = true;

    private void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        art = transform.Find("Token Art");
        artRestPosition = art == null ? Vector3.zero : art.localPosition;
        artRestScale = art == null ? Vector3.one : art.localScale;
        artRestRotation = art == null ? Quaternion.identity : art.localRotation;
        renderers = art == null ? GetComponentsInChildren<Renderer>() :
            art.GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        if (art == null || !available) return;
        art.Rotate(0f, 95f * Time.deltaTime, 0f, Space.Self);
        art.localPosition = artRestPosition + Vector3.up *
            (0.12f * Mathf.Sin(Time.time * 3.5f + transform.position.z));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!available) return;
        var driver = ProjectilePickup.Collector(other);
        BoostReserve reserve = driver ? driver.GetComponent<BoostReserve>() : other.GetComponentInParent<BoostReserve>();
        if (reserve == null) return;
        reserve.Add(Amount);
        StartCoroutine(AbsorbAndRespawn(other.TryGetComponent<ProjectilePickup>(out _) ? other.transform : reserve.transform));
    }

    private IEnumerator AbsorbAndRespawn(Transform collector)
    {
        available = false;
        trigger.enabled = false;
        // Keep the existing token art visible briefly while it streams into
        // the collecting kart. The root collider remains fixed and disabled.
        const float absorbSeconds = 0.38f;
        float elapsed = 0f;
        Vector3 start = art == null ? Vector3.zero : art.localPosition;
        while (art != null && elapsed < absorbSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / absorbSeconds);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            Vector3 destination = collector == null ? transform.position :
                collector.position + Vector3.up * 0.65f;
            art.localPosition = Vector3.Lerp(start,
                transform.InverseTransformPoint(destination), eased);
            // A slight initial swell makes pickup readable before the art
            // contracts into the kart.
            float scale = t < 0.16f ? 1f + t * 1.1f :
                Mathf.Lerp(1.18f, 0.06f, (t - 0.16f) / 0.84f);
            art.localScale = artRestScale * scale;
            art.Rotate(0f, 430f * Time.deltaTime, 0f, Space.Self);
            yield return null;
        }
        foreach (Renderer visual in renderers) visual.enabled = false;
        yield return new WaitForSeconds(Mathf.Max(0f, RespawnSeconds - elapsed));
        if (art != null)
        {
            art.localPosition = artRestPosition;
            art.localScale = artRestScale;
            art.localRotation = artRestRotation;
        }
        foreach (Renderer visual in renderers) visual.enabled = true;
        trigger.enabled = true;
        available = true;
    }
}
