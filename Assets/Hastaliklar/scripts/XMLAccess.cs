using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Xml;
using UnityEngine.UI;

public class XMLAccess : MonoBehaviour
{
    Animator animator;
    public TextAsset xmlRawFile;
    public Text uiText;
    void Start()
    {
        animator.GetComponent<Animator>();
    }
   
    

    public void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "btn1")
        {
            string data = xmlRawFile.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {
                
                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hasta/isim1";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode addr = name.NextSibling;
                    XmlNode phone = addr.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Address : " + addr.InnerXml + "\n Mobile : " + phone.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
        else if (col.gameObject.tag == "btn2")
        {
            string data = xmlRawFile.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {
                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hasta/isim2";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode addr = name.NextSibling;
                    XmlNode phone = addr.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Address : " + addr.InnerXml + "\n Mobile : " + phone.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
        else if(col.gameObject.tag == "btn3")
        {
            string data = xmlRawFile.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {
                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hasta/isim3";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode addr = name.NextSibling;
                    XmlNode phone = addr.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Address : " + addr.InnerXml + "\n Mobile : " + phone.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
    }
    
}
