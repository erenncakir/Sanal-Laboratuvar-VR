using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class renkArka : MonoBehaviour
{
    public GameObject[] dokunma_ucu;
    public string renkDegeri;

    public TextAsset xmlRawFile2;
    public Text uiText;

    int btnID;
    public GameObject gelenVeri;

    public GameObject y26x, y1x, kk, ks, kt;
    private void OnTriggerExit(Collider col)
    {

        var renderer = col.GetComponent<Renderer>();
        

        if (renderer != null && col.gameObject.tag != "tabak" && col.gameObject.tag != "Untagged" && col.gameObject.tag != "gave")
        {
            GetComponent<Renderer>().material.color = renderer.material.color;
            renkDegeri= col.gameObject.tag;

            #region Adim 2 Yazdirma
                if (renkDegeri == "Yikama26x" || renkDegeri == "Yikama1x")
                {
                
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
                            totVal = adim2.InnerXml;
                            uiText.text = totVal;
                        }
                    }

                    #region Nesne Gizliliği
                    y26x.SetActive(false);
                    y1x.SetActive(false);
                    kk.SetActive(true);
                    ks.SetActive(true);
                    kt.SetActive(true);
                    #endregion

                }
            #endregion
        }
        else if (col.gameObject.tag == "tabak")
        {
            dokunma_ucu = GameObject.FindGameObjectsWithTag("DamlalikSivi");
        }
        
    }
}
