using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class elmenu : MonoBehaviour
{
    public GameObject GO;

    Controller controller;
    private float ilerle; float donme_sol_sag;float rot = 0;float rot1 = 0;
    void Update()
    {
        controller = new Controller();    
        Frame frame = controller.Frame();
        List<Hand> hands = frame.Hands;
        if (frame.Hands.Count == 0) return;
        Hand el = hands[0];
       float x_degeri = el.PalmNormal.Pitch;
       float y_degeri = el.PalmNormal.Yaw;
       float z_degeri = el.PalmNormal.Roll;

        //Debug.Log(y_degeri);
        if (y_degeri > 2f)
        {
            GO.SetActive(true);
             
            
        }
        else
        { GO.SetActive(false);
        }


    }




}
