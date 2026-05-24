using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hapus : MonoBehaviour
{
    void Update()
    {
        // Jika rintangan sudah lolos jauh ke KANAN layar, hapus objeknya
    
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}