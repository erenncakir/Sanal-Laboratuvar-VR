using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine.SceneManagement;

public class kapiAçma : MonoBehaviour
{
    /*
     * danismaLeap : 3.317 0.652 10.877       -2.651 -179.079 -0.9540001
     * doktorLeap : 2.058 0.724 -4.632
    */

    public GameObject kapi;
    public GameObject ibo;
    public GameObject LeapMotion, danismaCamera, doktorCamera, InteractionManager;
    private Vector3 posLeapMotion = new Vector3(2.06f, 0.482f, -4.478f);

    
    void OnTriggerEnter(Collider col)
    {

        if(col.gameObject.tag == "kapiKutusu")
        {
            
            ibo.SetActive(false);
            danismaCamera.SetActive(false);
            doktorCamera.SetActive(true);

            LeapMotion.transform.position = posLeapMotion;
            LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(0, 0.74f, 0));
            InteractionManager.transform.position = posLeapMotion;
        }
        
    }
   
}
