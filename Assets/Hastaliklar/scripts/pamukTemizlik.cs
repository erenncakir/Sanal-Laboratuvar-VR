using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pamukTemizlik : MonoBehaviour
{
    public GameObject kans,pamuk,tuperack,cop;
    void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "kan")
        {
            kans.SetActive(false);
        }
        if (x.gameObject.tag == "cop")
        {
            pamuk.SetActive(false);
            tuperack.SetActive(true);
            cop.SetActive(false);
        }
    }
}
