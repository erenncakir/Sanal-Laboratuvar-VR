using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class butonDokanma : MonoBehaviour
{
    public void OnTriggerEnter(Collider col)
    {
        if(col.gameObject.tag == "btn1")
        {
            Debug.Log("değdi");
        }
    }
}
