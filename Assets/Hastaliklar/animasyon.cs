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
        
        if (col.gameObject.tag == "btn1" || col.gameObject.tag == "btn2" || col.gameObject.tag == "btn3" )
        {
            Debug.Log("çalışıyor");
            animator.SetTrigger("Start");
        }
    }
        
    
}
