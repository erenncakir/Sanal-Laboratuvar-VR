using System;
using System.IO;
using System.Linq;
using System.Xml;
using UnityEngine;
using UnityEngine.UI;

public class hastalar : MonoBehaviour
{
    Animator animator;
    public TextAsset xmlRawFile, xmlRawFile2;
    public Text uiText;
    public int gonderilenbtnID;
    public GameObject btn1, btn2, btn3;

    void Start()
    {
        string data2 = xmlRawFile2.text;
        parseXmlFile2(data2);
        void parseXmlFile2(string xmlData2)
        {

            string totVal2 = "";
            XmlDocument xmlDoc2 = new XmlDocument();
            xmlDoc2.Load(new StringReader(xmlData2));
            string xmlPathPattern2 = "//talimatlar/danisma";
            XmlNodeList myNodeList = xmlDoc2.SelectNodes(xmlPathPattern2);
            foreach (XmlNode node in myNodeList)
            {
                XmlNode name = node.FirstChild;

                totVal2 = name.InnerXml;
                uiText.text = totVal2;
            }
        }
        animator.GetComponent<Animator>();
    }

    public void OnTriggerEnter(Collider col)
    {
        int btnNumber = Convert.ToInt32(col.gameObject.tag.LastOrDefault().ToString());
        gonderilenbtnID = btnNumber;
        string data = xmlRawFile.text;
        parseXmlFile(data);
        void parseXmlFile(string xmlData)
        {
            string totVal = "";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(new StringReader(xmlData));
            string xmlPathPattern = "//hasta/isim" + btnNumber;
            XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
            foreach (XmlNode node in myNodeList)
            {
                XmlNode name = node.FirstChild;
                XmlNode phone = name.NextSibling;
                totVal = name.InnerXml + phone.InnerXml;
                uiText.text = totVal;
            }
        }
        if(btnNumber == 1){
           btn2.SetActive(false);
           btn3.SetActive(false); 
        }
        else if(btnNumber == 2){
           btn1.SetActive(false);
           btn3.SetActive(false); 
        }
        else if(btnNumber == 3){
           btn2.SetActive(false);
           btn1.SetActive(false); 
        }
        
    }

}
