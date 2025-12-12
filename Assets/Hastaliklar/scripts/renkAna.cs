using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEngine.UI;
using System;

public class renkAna : MonoBehaviour
{
    public GameObject y26x, y1x, kk, ks, kt, kt2, ns, n, tmb, nk, pk, sr, elisa,inkube;
    public TextAsset xmlRawFile2;
    public Text uiText;
    
    int btnID;
    public GameObject gelenVeri;

    public string txt;
    private void OnTriggerEnter(Collider col)
    {
        
        var renderer = col.GetComponent<Renderer>();
        
        if (col.gameObject.tag == "DamlalikSivi")
        {
            txt = col.GetComponent<renkArka>().renkDegeri.ToString();
            if(txt == "KonjugatS" || txt == "KonjugatK")
            {
                GetComponent<Renderer>().material.color = Color.red;

                #region Adim 3 Yazdirma
                if(txt == "KonjugatK")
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
                            totVal = adim3.InnerXml;
                            uiText.text = totVal;
                        }
                    }
                #region Nesne Gizliliği
                kk.SetActive(false);
                ks.SetActive(false);
                kt2.SetActive(false);
                ns.SetActive(true);
                #endregion
                }
                #endregion

               
            }
            else if (txt == "NumuneS")
            {
                GetComponent<Renderer>().material.color = Color.magenta;
                #region Adim 4 Yazdirma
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
                            totVal = adim4.InnerXml;
                            uiText.text = totVal;
                        }
                    }

                    
                #endregion

                #region Nesne Gizliliği
                    ns.SetActive(false);
                #endregion
            }
            else if (txt == "numune")
            {
                GetComponent<Renderer>().material.color = Color.red;
                
                #region Adim 5 Yazdirma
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
                        totVal = adim5.InnerXml;
                        uiText.text = totVal;
                    }
                }
                #endregion
            }
            else if (txt == "tupcu")
            {
                GetComponent<Renderer>().material.color = Color.yellow;
                
                #region Adim 7 Yazdirma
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
                        totVal = adim7.InnerXml;
                        uiText.text = totVal;
                    }
                }
                #endregion
            }
            else if (txt == "TMB")
            {
                GetComponent<Renderer>().material.color = Color.white;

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
                        totVal = adim9.InnerXml;
                        uiText.text = totVal;
                    }
                }
                #endregion

                #region Nesne Gizliliği
                tmb.SetActive(false);
                
                
                #endregion

            }
            else if(txt == "StopR")
            {
                GetComponent<Renderer>().material.color = Color.yellow;

                #region Adim 11 Yazdirma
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
                        XmlNode adim11 = adim10.NextSibling;
                        totVal = adim11.InnerXml;
                        uiText.text = totVal;
                    }
                }
                #endregion

                #region Nesne Gizliliği
                sr.SetActive(false);
                elisa.SetActive(true);
                inkube.SetActive(false);
                #endregion
            }
        }
    }
}
