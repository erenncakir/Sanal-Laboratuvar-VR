using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class sonyokus : MonoBehaviour
{
    public GameObject cam2, cam,LeapMotion, InteractionManager,tabaka, tup;
    private Vector3 posLeapMotion = new Vector3(21.968f, 1.161f, -4.855f);
    public TextAsset xmlRawFile2;
    public Text uiText;
    
    public GameObject gelenVeri;
    int btnID;

    void OnTriggerEnter(Collider x) {
    if(x.gameObject.tag=="tp")
        {

            btnID = gelenVeri.GetComponent<hastalar>().gonderilenbtnID;

            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {

                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//talimatlar/deney/virus" + btnID;
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode adimlar = node.FirstChild;
                    totVal = adimlar.InnerXml;
                    uiText.text = totVal;
                }
            }

            cam.SetActive(true);
            cam2.SetActive(false);
            
            LeapMotion.transform.position = posLeapMotion;
            LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(0, -180.74f, 0));
            InteractionManager.transform.position = posLeapMotion;
        }
        if (x.gameObject.tag == "kanmsk")
        {
            tup.SetActive(false);
            tabaka.SetActive(true);
        }
    }
}
