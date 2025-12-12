using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Xml;
using System.IO;
using UnityEngine.UI;

public class hastaliklar : MonoBehaviour
{
    /*
     * Kan Leap Motion ->
     * pos : 3.209 1.28045 -0.234
    */
    public GameObject kanCamera, doktorCamera, LeapMotion, InteractionManager;
    private Vector3 posLeapMotion = new Vector3(3.209f, 0.676f, 0.41f);
    public TextAsset xmlRawFile2;
    public Text uiText;
    void Start()
    {
        
    }
    public void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "btn1")
        {
            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {

                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hastaliklar/bakteri1";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode belirti = name.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Belirtileri : " + belirti.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
        else if(col.gameObject.tag == "btn2")
        {
            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {

                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hastaliklar/bakteri2";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode belirti = name.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Belirtileri : " + belirti.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
        else if (col.gameObject.tag == "btn3")
        {
            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {

                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hastaliklar/bakteri3";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    XmlNode belirti = name.NextSibling;
                    totVal = " Name : " + name.InnerXml + "\n Belirtileri : " + belirti.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
        }
        else if(col.gameObject.tag == "klavye")
        {
            string data = xmlRawFile2.text;
            parseXmlFile(data);
            void parseXmlFile(string xmlData)
            {
                string totVal = "";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(new StringReader(xmlData));
                string xmlPathPattern = "//hastaliklar/kan";
                XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                foreach (XmlNode node in myNodeList)
                {
                    XmlNode name = node.FirstChild;
                    totVal = " Bilgi : " + name.InnerXml + "\n\n";
                    uiText.text = totVal;
                }
            }
            doktorCamera.SetActive(false);
            kanCamera.SetActive(true);

            LeapMotion.transform.position = posLeapMotion;
            LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(0, 0.74f, 0));
            InteractionManager.transform.position = posLeapMotion;
        }
    }
}
