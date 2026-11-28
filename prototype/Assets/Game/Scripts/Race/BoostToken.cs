using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class BoostToken : MonoBehaviour
{
    public float Amount = 1f;
    public float RespawnSeconds = 8f;

    private Collider trigger;
    private Renderer[] renderers;
    private bool available = true;

    private void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        renderers = GetComponentsInChildren<Renderer>();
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
