using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;


public class elisa_Test_Sonasama : MonoBehaviour
{
    public GameObject mikroPlaka;
    public TextAsset xmlRawFile2;
    public Text uiText;

    int btnID;
    public GameObject gelenVeri;

    private void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "elisatest")
        {
            mikroPlaka.SetActive(false);

            
        }
    }
}
