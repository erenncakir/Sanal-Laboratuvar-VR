using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class mikro_Plaka2 : MonoBehaviour
{
    public GameObject mikroPlaka, mikroPlaka2, tmb, mikroPlaka3,kapak,tuss,tusss;

    public TextAsset xmlRawFile2;
    public Text uiText;

    int btnID;
    public GameObject gelenVeri;
    public void OnTriggerEnter(Collider x)
    {

        if (x.gameObject.tag == "tuss" && mikroPlaka.activeSelf == false && mikroPlaka2.activeSelf == false)
        {
            tmb.SetActive(true);
            mikroPlaka3.SetActive(true);
            kapak.SetActive(false);
            tuss.SetActive(false);
            tusss.SetActive(true);
            #region Adim 9 Yazdirma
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
                    XmlNode adim1 = node.FirstChild;
                    XmlNode adim2 = adim1.NextSibling;
                    XmlNode adim3 = adim2.NextSibling;
                    XmlNode adim4 = adim3.NextSibling;
                    XmlNode adim5 = adim4.NextSibling;
                    XmlNode adim6 = adim5.NextSibling;
                    XmlNode adim7 = adim6.NextSibling;
                    XmlNode adim8 = adim7.NextSibling;
                    XmlNode adim9 = adim8.NextSibling;
                    totVal = adim8.InnerXml;
                    uiText.text = totVal;
                }
            }
            #endregion
        }
    }
}
