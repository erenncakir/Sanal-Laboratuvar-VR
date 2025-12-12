using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sahneYukle : MonoBehaviour
{
    public void LoadScene(int sahne)
    {
        Application.LoadLevel(sahne);
    }
}
