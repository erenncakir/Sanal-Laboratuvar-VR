using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlevTupu : MonoBehaviour
{
    public bool durum = false;
    public GameObject alevTupu;

    public float anlikSure;
    public ParticleSystem part1;

    void Start()
    {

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
        if (anlikSure == 0 && durum == false)
        {
            alevTupu.SetActive(true);
            durum = true;

            StartCoroutine(Zamanlayici());
            Debug.Log("Alev Tüpü : " + alevTupu.activeInHierarchy);

        }
        else if (anlikSure == 0 && durum == true)
        {
            alevTupu.SetActive(false);
            durum = false;
            StartCoroutine(Zamanlayici());
            Debug.Log("Alev Tüpü : " + alevTupu.activeInHierarchy);

        }
    }

    private void OnTriggerStay(Collider kap)
    {
        if (kap.gameObject.tag == "TupTutucu" && alevTupu.activeInHierarchy)
        {
            
            Debug.Log("Oldu");

        }
        if (kap.gameObject.tag == "Tutamac" && alevTupu.activeInHierarchy)
        {

            Debug.Log("BAKIR");

        }
    }
}