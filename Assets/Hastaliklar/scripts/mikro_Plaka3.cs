using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;
public class mikro_Plaka3 : MonoBehaviour
{
    public TextAsset xmlRawFile2;
    public Text uiText;

    int btnID;
    public GameObject gelenVeri,mikroPlaka3,tusss,sr,mikroPlaka2,kapak;

    public void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "tusss" && mikroPlaka2.activeSelf == false)
        {
            mikroPlaka3.SetActive(true);
            kapak.SetActive(false);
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
                    XmlNode adim10 = adim9.NextSibling;
                    totVal = adim10.InnerXml;
                    uiText.text = totVal;
                }
            }
            #endregion
            sr.SetActive(true);
        }
    }
}
