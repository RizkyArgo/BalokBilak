using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] prefabs;
    public float intervalSpawn = 0.8f;
    
    private bool bisaSpawn = false;
    private bool coroutineSedangJalan = false; // Kunci pengaman ekstra

    public void MulaiSpawn()
    {
        bisaSpawn = true;
        
        // JIKA coroutine belum berjalan, baru boleh dinyalakan (biar tidak tumpang tindih)
        if (!coroutineSedangJalan)
        {
            StartCoroutine(spawnRandom());
        }
    }

    public void HentikanSpawn()
    {
        bisaSpawn = false;
        coroutineSedangJalan = false;
        StopAllCoroutines(); // Memaksa semua perulangan spawn yang tersisa langsung mati
    }

    IEnumerator spawnRandom()
    {
        coroutineSedangJalan = true;

        while (bisaSpawn)
        {
            int indexAcak = Random.Range(0, prefabs.Length);
            
            float posisiKiriX = Random.Range(-16f, -12f); 
            Vector3 posisiBaru = new Vector3(posisiKiriX, -3f, 0);
            
            if (bisaSpawn)
            {
                Instantiate(prefabs[indexAcak], posisiBaru, Quaternion.identity);
            }

            // Letakkan yield di paling bawah agar jeda 0.8 detik terasa akurat setelah objek lahir
            yield return new WaitForSeconds(intervalSpawn);
        }

        coroutineSedangJalan = false;
    }
}