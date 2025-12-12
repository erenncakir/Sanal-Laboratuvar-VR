using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kanalma : MonoBehaviour
{
    public GameObject kup,cam,LeapMotion, InteractionManager,kan;

    
    void OnTriggerEnter(Collider x) {
        if(x.gameObject.tag=="kol"){
            
        }
        
    }
    void OnTriggerExit(Collider x)
    {
        if (x.gameObject.tag == "kol")
        {
            kan.SetActive(true);
        }
    }

}
