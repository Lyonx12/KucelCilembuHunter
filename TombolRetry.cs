using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Wajib ditambahkan untuk Coroutine

public class TombolRetry : MonoBehaviour
{
    // Fungsi ini harus berstatus 'public' biar bisa dibaca oleh UI Button
    public void RestartLevel()
    {
        // Jaga-jaga: Kembalikan waktu ke normal (1f) 
        // Takutnya game kamu sempet ke-pause (timeScale = 0) pas KenaJumpscare atau Win
        Time.timeScale = 1f; 

        // Jalankan proses muat ulang secara asinkron (Anti-Freeze)
        StartCoroutine(LoadSceneAsinkron(SceneManager.GetActiveScene().buildIndex));
    }

    // --- COROUTINE OPTIMASI WEBGL ---
    private IEnumerator LoadSceneAsinkron(int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        
        // Biarkan Unity mencicil loading di latar belakang tanpa bikin browser freeze
        while (!operation.isDone)
        {
            yield return null;
        }
    }
}