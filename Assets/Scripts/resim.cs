using System.Linq;
using UnityEngine;
using System.Xml;
using System.IO;
using UnityEngine.UI;
using System;

public class resim : MonoBehaviour
{
    public GameObject image,ilac,btn, gelenButonID, AdimText;
    public TextAsset xmlRawFile;
    public Text uiText;
    int btnID;

    public void OnTriggerEnter(Collider x)
    {
        if (x.gameObject.tag == "kup10")
        {
            btnID = gelenButonID.GetComponent<hastalar>().gonderilenbtnID;
            string data = xmlRawFile.text;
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
                    XmlNode konusma = node.FirstChild;
                    XmlNode konusma2 = konusma.NextSibling;
                    XmlNode adimlar = konusma2.NextSibling;
                    XmlNode bilgi = adimlar.NextSibling;
                    totVal = bilgi.InnerXml;
                    uiText.text = totVal;
                }
            }

            AdimText.SetActive(false);
            
            image.SetActive(true);
            ilac.SetActive(true);
            btn.SetActive(true);
        }
    }
}
