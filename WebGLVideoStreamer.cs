using UnityEngine;
using UnityEngine.Video;

public class WebGLVideoStreamer : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    
    [Header("Pengaturan Video")]
    [Tooltip("Tulis nama file video di folder StreamingAssets beserta formatnya (contoh: loading.mp4)")]
    public string namaFileVideo;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        
        if (videoPlayer == null)
        {
            Debug.LogError("Waduh! Skrip ini harus ditempel di objek yang punya Video Player!");
            return;
        }

        // 1. Paksa sistem menggunakan mode URL (Sesuai tutorial WebGL)
        videoPlayer.source = VideoSource.Url;

        // 2. Rumus sakti untuk mengambil video dari folder StreamingAssets di internet
        string jalurVideo = Application.streamingAssetsPath + "/" + namaFileVideo;
        videoPlayer.url = jalurVideo;

        // 3. Siapkan video terlebih dahulu agar tidak patah-patah atau stuck
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += MulaiPutarVideo;
    }

    void MulaiPutarVideo(VideoPlayer vp)
    {
        vp.Play();
    }
}