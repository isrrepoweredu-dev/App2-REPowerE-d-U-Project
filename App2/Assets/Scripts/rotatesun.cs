using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotatesun : MonoBehaviour
{
    // Set the rotation speed
    public float rotationSpeed = 2f;

    void Update()
    {
        // Rotate the object around its Z-axis
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
