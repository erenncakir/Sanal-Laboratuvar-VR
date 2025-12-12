using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TabakManager3 : MonoBehaviour
{
    public GameObject txt;
    private void OnTriggerEnter(Collider kap)
    {
        var renderer = kap.GetComponent<Renderer>();
        if (kap.gameObject.tag == "tutamac")
        {
            print("dokundu");
            GetComponent<Renderer>().material.color = kap.GetComponent<Renderer>().material.color;//Color.magenta;
            txt.GetComponent<TextMesh>().text = "12 PH";

        }
    }
}
