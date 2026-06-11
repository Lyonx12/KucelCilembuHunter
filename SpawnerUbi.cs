using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnerUbi : MonoBehaviour
{
    [Header("Objek Prefab")]
    public GameObject ubiPrefab;
    public GameObject kardusPrefab;
    public GameObject keresekPrefab;

    [Header("⏱️ Pengaturan Waktu Delay")]
    [Tooltip("Berapa detik game harus menunggu di awal sebelum semua objek di-spawn?")]
    public float delayAwalSpawn = 1.0f;

    [Header("Zonasi Wilayah (Sesuai Garis Coretan)")]
    public float batasPalingKiri = -6.0f;
    public float garisTengahImajiner = 0.0f;
    public float batasKananRumput = 1.3f;
    public float batasBawahRumput = -0.5f;
    public float batasAtasRumput = 2.3f;

    [Header("Pengaturan Jarak Aman")]
    public float jarakMinimalKardusUbi = 3.2f;
    public float jarakMinimalDariKucel = 3.5f;

    [Header("Pengaturan Animasi Jatuh")]
    public float ketinggianJatuhDariLangit = 12f;
    public float kecepatanJatuh = 8f;

    private Vector3 posisiKardusFix;
    private Vector3 posisiUbiFix;
    private Transform kardusTransformTerinstansiasi;
    private List<GameObject> listUbiAktif = new List<GameObject>();
    private bool sudahSpawnAwal = false;

    void Start()
    {
        StartCoroutine(JedaSebelumMulaiSpawn());
    }

    IEnumerator JedaSebelumMulaiSpawn()
    {
        yield return new WaitForSeconds(delayAwalSpawn);
        if (!sudahSpawnAwal)
        {
            SpawnMasingMasingTepatSatu();
            sudahSpawnAwal = true;
        }
    }

    void Update()
    {
        // Bersihkan referensi null setiap frame
        listUbiAktif.RemoveAll(item => item == null);
    }

    void SpawnMasingMasingTepatSatu()
    {
        // 1. SPAWN KARDUS
        float randomKardusX = Random.Range(batasPalingKiri, garisTengahImajiner);
        float randomKardusY = Random.Range(batasBawahRumput, batasAtasRumput);

        if (randomKardusX < -4.0f && randomKardusY < 0.6f)
            randomKardusY = Random.Range(0.6f, batasAtasRumput);

        posisiKardusFix = new Vector3(randomKardusX, randomKardusY, 0);
        Vector3 posisiAwalKardus = posisiKardusFix + new Vector3(0, ketinggianJatuhDariLangit, 0);
        GameObject kardusBaru = Instantiate(kardusPrefab, posisiAwalKardus, Quaternion.identity);
        kardusTransformTerinstansiasi = kardusBaru.transform;
        StartCoroutine(AnimateFallSmooth(kardusBaru, posisiKardusFix));

        KucelController kucel = Object.FindAnyObjectByType<KucelController>();
        if (kucel != null)
            kucel.objekKardus = kardusBaru.transform;

        // 2. SPAWN UBI
        SpawnUbiJauhDariKardus();

        // 3. SPAWN KERESEK
        float randomKeresekX = Random.Range(garisTengahImajiner, batasKananRumput); 
        float randomKeresekY = Random.Range(batasBawahRumput, batasAtasRumput);

        if (randomKeresekX > 0.2f && randomKeresekY < 0.6f)
            randomKeresekY = Random.Range(0.6f, batasAtasRumput);

        Vector3 posisiKeresekFix = new Vector3(randomKeresekX, randomKeresekY, 0);
        Vector3 posisiAwalKeresek = posisiKeresekFix + new Vector3(0, ketinggianJatuhDariLangit, 0);
        GameObject keresekBaru = Instantiate(keresekPrefab, posisiAwalKeresek, Quaternion.identity);
        StartCoroutine(AnimateFallSmooth(keresekBaru, posisiKeresekFix));
    }

    public void SpawnUbiJauhDariKardus()
    {
        // Hapus elemen null agar pengecekan list akurat
        listUbiAktif.RemoveAll(item => item == null);

        // Jika masih ada Ubi aktif, jangan spawn baru
        if (listUbiAktif.Count > 0) return;

        float randomUbiX = 0f;
        float randomUbiY = 0f;
        int percobaanLoop = 0;

        Vector3 posisiKucelSaatIni = Vector3.zero;
        KucelController kucel = Object.FindAnyObjectByType<KucelController>();
        bool kucelDitemukan = (kucel != null);
        if (kucelDitemukan)
            posisiKucelSaatIni = kucel.transform.position;

        // Cari posisi random hingga aman dari kardus & Kucel
        do
        {
            randomUbiX = Random.Range(batasPalingKiri, garisTengahImajiner);
            randomUbiY = Random.Range(batasBawahRumput, batasAtasRumput);

            if (randomUbiX < -4.0f && randomUbiY < 0.6f)
                randomUbiY = Random.Range(0.6f, batasAtasRumput);

            posisiUbiFix = new Vector3(randomUbiX, randomUbiY, 0);
            percobaanLoop++;

            bool terlaluDekatKardus = Vector3.Distance(posisiUbiFix, posisiKardusFix) < jarakMinimalKardusUbi;
            bool terlaluDekatKucel = kucelDitemukan && (Vector3.Distance(posisiUbiFix, posisiKucelSaatIni) < jarakMinimalDariKucel);
            if (!terlaluDekatKardus && !terlaluDekatKucel)
                break;

        } while (percobaanLoop < 100);

        Vector3 posisiAwalUbi = posisiUbiFix + new Vector3(0, ketinggianJatuhDariLangit, 0);
        GameObject ubiBaru = Instantiate(ubiPrefab, posisiAwalUbi, Quaternion.identity);

        SpriteRenderer sr = ubiBaru.GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.sortingOrder = 1;

        MekanikUbi mekanikUbi = ubiBaru.GetComponent<MekanikUbi>();
        if (mekanikUbi != null && kardusTransformTerinstansiasi != null)
            mekanikUbi.targetKardus = kardusTransformTerinstansiasi;

        listUbiAktif.Add(ubiBaru);
        StartCoroutine(AnimateFallSmooth(ubiBaru, posisiUbiFix));
    }

    IEnumerator AnimateFallSmooth(GameObject obj, Vector3 destinationPos)
    {
        if (obj == null) yield break;
        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        float gravitasiAsli = 0f;
        if (rb != null)
        {
            gravitasiAsli = rb.gravityScale;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
        while (obj != null && Vector3.Distance(obj.transform.position, destinationPos) > 0.01f)
        {
            obj.transform.position = Vector3.MoveTowards(obj.transform.position, destinationPos, kecepatanJatuh * Time.deltaTime);
            yield return null;
        }
        if (obj != null)
        {
            obj.transform.position = destinationPos;
            if (rb != null) rb.gravityScale = gravitasiAsli;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
        float lebarKiri = garisTengahImajiner - batasPalingKiri;
        float tinggiKiri = batasAtasRumput - batasBawahRumput;
        Vector3 pusatKiri = new Vector3(batasPalingKiri + lebarKiri / 2f, batasBawahRumput + tinggiKiri / 2f, 0f);
        Gizmos.DrawCube(pusatKiri, new Vector3(lebarKiri, tinggiKiri, 0.1f));
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(pusatKiri, new Vector3(lebarKiri, tinggiKiri, 0.1f));

        Gizmos.color = new Color(1f, 0.92f, 0.01f, 0.15f);
        float lebarKanan = batasKananRumput - garisTengahImajiner;
        float tinggiKanan = batasAtasRumput - batasBawahRumput;
        Vector3 pusatKanan = new Vector3(garisTengahImajiner + lebarKanan / 2f, batasBawahRumput + tinggiKanan / 2f, 0f);
        Gizmos.DrawCube(pusatKanan, new Vector3(lebarKanan, tinggiKanan, 0.1f));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(pusatKanan, new Vector3(lebarKanan, tinggiKanan, 0.1f));
    }
}