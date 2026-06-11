using UnityEngine;
using System.Collections;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.IO;

public class RivalCatFSM : MonoBehaviour
{
    public enum StatusPico { PatroliAcak, Mengejar, Curiga, Kaget }
    public StatusPico statusSaatIni;

    [Header("Referensi Kucel")]
    public Transform targetKucel;
    public KucelController skripKucel;

    [Header("Referensi Portal (Pintu Kosan)")]
    public GameObject portalMenang;
    private Vector3 posisiAwalSpawn;

    [Header("Web GL Streaming Assets (Wajib Isi Nama File)")]
    public string namaVideoJalan = "pico_jalan.mp4";
    public string namaVideoCuriga = "pico_curiga.mp4";
    public string namaVideoKabur = "pico_kabur.mp4";
    public string namaVideoSummon = "ular_summon.mp4";

    [Header("Efek Meme Video (Wujud Curiga)")]
    public GameObject objekVideoMemePico;
    public VideoPlayer pemutarVideoMemePico;
    public AudioSource audioMemeCuriga;

    [Header("Efek Meme Video (Wujud Jalan / Patroli)")]
    public GameObject objekVideoMemeJalanPico;
    public VideoPlayer pemutarVideoMemeJalanPico;

    [Header("Batas Frame Layar (X & Y)")]
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4.5f;
    public float maxY = 4.5f;

    [Header("Kecepatan & Deteksi")]
    public float kecepatanPatroli = 2f;
    public float kecepatanKejar = 4.5f;
    public float jarakMelihat = 5f;
    public float jarakTangkap = 1.5f;

    [Header("Efek Jumpscare & Kabur")]
    public float jedaKagetMamatung = 0.5f;
    public float titikXKabur = -15f;
    public AudioClip fileMp3Hehe;
    private Vector3 titikTujuanPatroli;
    private SpriteRenderer renderPico;

    [Header("Video Kabur")]
    public GameObject objekVideoMemeKabur;

    [Header("Mekanik Kabur Ngibrit")]
    public Transform targetTitikKabur;
    public float kecepatanKabur = 12f;
    private bool sedangKabur = false;

    [Header("Audio Kabur")]
    public AudioSource audioKaburSource;

    [Header("Efek Goyang Bebek")]
    public float kecepatanGoyangPico = 15f;
    public float sudutGoyangPico = 6f;

    // --- VARIABEL CACHE OPTIMASI WEBGL ---
    private MeshRenderer mrMemeJalan;
    private MeshRenderer mrMemeCuriga;
    private MeshRenderer mrMemeKabur;
    private VideoPlayer vpMemeKabur;
    
    // Variabel Cache untuk Video Summon Ular
    private VideoPlayer vpSummon;
    private MeshRenderer mrSummon;

    private Vector3 posisiOffsetVideo = new Vector3(0f, 0f, -1f);
    
    // --- VARIABEL ANTI GLITCH ---
    private Coroutine transisiBerjalan;
    
    private float kecepatanPatroliAwal;
    private float kecepatanKejarAwal;
    public bool sedangDiKolam = false;
    private bool picoSudahBangun = false;
    
    private AudioSource audioSourceHehe; 

    [Header("Mekanik Bom (Medium & Hard)")]
    public bool modeBawaBom = false; 
    public GameObject prefabBom;
    public int maksimalBom = 3;
    private float timerBom;
    private float targetWaktuBom;

    [Header("Efek Kentut (Khusus Hard)")]
    public SpriteRenderer spriteKentut; 
    public AudioSource audioKentut; 
    [Range(0f, 1f)]
    public float peluangKentut = 0.002f; 
    private bool isKentut = false;

    [Header("Mekanik Bos Ular (Khusus Hard)")]
    public GameObject objekVideoSummon; 
    public GameObject prefabUlarBoss;   
    private bool sedangSummon = false;

    void Awake()
    {
        ResetPosisiVideo(objekVideoMemeJalanPico);
        ResetPosisiVideo(objekVideoMemePico);
        ResetPosisiVideo(objekVideoSummon);
        ResetPosisiVideo(objekVideoMemeKabur);
    }

    void ResetPosisiVideo(GameObject obj)
    {
        if (obj != null)
        {
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
        }
    }

