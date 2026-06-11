using UnityEngine;

public class PoolZone : MonoBehaviour
{
    [Header("Pengaturan Efek Kolam")]
    [Tooltip("Faktor pengurang kecepatan (0-1), misal 0.6 = 60% kecepatan normal")]
    [Range(0.1f, 1f)] public float pengurangKecepatan = 0.8f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        KucelController kucel = other.GetComponent<KucelController>();
        if (kucel != null)
        {
            kucel.MasukKolam(pengurangKecepatan);
            return;
        }
        RivalCatFSM pico = other.GetComponent<RivalCatFSM>();
        if (pico != null)
        {
            pico.MasukKolam(pengurangKecepatan);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        KucelController kucel = other.GetComponent<KucelController>();
        if (kucel != null)
        {
            kucel.KeluarKolam();
            return;
        }
        RivalCatFSM pico = other.GetComponent<RivalCatFSM>();
        if (pico != null)
        {
            pico.KeluarKolam();
        }
    }
}