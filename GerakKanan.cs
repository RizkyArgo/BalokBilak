using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GerakKanan : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Tetap bergerak ke KANAN mengikuti tema reverse gamemu
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}