    void Start()
    {
        KucelController.ucelSudahGerak = false;

        if (skripKucel == null)
        {
            skripKucel = Object.FindAnyObjectByType<KucelController>();
        }

        if (targetKucel == null && skripKucel != null)
        {
            targetKucel = skripKucel.transform;
        }

        renderPico = GetComponent<SpriteRenderer>();

        posisiAwalSpawn = transform.position;
        statusSaatIni = StatusPico.PatroliAcak;
        sedangKabur = false;
        sedangDiKolam = false;
        picoSudahBangun = false; 
        sedangSummon = false;

        if (portalMenang != null)
        {
            portalMenang.SetActive(false);
        }

        // --- CACHING COMPONENT VIDEO & RENDERER ---
        SiapkanVideoWebGL(ref pemutarVideoMemeJalanPico, objekVideoMemeJalanPico, namaVideoJalan, out mrMemeJalan);
        SiapkanVideoWebGL(ref pemutarVideoMemePico, objekVideoMemePico, namaVideoCuriga, out mrMemeCuriga);
        SiapkanVideoWebGL(ref vpMemeKabur, objekVideoMemeKabur, namaVideoKabur, out mrMemeKabur);
        SiapkanVideoWebGL(ref vpSummon, objekVideoSummon, namaVideoSummon, out mrSummon);

        if (renderPico != null)
        {
            renderPico.enabled = true; 
        }

        if (fileMp3Hehe != null)
        {
            audioSourceHehe = gameObject.AddComponent<AudioSource>();
            audioSourceHehe.clip = fileMp3Hehe;
            audioSourceHehe.loop = true;
            audioSourceHehe.playOnAwake = false;
        }

        targetWaktuBom = Random.Range(3f, 5f);
        timerBom = 0f;

        TentukanTitikPatroliBaru();

        if (SceneManager.GetActiveScene().name == "GameplayHard")
        {
            StartCoroutine(SummonOpening());
        }
    }

    void SiapkanVideoWebGL(ref VideoPlayer vp, GameObject objekVideo, string namaFile, out MeshRenderer mr)
    {
        mr = null;
        if (objekVideo != null)
        {
            objekVideo.SetActive(false);

            if (vp == null)
            {
                vp = objekVideo.GetComponent<VideoPlayer>();
            }

            mr = objekVideo.GetComponent<MeshRenderer>();

            if (vp != null)
            {
                vp.source = VideoSource.Url;
                vp.url = Path.Combine(Application.streamingAssetsPath, namaFile);
                vp.playOnAwake = false;
                vp.audioOutputMode = VideoAudioOutputMode.None; // Paksa Bisu
                vp.Stop();
            }

            if (mr != null)
            {
                mr.enabled = false;
            }
        }
    }

    void Update()
    {
        UpdatePosisiVideoMenempelPico();

        if (sedangSummon)
        {
            return;
        }

        if (skripKucel == null || targetKucel == null)
        {
            return;
        }

        if (!picoSudahBangun)
        {
            if (KucelController.ucelSudahGerak)
            {
                picoSudahBangun = true;
                MulaiVideoJalan();
            }
            else
            {
                return; 
            }
        }

        if (skripKucel.isTerjebak && skripKucel.sedangDiKolam)
        {
            if (!sedangKabur && statusSaatIni != StatusPico.Kaget)
            {
                float speedPredator = kecepatanPatroli * 2f; 
                Vector3 posisiKucelAmanZ = new Vector3(targetKucel.position.x, targetKucel.position.y, transform.position.z);
                
                transform.position = Vector3.MoveTowards(transform.position, posisiKucelAmanZ, speedPredator * Time.deltaTime);
                BalikBadan(targetKucel.position.x);
                return; 
            }
        }

        if (statusSaatIni != StatusPico.Kaget)
        {
            if (skripKucel.sedangDiKardus && statusSaatIni != StatusPico.Curiga)
            {
                statusSaatIni = StatusPico.Curiga;
                MulaiVideoCuriga();
            }
            else if (!skripKucel.sedangDiKardus && statusSaatIni == StatusPico.Curiga)
            {
                statusSaatIni = StatusPico.PatroliAcak;
                MulaiVideoJalan();
                TentukanTitikPatroliBaru();
            }
        }

        switch (statusSaatIni)
        {
            case StatusPico.PatroliAcak:
                AksiPatroli();
                ProsesJatuhkanBom();
                break;
            case StatusPico.Mengejar:
                AksiKejar();
                break;
            case StatusPico.Curiga:
                AksiCuriga();
                ProsesJatuhkanBom();
                break;
            case StatusPico.Kaget:
                break;
        }

        if (SceneManager.GetActiveScene().name == "GameplayHard")
        {
            if (statusSaatIni == StatusPico.Curiga && !isKentut && Random.value < peluangKentut) 
            {
                StartCoroutine(ProsesKentut());
            }
        }
    }

