using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class bilyedeney : MonoBehaviour
{
    public Rigidbody rb;
    float timer1 = 0.0f;
    float timer2 = 0.0f;
    float timer3 = 0.0f;
    float zamanlayici = 50;
    bool timerDurum1 = false;
    bool timerDurum2 = false;
    bool timerDurum3 = false;
    public Text timerText;
    public Text timerText2;
    public Text timerText3;
    public float zamanlayiciyibaslat1=0.0f;
    public float zamanlayiciyibaslat2=0.0f;
    public float zamanlayiciyibaslat3;
    private bool bitti = false;
    public bool baslat1 = true;
    public bool baslat2 = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }
    void OnTriggerEnter(Collider col)
    {
        if (col.transform.tag == "birincikup" && baslat1 == true)
        {
            zamanlayiciyibaslat1 = Time.time;          

        }
        if (col.transform.tag == "ikincikup" && baslat2 == true)
        {
            zamanlayiciyibaslat2 = Time.time;


        }


    }

    void OnTriggerStay(Collider col)
    {
        rb.velocity = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        if(col.transform.tag == "birincikup" && baslat1 == true)
        {
            rb.velocity = new Vector3(0,0.09f, 0);                      
            float t = Time.time - zamanlayiciyibaslat1;
            string dakika = ((int)t / 60).ToString();
            string saniye = (t % 60).ToString("f1");
            timerText.text = dakika + ":" + saniye;
        }

        if (col.transform.tag == "ikincikup" && baslat2 == true)
        {
            rb.velocity = new Vector3(0, 0.16f, 0);           
            float t1 = Time.time - zamanlayiciyibaslat2;
            string dakika= ((int)t1 / 60).ToString();
            string saniye = (t1 % 60).ToString("f1");
            timerText2.text = dakika + ":" + saniye;
        }
    }


    void OnCollisionStay(Collision col)
    {
        if (col.transform.tag == "deney3toptaban")
        {
            //cikti1();
            baslat1 = false;
            timerText.color = Color.yellow;
           
        }
        if (col.transform.tag == "deney3toptaban2")
        {
            //cikti1();
            baslat2 = false;
            timerText2.color = Color.yellow;

        }

    }
           
    void FixedUpdate()
    {
        if (timerDurum1 == true)
        {
            timer1 += Time.deltaTime;
        }   
        
    }
    public void cikti1()    {
        
        //timerText.color = Color.yellow;
    }
    
   
}
