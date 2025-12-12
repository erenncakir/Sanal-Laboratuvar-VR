using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FileManager : MonoBehaviour
{
    private GameObject[] dokunma_uclari;
    public string phDegeri;
    private void OnTriggerExit(Collider col)
    {

        var renderer = col.GetComponent<Renderer>();
        phDegeri = col.gameObject.tag;

        if (renderer != null && col.gameObject.tag != "tabak")
        {
            GetComponent<Renderer>().material.color = renderer.material.color;
        }
        if (col.gameObject.tag == "tabak")
        {
            dokunma_uclari = GameObject.FindGameObjectsWithTag("tutamac");
            foreach (GameObject x in dokunma_uclari)
            {
               x.GetComponent<Renderer>().material.color = Color.white;
            }
        }
        Debug.Log(phDegeri);
    }
}
