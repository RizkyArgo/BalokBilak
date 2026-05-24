using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMove : MonoBehaviour
{
    [Header("Pengaturan Pergerakan")]
    public float speed;
    private Vector3 startPos;
    public float totalLebarPanggung = 34.5f; 

    [Header("Manajemen Level")]
    public GameObject canvasAwal; 
    public GameObject canvasLoading; // Slot untuk Loading Bar
    public SpawnManager scriptSpawnManager; 

    private bool isPlaying = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isPlaying)
        {
            // Pergerakan Background ke Kanan
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            
            // Loop Panggung
            if (transform.position.x >= startPos.x + totalLebarPanggung)
            {
                float sisaJarak = transform.position.x - (startPos.x + totalLebarPanggung);
                transform.position = new Vector3(startPos.x + sisaJarak, startPos.y, startPos.z);
            }
        }
    }

    // FUNGSI INI DIHUBUNGKAN KE TOMBOL HIDDEN DI DALAM LOADING BAR
    public void MulaiGameSetelahLoading()
    {
        if (canvasLoading != null) canvasLoading.SetActive(false);
        if (canvasAwal != null) canvasAwal.SetActive(false);
        
        isPlaying = true;
        StartCoroutine(MulaiLevelRintangan());
    }

    public void ResetGame()
    {
        isPlaying = false;
        StopAllCoroutines();
    }

    IEnumerator MulaiLevelRintangan()
    {
        yield return new WaitForSeconds(6f); // Lari santai 6 detik
        if (scriptSpawnManager != null)
        {
            scriptSpawnManager.MulaiSpawn();
        }
    }
}