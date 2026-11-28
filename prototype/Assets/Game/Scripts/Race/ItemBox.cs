using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ItemBox : MonoBehaviour
{
    public float RespawnSeconds = 7f;
    public HeldItemKind Grant = HeldItemKind.Coconut;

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
        ItemHolder holder = other.GetComponentInParent<ItemHolder>();
        if (holder == null || !holder.TryCollect(Grant)) return;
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
