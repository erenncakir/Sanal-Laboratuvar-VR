using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class inkubedeney : MonoBehaviour
{
    public GameObject kapak, plaka,karistimeTupu;
    void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "kapakinkube")
        {
            kapak.SetActive(true);
            plaka.SetActive(false);
            karistimeTupu.SetActive(false);
        }
    }
}
