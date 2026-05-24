using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float posisiSemulaY;
    private float posisiSemulaX; // Kita simpan X awal di sini
    
    [Header("Pengaturan Jalur")]
    public float jarakPindahJalur = 3.5f; 
    public float kecepatanPindah = 15f; 

    [Header("Komponen UI & Manager")]
    public GameObject kanvas; 
    public SpawnManager scriptSpawnManager;

    private float targetY;

    void Start()
    {
        // Menyimpan posisi X dan Y saat game pertama kali dimulai
        posisiSemulaY = transform.position.y;
        posisiSemulaX = transform.position.x; // <--- Kuncinya di sini
        targetY = posisiSemulaY;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            targetY = posisiSemulaY + jarakPindahJalur; 
        }
        else
        {
            targetY = posisiSemulaY; 
        }

        // Pergerakan Y tetap mulus dengan Lerp
        float currentY = Mathf.Lerp(transform.position.y, targetY, kecepatanPindah);
        
        // PENTING: Saat menetapkan transform.position, gunakan posisiSemulaX 
        // agar X tidak pernah berubah meskipun game berjalan
        transform.position = new Vector3(posisiSemulaX, currentY, transform.position.z);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("koin"))
        {
            if (kanvas != null) kanvas.SetActive(true);
            if (scriptSpawnManager != null) scriptSpawnManager.HentikanSpawn();
            this.enabled = false; 
        }
    }
}