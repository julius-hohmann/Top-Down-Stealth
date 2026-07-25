using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    private Rigidbody rb;

    public float speed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        float moveHorizontal = 0f;
        float moveVertical = 0f;

        if (Keyboard.current.dKey.isPressed) 
            moveHorizontal = 1f;
        if (Keyboard.current.aKey.isPressed) 
            moveHorizontal = -1f;
        if (Keyboard.current.wKey.isPressed) 
            moveVertical = 1f;
        if (Keyboard.current.sKey.isPressed) 
            moveVertical = -1f;


        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;
        rb.linearVelocity = movement * speed;
    }
}
