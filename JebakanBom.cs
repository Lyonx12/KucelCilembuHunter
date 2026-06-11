using UnityEngine;

public class JebakanBom : MonoBehaviour
{
    [Header("Pengaturan Lemparan Kucel")]
    public float tinggiTerbang = 4f;
    public float jarakTerlempar = 3f;

    [Header("Suara Saat Diinjak")]
    public AudioClip suaraDuar; // Kita pakai AudioClip, bukan AudioSource

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            KucelController kucel = col.GetComponent<KucelController>();
            
            if (kucel != null && !kucel.isTerjebak)
            {
                // Putar suara DUAR langsung di titik ledakan!
                if (suaraDuar != null)
                {
                    AudioSource.PlayClipAtPoint(suaraDuar, transform.position);
                }

                // Terbangkan Kucel
                kucel.TerlemparBom(tinggiTerbang, jarakTerlempar);

                // Hancurkan Bom
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;
                Destroy(gameObject, 1.5f); 
            }
        }
    }
}