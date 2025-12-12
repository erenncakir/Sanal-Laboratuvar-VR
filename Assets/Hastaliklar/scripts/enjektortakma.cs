using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enjektortakma : MonoBehaviour
{
    public GameObject enjektor,enjektor2;

    private void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "kol")
        {
            enjektor.SetActive(true);
            enjektor2.SetActive(false);
        }
    }
}
