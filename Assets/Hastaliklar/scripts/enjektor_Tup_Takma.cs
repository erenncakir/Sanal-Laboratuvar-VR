using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enjektor_Tup_Takma : MonoBehaviour
{
    public GameObject tup, tup2,enjektor,enjektor2;
    private void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "koljektor")
        {
            tup.SetActive(true);
            tup2.SetActive(false);
            enjektor.SetActive(true);
        }
    }
}
