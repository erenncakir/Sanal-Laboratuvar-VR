using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patlama : MonoBehaviour
{

    public GameObject SesObjesi;
    public AudioSource seskontrol;
    //[SerializeField]
    //AudioSource benimKlibim;
    public AudioClip otherClip;


    bool sesAcikmiKapalimi;
    public float delay;
    public GameObject Go;
    public GameObject GoAciklama;
    public ParticleSystem part1;
    public ParticleSystem part2;
    public ParticleSystem part3;

    bool reaksiyonBir=false;
    bool reaksiyonIki = false;
    bool reaksiyonUc = false;
    float zamanlayici;
    bool temaskontrol = false;

    public void Awake()
    {
        seskontrol = SesObjesi.GetComponent<AudioSource>();
        seskontrol.Pause();

    }

     
    public void SesAcKapat()
    {
        sesAcikmiKapalimi = !sesAcikmiKapalimi;
        if (sesAcikmiKapalimi)
        {
            seskontrol.Play();
        }else {
            seskontrol.Pause();
        }
    }


    void Start()
    {
        part1.Stop();
        part2.Stop();
        part3.Stop();
        zamanlayici= delay;
       
    }

    private void OnTriggerEnter(Collider kap)
    {

        if (kap.gameObject.tag == "sodyum")
        {                      
            part1.Play();
            GoAciklama.SetActive(false);
            temaskontrol = true;
            

        }
    }
    void Update()
    {
        Debug.Log(zamanlayici);
        if (temaskontrol)
        {
            zamanlayici = zamanlayici - Time.deltaTime;
           
        }
        if (zamanlayici<=20f && !reaksiyonBir)
        {
            part1.Stop();            
            part2.Play();            
            reaksiyonBir = true;
            Go.GetComponent<Renderer>().enabled = false;
        }
        if (zamanlayici <= 18f && !reaksiyonIki)
        {
            part2.Stop();            
            part3.Play();            
            reaksiyonIki= true;
        }
        if (zamanlayici<= 15f && !reaksiyonUc)
        {
            part3.Stop();            
            //Explote();
            reaksiyonUc = true;
            seskontrol.Play();

        }

    }
   /*void Explote()
    {
        Debug.Log("BITTI");
        seskontrol.Play();
    }*/
}
