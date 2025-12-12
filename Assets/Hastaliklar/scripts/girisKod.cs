using System;
using System.IO;
using System.Linq;
using System.Xml;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class girisKod : MonoBehaviour
{
    public TextAsset xmlRawFile;
    public Text uiText;

    void Start()
    {
        string data2 = xmlRawFile.text;
        parseXmlFile2(data2);
        void parseXmlFile2(string xmlData2)
        {

            string totVal2 = "";
            XmlDocument xmlDoc2 = new XmlDocument();
            xmlDoc2.Load(new StringReader(xmlData2));
            string xmlPathPattern2 = "//talimatlar/giris";
            XmlNodeList myNodeList = xmlDoc2.SelectNodes(xmlPathPattern2);
            foreach (XmlNode node in myNodeList)
            {
                XmlNode name = node.FirstChild;

                totVal2 = name.InnerXml;
                uiText.text = totVal2;
            }
        }
    }
    public void OnTriggerEnter(Collider col)
    {
        if(col.gameObject.tag == "btnGiris")
        {
            SceneManager.LoadScene(1);
        }
    }
}
