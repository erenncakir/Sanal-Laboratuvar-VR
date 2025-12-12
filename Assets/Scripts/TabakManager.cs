using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TabakManager : MonoBehaviour
{
    public GameObject SesObjesi;
    public GameObject SesObjesi2;
    public GameObject txt;
    public float anlikSure;
    public AudioSource seskontrol;
    public AudioSource seskontrol2;
    public void Awake()
    {
        seskontrol = SesObjesi.GetComponent<AudioSource>();
        seskontrol.Stop();
        seskontrol2 = SesObjesi2.GetComponent<AudioSource>();
        seskontrol2.Stop();

    }

    public IEnumerator Zamanlayici(float beklemeSuresi = 3)
    {
        anlikSure = beklemeSuresi;
        while (anlikSure > 0)
        {
            yield return new WaitForSeconds(1.0f);
            anlikSure--;
        }
    }

    private void OnTriggerEnter(Collider kap)
    {
        var renderer = kap.GetComponent<Renderer>();
        
        if (kap.gameObject.tag == "tutamac" && anlikSure==0)
        {
            
           // GetComponent<Renderer>().material.color = kap.GetComponent<Renderer>().material.color;  // Color.red;
            txt.GetComponent<TextMesh>().text = kap.GetComponent<FileManager>().phDegeri.ToString();
            if (txt.GetComponent<TextMesh>().text == "pH 2.2")
            {
                GetComponent<Renderer>().material.color = Color.red;
                seskontrol2.Play();
            }
            if (txt.GetComponent<TextMesh>().text == "pH 7.4")
            {
                GetComponent<Renderer>().material.color = Color.cyan;
                seskontrol.Play();
            }
            if (txt.GetComponent<TextMesh>().text == "pH 12")
            {
                GetComponent<Renderer>().material.color = Color.blue;
                seskontrol.Play();
            }
            StartCoroutine(Zamanlayici());

        }
    }
}