    void UpdatePosisiVideoMenempelPico()
    {
        if (objekVideoMemeJalanPico != null)
        {
            objekVideoMemeJalanPico.transform.localPosition = posisiOffsetVideo;
        }

        if (objekVideoMemePico != null)
        {
            objekVideoMemePico.transform.localPosition = posisiOffsetVideo;
        }

        if (objekVideoMemeKabur != null)
        {
            objekVideoMemeKabur.transform.localPosition = posisiOffsetVideo;
        }

        if (objekVideoSummon != null)
        {
            objekVideoSummon.transform.localPosition = posisiOffsetVideo;
        }
    }

    void AksiPatroli()
    {
        transform.rotation = Quaternion.identity; 

        if (pemutarVideoMemeJalanPico != null && objekVideoMemeJalanPico != null && objekVideoMemeJalanPico.activeSelf)
        {
            if (!pemutarVideoMemeJalanPico.isPlaying)
            {
                pemutarVideoMemeJalanPico.Play();
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, titikTujuanPatroli, kecepatanPatroli * Time.deltaTime);
        BalikBadan(titikTujuanPatroli.x);

        if (Vector3.Distance(transform.position, titikTujuanPatroli) < 0.2f)
        {
            TentukanTitikPatroliBaru();
        }

        if (!skripKucel.sedangStealth && !skripKucel.sedangDiKardus)
        {
            if (Vector3.Distance(transform.position, targetKucel.position) <= jarakMelihat)
            {
                statusSaatIni = StatusPico.Mengejar;
            }
        }
    }

    void ProsesJatuhkanBom()
    {
        if (modeBawaBom && prefabBom != null && !sedangKabur)
        {
            timerBom += Time.deltaTime;

            if (timerBom >= targetWaktuBom)
            {
                timerBom = 0f;
                
                if (maksimalBom > 3)
                {
                    targetWaktuBom = Random.Range(1f, 2.5f); 
                }
                else
                {
                    targetWaktuBom = Random.Range(3f, 5f); 
                }

                JebakanBom[] bomDiMap = FindObjectsByType<JebakanBom>(FindObjectsInactive.Exclude);
                
                if (bomDiMap.Length < maksimalBom)
                {
                    Vector3 targetLemparan = transform.position;
                    bool posisiAmanDariKolam = false;
                    int batasMaksimalMencari = 15; 
                    int hitungPercobaan = 0;

                    while (!posisiAmanDariKolam && hitungPercobaan < batasMaksimalMencari)
                    {
                        hitungPercobaan++;
                        float lemparanX = Random.Range(-8f, -2f); 
                        float lemparanY = Random.Range(-1.5f, 1.5f); 
                        targetLemparan = transform.position + new Vector3(lemparanX, lemparanY, 0);

                        targetLemparan.x = Mathf.Clamp(targetLemparan.x, -11f, 11f);
                        targetLemparan.y = Mathf.Clamp(targetLemparan.y, -6f, 6f);

                        Collider2D objekTerdeteksi = Physics2D.OverlapPoint(targetLemparan);

                        if (objekTerdeteksi != null)
                        {
                            if (objekTerdeteksi.CompareTag("Pool") || 
                                objekTerdeteksi.gameObject.name.ToLower().Contains("kolam") || 
                                objekTerdeteksi.gameObject.name.ToLower().Contains("pool"))
                            {
                                continue;
                            }
                        }
                        posisiAmanDariKolam = true;
                    }

                    Vector3 posisiSpawn = transform.position;
                    posisiSpawn.x -= 0.5f; 

                    GameObject bomBaru = Instantiate(prefabBom, posisiSpawn, Quaternion.identity);
                    StartCoroutine(AnimasiLemparBom(bomBaru, targetLemparan));
                }
            }
        }
    }

    IEnumerator AnimasiLemparBom(GameObject bom, Vector3 targetPos)
    {
        Vector3 posisiAwal = bom.transform.position;
        float durasiLemparan = 0.5f; 
        float waktu = 0f;
        float tinggiLemparan = 2.5f; 

        Collider2D colBom = bom.GetComponent<Collider2D>();

        if (colBom != null)
        {
            colBom.enabled = false;
        }

        while (waktu < durasiLemparan)
        {
            if (bom == null)
            {
                yield break; 
            }

            waktu += Time.deltaTime;
            float progress = waktu / durasiLemparan;

            Vector3 posisiLinear = Vector3.Lerp(posisiAwal, targetPos, progress);
            float ketinggian = Mathf.Sin(progress * Mathf.PI) * tinggiLemparan;
            
            bom.transform.position = posisiLinear + new Vector3(0, ketinggian, 0);

            yield return null;
        }

        if (bom != null)
        {
            bom.transform.position = targetPos;

            if (colBom != null)
            {
                colBom.enabled = true; 
            }
        }
    }

    void AksiKejar()
    {
        transform.rotation = Quaternion.identity; 

        if (sedangKabur || targetKucel == null)
        {
            return;
        }

        if (skripKucel.sedangStealth)
        {
            statusSaatIni = StatusPico.PatroliAcak;
            TentukanTitikPatroliBaru();
            return;
        }

        Vector3 posisiKucelAmanZ = new Vector3(targetKucel.position.x, targetKucel.position.y, transform.position.z);

        transform.position = Vector3.MoveTowards(transform.position, posisiKucelAmanZ, kecepatanKejar * Time.deltaTime);
        BalikBadan(targetKucel.position.x);

        if (!sedangKabur && Vector3.Distance(transform.position, posisiKucelAmanZ) <= jarakTangkap)
        {
            skripKucel.TertangkapPico();
        }
    }

    void AksiCuriga()
    {
        if (targetKucel == null)
        {
            return;
        }

        if (skripKucel.sedangDiKardus)
        {
            Vector3 posisiKucelAmanZ = new Vector3(targetKucel.position.x, targetKucel.position.y, transform.position.z);
            float jarakSaatIni = Vector3.Distance(transform.position, posisiKucelAmanZ);
            
            if (jarakSaatIni < 6f)
            {
                Vector3 arahMenjauh = (transform.position - posisiKucelAmanZ).normalized;
                
                if (arahMenjauh == Vector3.zero)
                {
                    arahMenjauh = Vector3.right;
                }

                float speedKabur = 1.25f; 
                Vector3 targetPosisi = transform.position + (arahMenjauh * speedKabur * Time.deltaTime);

                targetPosisi.z = transform.position.z;
                targetPosisi.x = Mathf.Clamp(targetPosisi.x, minX, maxX);
                targetPosisi.y = Mathf.Clamp(targetPosisi.y, minY, maxY);

                transform.position = targetPosisi;
                BalikBadan(targetPosisi.x);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, titikTujuanPatroli, kecepatanPatroli * Time.deltaTime);
                BalikBadan(titikTujuanPatroli.x);

                if (Vector3.Distance(transform.position, titikTujuanPatroli) < 0.2f)
                {
                    TentukanTitikPatroliBaru();
                }
            }
        }
        else
        {
            statusSaatIni = StatusPico.PatroliAcak;
            MulaiVideoJalan();
            TentukanTitikPatroliBaru();
        }

        float angle = Mathf.Sin(Time.time * (kecepatanGoyangPico * 1.5f)) * sudutGoyangPico;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // =======================================================
    // MESIN SWAP INSTAN ANTI-GLITCH (TIDAK ADA JEDA HITAM)
    // =======================================================
    void MulaiVideoJalan()
    {
        if (audioMemeCuriga != null)
        {
            audioMemeCuriga.Stop();
        }

        if (audioSourceHehe != null)
        {
            audioSourceHehe.Stop();
        }

        if (transisiBerjalan != null)
        {
            StopCoroutine(transisiBerjalan);
        }

        transisiBerjalan = StartCoroutine(TransisiAntiGlitch(pemutarVideoMemeJalanPico, objekVideoMemeJalanPico, mrMemeJalan));
    }

    void MulaiVideoCuriga()
    {
        if (audioMemeCuriga != null)
        {
            audioMemeCuriga.loop = true;

            if (!audioMemeCuriga.isPlaying)
            {
                audioMemeCuriga.Play();
            }
        }

        if (transisiBerjalan != null)
        {
            StopCoroutine(transisiBerjalan);
        }

        transisiBerjalan = StartCoroutine(TransisiAntiGlitch(pemutarVideoMemePico, objekVideoMemePico, mrMemeCuriga));
    }

    IEnumerator TransisiAntiGlitch(VideoPlayer vpTarget, GameObject objTarget, MeshRenderer mrTarget)
    {
        if (vpTarget == null || objTarget == null)
        {
            yield break;
        }

        // TAHAP 1: AKTIFKAN OBJEK TAPI MESH RENDERER MATI
        objTarget.SetActive(true);

        if (mrTarget != null)
        {
            mrTarget.enabled = false;
        }

        // TAHAP 2: SIAPKAN VIDEO DI BELAKANG LAYAR
        if (!vpTarget.isPrepared)
        {
            vpTarget.Prepare();

            while (!vpTarget.isPrepared)
            {
                yield return null;
            }
        }

        vpTarget.time = 0;
        vpTarget.Play();

        // TAHAP 3: TUNGGU TEKSTUR SIAP (0.15 Detik)
        // Selama menunggu, gambar lama masih menempel, tidak ada layar hitam.
        yield return new WaitForSeconds(0.15f);

        // TAHAP 4: SWAP INSTAN
        if (mrTarget != null)
        {
            mrTarget.enabled = true;
        }

        if (renderPico != null)
        {
            renderPico.enabled = false;
        }
        
        if (vpTarget != pemutarVideoMemeJalanPico)
        {
            MatikanKlipLama(pemutarVideoMemeJalanPico, objekVideoMemeJalanPico, mrMemeJalan);
        }

        if (vpTarget != pemutarVideoMemePico)
        {
            MatikanKlipLama(pemutarVideoMemePico, objekVideoMemePico, mrMemeCuriga);
        }
    }

    void MatikanKlipLama(VideoPlayer vp, GameObject obj, MeshRenderer mr)
    {
        if (mr != null)
        {
            mr.enabled = false;
        }

        if (obj != null)
        {
            obj.SetActive(false);
        }

        if (vp != null)
        {
            vp.Stop();
        }
    }
    // =======================================================

    public void KenaJumpscare()
    {
        if (sedangKabur)
        {
            return;
        }

        sedangKabur = true;
        statusSaatIni = StatusPico.Kaget;
        Time.timeScale = 1f;

        StartCoroutine(ProsesKaburDramatis());
    }

    IEnumerator ProsesKaburDramatis()
    {
        transform.localScale = new Vector3(1f, 1f, 1f);

        if (objekVideoMemeKabur != null && vpMemeKabur != null)
        {
            objekVideoMemeKabur.SetActive(true);

            if (mrMemeKabur != null)
            {
                mrMemeKabur.enabled = false; 
            }

            vpMemeKabur.enabled = true;
            vpMemeKabur.isLooping = false;

            vpMemeKabur.Prepare();

            while (!vpMemeKabur.isPrepared)
            {
                yield return null;
            }

            vpMemeKabur.Play(); 
            yield return new WaitForSeconds(0.15f); 
            
            vpMemeKabur.Pause(); 
            vpMemeKabur.time = 0; 
            
            if (mrMemeKabur != null)
            {
                mrMemeKabur.enabled = true; 
            }
        }

        MatikanKlipLama(pemutarVideoMemeJalanPico, objekVideoMemeJalanPico, mrMemeJalan);
        MatikanKlipLama(pemutarVideoMemePico, objekVideoMemePico, mrMemeCuriga);

        if (renderPico != null)
        {
            renderPico.enabled = false;
        }

        if (audioKaburSource != null)
        {
            audioKaburSource.loop = true; 
            audioKaburSource.Play();
        }

        MunculkanPortal();

        if (targetTitikKabur != null)
        {
            while (Vector3.Distance(transform.position, targetTitikKabur.position) > 0.2f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetTitikKabur.position, kecepatanKabur * Time.unscaledDeltaTime);
                float angle = Mathf.Sin(Time.time * (kecepatanGoyangPico * 1.5f)) * sudutGoyangPico;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
                
                yield return null;
            }

            transform.rotation = Quaternion.identity;

            if (audioKaburSource != null)
            {
                audioKaburSource.time = 0f; 
                audioKaburSource.loop = false; 
                audioKaburSource.Play();
            }

            if (vpMemeKabur != null)
            {
                vpMemeKabur.Play(); 
                float durasiVideo = (float)vpMemeKabur.length;

                if (durasiVideo <= 0f)
                {
                    durasiVideo = 2f;
                }

                yield return new WaitForSecondsRealtime(durasiVideo);
            }
            else
            {
                yield return new WaitForSecondsRealtime(2f);
            }
        }
        
        Destroy(gameObject);
    }

