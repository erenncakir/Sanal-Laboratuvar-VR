using System.Linq;
using UnityEngine;
using System.Xml;
using System.IO;
using UnityEngine.UI;
using System;

public class hastaliklar : MonoBehaviour
{
    /*
     * Kan Leap Motion ->
     * pos : 3.209 1.28045 -0.234
    */
    
    public GameObject kanCamera, doktorCamera, LeapMotion, InteractionManager, gelenBtnID,Sesobjesi;
    public AudioSource seskontrol;
    private Vector3 posLeapMotion = new Vector3(3.209f, 0.676f, 0.41f);
    public TextAsset xmlRawFile2;
    public Text uiText, uiText2,uiText3;
    int btnID;
    public void OnTriggerEnter(Collider col)
    {
        try
        {
            btnID = gelenBtnID.GetComponent<hastalar>().gonderilenbtnID;

            if (col.gameObject.tag.Contains("btn"))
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
                        XmlNode konusma = node.FirstChild;
                        totVal = konusma.InnerXml;
                        uiText.text = totVal;
                    }
                }
            }
            else
            {

                string data = xmlRawFile2.text;
                parseXmlFile(data);
                void parseXmlFile(string xmlData)
                {
                    string totVal = "";
                    string totVal2 = "";
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(new StringReader(xmlData));
                    string xmlPathPattern = "//talimatlar/doktor/hastalik" + btnID;
                    XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
                    foreach (XmlNode node in myNodeList)
                    {
                        XmlNode a = node.FirstChild;
                        XmlNode b = a.NextSibling;
                        XmlNode adimlar = b.NextSibling;
                        XmlNode adimlar2 = adimlar.NextSibling;
                        XmlNode adimlar3 = adimlar2.NextSibling;
                        XmlNode adimlar4 = adimlar3.NextSibling;
                        XmlNode adimlar5 = adimlar4.NextSibling;
                        XmlNode malzemeler = adimlar5.NextSibling;
                        totVal = adimlar.InnerXml;
                        totVal2 = malzemeler.InnerXml;
                        uiText2.text = totVal;
                        uiText3.text = totVal2;
                    }
                }

                doktorCamera.SetActive(false);
                kanCamera.SetActive(true);
                seskontrol = Sesobjesi.GetComponent<AudioSource>();
                seskontrol.Play();
                LeapMotion.transform.position = posLeapMotion;
                LeapMotion.transform.rotation = Quaternion.Euler(new Vector3(25.712f, 0.74f, 0));
                InteractionManager.transform.position = posLeapMotion;
            }
        }
        catch (Exception ex)
        {

            throw;
        }

        
    }
}
