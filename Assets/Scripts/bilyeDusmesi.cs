using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bilyeDusmesi : MonoBehaviour
{
    /* private Rigidbody rb;
     public float moveSpeed;
     public float gravity;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(horizontal, 0.0f, vertical);



        rb.velocity = new Vector3(0.0f,0.001f,0.0f);

    }*/
    private Rigidbody rb;
    public int moveSpeed=5;
    public int gravity;
    float zamanlayici=50;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
        void FixedUpdate()
    {/*/
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(horizontal, 0.0f, vertical);

        rb.velocity = movement.normalized * moveSpeed * Time.deltaTime;*/

        rb.velocity = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));                 
        zamanlayici = zamanlayici - Time.deltaTime;
        if (zamanlayici >= 45f)
        {
            rb.velocity = new Vector3(0,-0.01f, 0);
        }
        if (zamanlayici < 45f && zamanlayici >35f)
        {
            rb.velocity = new Vector3(0, -0.09f, 0);
        }




    }



}
