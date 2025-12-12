using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class duzluk : MonoBehaviour
{
    public GameObject kaaan, KOL2,cop,igne,pamuk;
    
    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "gave")
        {
            KOL2.SetActive(false);
            kaaan.SetActive(true);
            cop.SetActive(true);
        }
        if(col.gameObject.tag == "cop")
        {
            igne.SetActive(false);
            pamuk.SetActive(true);
            
        }
    }
}
