using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sodyumSUtepkimesi : MonoBehaviour
{
    public ParticleSystem part;


    void Start()
    {
        part.Stop();
    }
    private void OnTriggerEnter(Collider kap)
    {
        
        if (kap.gameObject.tag == "sodyum")
        { 
          
            Debug.Log("dokundu");           
            part.Play();

        }
    }





}
