using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatasKanan : MonoBehaviour
{
    public GameObject kalah; // Canvas menu kalahmu
    public SpawnManager scriptSpawnManager; // Referensi ke SpawnManager

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Mengecek apakah yang menyentuh batas adalah durian
        if (collision.CompareTag("duren"))
        {
            // 1. Munculkan menu kalah
            if (kalah != null)
            {
                kalah.SetActive(true);
            }

            // 2. Berhentikan spawn rintangan agar tidak terus muncul di layar kalah
            if (scriptSpawnManager != null)
            {
                scriptSpawnManager.HentikanSpawn();
            }
            
            // Opsional: Hentikan waktu supaya game benar-benar pause
            Time.timeScale = 0f;
        }
        else if (collision.CompareTag("koin"))
        {
            Destroy(gameObject);
        }
        
    }
}