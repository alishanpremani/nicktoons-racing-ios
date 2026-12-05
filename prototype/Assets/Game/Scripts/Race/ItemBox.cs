using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ItemBox : MonoBehaviour
{
    public float RespawnSeconds = 3f;
    // None selects from the shared, rank-aware private-prototype item pool.
    // Explicit values keep older generated scenes compatible.
    public HeldItemKind Grant = HeldItemKind.None;

    private Collider trigger;
    private Renderer[] renderers;
    private Transform art;
    private Vector3 artRestPosition;
    private bool available = true;

    private void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        art = transform.Find("Gift Art");
        artRestPosition = art == null ? Vector3.zero : art.localPosition;
        renderers = art == null ? GetComponentsInChildren<Renderer>() :
            art.GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        if (art == null || !available) return;
        art.Rotate(0f, 75f * Time.deltaTime, 0f, Space.Self);
        art.localPosition = artRestPosition + Vector3.up *
            (0.13f * Mathf.Sin(Time.time * 3f + transform.position.x));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!available) return;
        ItemHolder holder = other.GetComponentInParent<ItemHolder>();
        if (holder == null || holder.HasItem || !holder.BeginItemShuffle(
            Grant == HeldItemKind.None ? DrawItem(holder) : Grant)) return;
        StartCoroutine(PickupBurst());
        StartCoroutine(Respawn());
    }

    private static HeldItemKind DrawItem(ItemHolder holder)
    {
        RacerProgress progress = holder.GetComponent<RacerProgress>();
        int place = progress == null || progress.Director == null ? 3 :
            progress.Director.GetPlace(progress);
        // Provisional rank weighting. Every item remains available to every
        // racer; the manual does not supply box probabilities or character locks.
        int[] weights = place <= 2
            ? new[] { 8, 17, 6, 6, 13, 5, 9, 12, 8, 3, 5, 5, 3 }
            : place >= 5
                ? new[] { 12, 5, 12, 12, 5, 10, 5, 4, 5, 8, 7, 7, 8 }
                : new[] { 10, 10, 9, 9, 9, 8, 7, 7, 7, 7, 6, 6, 5 };
        // The PS1 description requires a racer ahead to warp past. Do not
        // hand the leader a newly drawn item with no current target.
        if (place == 1) weights[(int)HeldItemKind.TimeMachine - 1] = 0;
        int total = 0;
        for (int i = 0; i < weights.Length; i++) total += weights[i];
        int roll = Random.Range(0, total);
        for (int i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0)
                return (HeldItemKind)(i + 1);
        }
        return HeldItemKind.Coconut;
    }

    private IEnumerator PickupBurst()
    {
        GameObject burst = new GameObject("Gift Pickup Burst");
        burst.transform.position = transform.position;
        Transform[] sparks = new Transform[8];
        Vector3[] directions = new Vector3[sparks.Length];
        Material gold = renderers.Length > 0 ? renderers[0].sharedMaterial : null;
        for (int i = 0; i < sparks.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / sparks.Length;
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spark.name = "Gold Spark";
            spark.transform.SetParent(burst.transform, false);
            spark.transform.localScale = new Vector3(0.12f, 0.12f, 0.28f);
            spark.transform.localRotation = Quaternion.Euler(0f, i * 45f, 45f);
            spark.GetComponent<Renderer>().sharedMaterial = gold;
            Destroy(spark.GetComponent<Collider>());
            sparks[i] = spark.transform;
            directions[i] = new Vector3(Mathf.Cos(angle), 0.25f, Mathf.Sin(angle));
        }
        float elapsed = 0f;
        while (elapsed < 0.32f)
        {
            elapsed += Time.deltaTime;
            float distance = elapsed * 4f;
            for (int i = 0; i < sparks.Length; i++)
            {
                sparks[i].localPosition = directions[i] * distance;
                sparks[i].localScale = new Vector3(0.12f, 0.12f,
                    0.28f * (1f - Mathf.Clamp01(elapsed / 0.32f)));
            }
            yield return null;
        }
        Destroy(burst);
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
