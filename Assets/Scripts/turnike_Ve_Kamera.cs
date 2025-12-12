using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;


public class turnike_Ve_Kamera : MonoBehaviour
{
    public GameObject turnike,turnikekol,kancam,closecam, LeapMotion, InteractionManager,pamuk,SesObjesi;
    public AudioSource seskontrol;
    private Vector3 posLeapMotion = new Vector3(3.6f, 0.75f, 0.40f);
    public TextAsset xmlRawFile2;
    public Text uiText;
    public GameObject gelenVeri;
    int btnID;
    void OnTriggerEnter (Collider x)
    {
        if(x.gameObject.tag == "turnike")
        {
            turnike.SetActive(false);
            turnikekol.SetActive(true);
            kancam.SetActive(false);
            closecam.SetActive(true);
            pamuk.SetActive(true);
            seskontrol = SesObjesi.GetComponent<AudioSource>();
            seskontrol.Play();
            btnID = gelenVeri.GetComponent<hastalar>().gonderilenbtnID;

            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {

                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//talimatlar/doktor/hastalik" + btnID;
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode a = node.FirstChild;
                    XmlNode b = a.NextSibling;
                    XmlNode adimlar1 = b.NextSibling;
                    XmlNode adimlar2 = adimlar1.NextSibling;
                    XmlNode adimlar3 = adimlar2.NextSibling;
                    XmlNode adimlar4 = adimlar3.NextSibling;
                    XmlNode adimlar5 = adimlar4.NextSibling;
                    totVal = adimlar3.InnerXml;
                    uiText.text = totVal;
                }
            }

            LeapMotion.transform.position = posLeapMotion;
            LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(32.362f, 345.31f, -1.748f));
            LeapMotion.gameObject.transform.localScale += new Vector3(-0.875f, -0.875f, -0.875f);
            InteractionManager.transform.position = posLeapMotion;
            
        }
        
    }
}
