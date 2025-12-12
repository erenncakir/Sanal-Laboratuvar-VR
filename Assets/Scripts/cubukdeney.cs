using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cubukdeney : MonoBehaviour
{
    public GameObject kol2,kup,cam,gave;
    
    void OnTriggerEnter(Collider x) {
        if(x.gameObject.tag=="kol"){
            kol2.SetActive(true);
            kup.SetActive(true);
            gave.SetActive(true);
        }
        
    }
}
