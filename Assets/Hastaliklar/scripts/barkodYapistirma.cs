using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class barkodYapistirma : MonoBehaviour
{
    public GameObject tup,barkod_Tup,barkod,turnike, gelenVeri,SesObject;
    public AudioSource seskontrol;
    public TextAsset xmlRawFile2;
    public Text uiText;
    int btnID;

    private void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "barkod")
        {
            barkod_Tup.SetActive(true);
            tup.SetActive(false);
            barkod.SetActive(false);
            turnike.SetActive(true);
            seskontrol = SesObject.GetComponent<AudioSource>();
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
                    totVal = adimlar2.InnerXml;
                    uiText.text = totVal;
                }
            }
        }
    }
}