    void MunculkanPortal()
    {
        if (portalMenang != null)
        {
            portalMenang.SetActive(true);
        }
    }

    void TentukanTitikPatroliBaru()
    {
        float acakX = Random.Range(minX, maxX);
        float acakY = Random.Range(minY, maxY);
        titikTujuanPatroli = new Vector3(acakX, acakY, transform.position.z);
    }

    void BalikBadan(float targetX)
    {
        if (targetX > transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (targetX < transform.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void MasukKolam(float multiplier)
    {
        if (sedangKabur || statusSaatIni == StatusPico.Kaget)
        {
            return; 
        }

        if (sedangDiKolam)
        {
            return;
        }

        sedangDiKolam = true;
        kecepatanPatroliAwal = kecepatanPatroli;
        kecepatanKejarAwal = kecepatanKejar;

        kecepatanPatroli *= multiplier;
        kecepatanKejar *= multiplier;
    }

    public void KeluarKolam()
    {
        if (!sedangDiKolam)
        {
            return;
        }

        sedangDiKolam = false;
        transform.rotation = Quaternion.identity;
        
        kecepatanPatroli = kecepatanPatroliAwal; 
        kecepatanKejar = kecepatanKejarAwal;
    }

    public void BerhentiMengejar()
    {
        statusSaatIni = StatusPico.PatroliAcak; 
        
        if (BGMManager.instance != null)
        {
            BGMManager.instance.ResumeBGM();
        }
    }

    IEnumerator SummonOpening()
    {
        sedangSummon = true; 

        yield return new WaitForSeconds(1f); 

        if (objekVideoSummon != null && vpSummon != null) 
        {
            objekVideoSummon.SetActive(true);

            if (mrSummon != null)
            {
                mrSummon.enabled = false; 
            }

            vpSummon.Prepare();

            while (!vpSummon.isPrepared)
            {
                yield return null;
            }
            
            vpSummon.Play();
            yield return new WaitForSeconds(0.15f); 
            
            if (mrSummon != null)
            {
                mrSummon.enabled = true; 
            }

            if (renderPico != null)
            {
                renderPico.enabled = false; 
            }
        }
        else
        {
            if (renderPico != null)
            {
                renderPico.enabled = false;
            }
        }

        if (prefabUlarBoss != null)
        {
            GameObject ular = Instantiate(prefabUlarBoss, transform.position, Quaternion.identity);
            KucelController kucel = Object.FindAnyObjectByType<KucelController>();
            
            if (kucel != null && kucel.objekKardus != null)
            {
                ular.GetComponent<global::UlarJebakan>().targetKardus = kucel.objekKardus;
            }
        }

        if (objekVideoSummon != null && vpSummon != null)
        {
            float durasiVideo = (float)vpSummon.length;

            if (durasiVideo <= 0f)
            {
                durasiVideo = 2f; 
            }

            yield return new WaitForSeconds(durasiVideo);
        }
        else
        {
            yield return new WaitForSeconds(2f); 
        }

        MatikanKlipLama(vpSummon, objekVideoSummon, mrSummon);
        sedangSummon = false;

        if (!picoSudahBangun)
        {
            if (renderPico != null)
            {
                renderPico.enabled = true;
            }
        } 
        else
        {
            MulaiVideoJalan();
        }
    }

    IEnumerator ProsesKentut()
    {
        isKentut = true;
        
        if (objekVideoMemePico != null)
        {
            if (mrMemeCuriga != null)
            {
                mrMemeCuriga.enabled = false;
            }
        }

        if (spriteKentut != null)
        {
            spriteKentut.enabled = true; 
        }

        if (audioKentut != null)
        {
            audioKentut.Play(); 
        }

        if (skripKucel != null)
        {
            skripKucel.ReaksiJijik(); 
        }

        float kecepatanAsli = skripKucel.moveSpeed;
        skripKucel.moveSpeed = kecepatanAsli * 0.3f; 

        yield return new WaitForSeconds(2f); 
        
        skripKucel.moveSpeed = kecepatanAsli;

        if (spriteKentut != null)
        {
            spriteKentut.enabled = false; 
        }
        
        if (statusSaatIni == StatusPico.Curiga && objekVideoMemePico != null)
        {
            if (mrMemeCuriga != null)
            {
                mrMemeCuriga.enabled = true;
            }
        }
        
        yield return new WaitForSeconds(5f); 
        isKentut = false;
    }
}