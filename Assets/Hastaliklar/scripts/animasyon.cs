using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animasyon : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void OnTriggerEnter(Collider col)
    {
        
        if (col.gameObject.tag == "btn1")
        {
            animator.SetTrigger("Start");
        }
    }
        
    
}
