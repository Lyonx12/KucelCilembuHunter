using UnityEngine;

public class MekanikUbi : MonoBehaviour
{
    [HideInInspector] public Transform targetKardus;

    [Header("Visual Ubi")]
    public bool tetapMunculPenuh = true;

    private SpriteRenderer renderUbi;

    void Awake()
    {
        renderUbi = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (renderUbi == null)
            renderUbi = GetComponent<SpriteRenderer>();

        if (tetapMunculPenuh)
            SetAlpha(1f);
    }

    void Update()
    {
        // Ubi tetap diam di lokasi spawn-nya.
        // Script ini sengaja dibuat ringan supaya tidak bentrok
        // dengan alur spawn dari SpawnerUbi dan trigger dari KucelController.
    }

    public void SetAlpha(float alpha)
    {
        if (renderUbi == null) return;

        Color warna = renderUbi.color;
        warna.a = Mathf.Clamp01(alpha);
        renderUbi.color = warna;
    }

    public void SetVisible(bool visible)
    {
        if (renderUbi == null) return;
        renderUbi.enabled = visible;
    }
}