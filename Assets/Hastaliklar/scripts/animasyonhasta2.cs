using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animasyonhasta2 : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void OnTriggerEnter(Collider col)
    {

        if (col.gameObject.tag == "btn2")
        {
            animator.SetTrigger("devam");
        }
    }
}
