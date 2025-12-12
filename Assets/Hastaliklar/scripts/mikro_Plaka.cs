using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class mikro_Plaka : MonoBehaviour
{
    public GameObject mikroPlaka, mikroPlaka2, plaka,karistirmaTupu,mikroPlaka3,tmb,makinetus,tus,tuss;

    public TextAsset xmlRawFile2;
    public Text uiText;

    int btnID;
    public GameObject gelenVeri;
    public void OnTriggerEnter(Collider x)
    {
        if(x.gameObject.tag == "tus" && mikroPlaka.activeSelf == false)
        {
            plaka.SetActive(false);
            mikroPlaka2.SetActive(true);
            karistirmaTupu.SetActive(true);
            tus.SetActive(false);
            tuss.SetActive(true);
            #region Adim 6 Yazdirma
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

                    totVal = adim6.InnerXml;
                    uiText.text = totVal;
                }
            }
            #endregion

        }

    }

}
