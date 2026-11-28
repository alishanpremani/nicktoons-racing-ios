using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class BoostToken : MonoBehaviour
{
    public float Amount = 1f;
    public float RespawnSeconds = 8f;

    private Collider trigger;
    private Renderer[] renderers;
    private Transform art;
    private Vector3 artRestPosition;
    private bool available = true;

    private void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        art = transform.Find("Token Art");
        artRestPosition = art == null ? Vector3.zero : art.localPosition;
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
        BoostReserve reserve = other.GetComponentInParent<BoostReserve>();
        if (reserve == null) return;
        reserve.Add(Amount);
        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        available = false;
        trigger.enabled = false;
        foreach (Renderer visual in renderers) visual.enabled = false;
        yield return new WaitForSeconds(Mathf.Max(0f, RespawnSeconds));
        foreach (Renderer visual in renderers) visual.enabled = true;
        trigger.enabled = true;
        available = true;
    }
}
