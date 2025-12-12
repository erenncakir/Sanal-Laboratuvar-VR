using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class hastaIlac : MonoBehaviour
{
    public GameObject cam,cam2,siringa,tp,ilac;
    public GameObject LeapMotion, InteractionManager;
    private Vector3 posLeapMotion = new Vector3(1.932f, 0.57f, -4.01f);

    public GameObject uiTextKapatma;
    public TextAsset xmlRawFile2;
    public Text uiTextKonusma;

    public GameObject gelenVeri;
    int btnID;
    public void OnTriggerEnter(Collider x)
    {
        btnID = gelenVeri.GetComponent<hastalar>().gonderilenbtnID;
        if (x.gameObject.tag == "btnrsm")
        {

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
                    XmlNode konusma = a.NextSibling;
                    totVal = konusma.InnerXml;
                    uiTextKonusma.text = totVal;
                }
            }

            uiTextKapatma.SetActive(false);
            cam.SetActive(false);
            cam2.SetActive(true);
            siringa.SetActive(false);
            tp.SetActive(false);
            ilac.SetActive(true);
            LeapMotion.transform.position = posLeapMotion;
            LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(0, 0.74f, 0));
            InteractionManager.transform.position = posLeapMotion;
        }
    }
}
