using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGround : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxFactor = 0.5f;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        float parallax = Camera.main.transform.position.x * parallaxFactor;
        float newX = startPos.x + parallax;

        newX = Mathf.Round(newX * 100f) / 100f;

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}
