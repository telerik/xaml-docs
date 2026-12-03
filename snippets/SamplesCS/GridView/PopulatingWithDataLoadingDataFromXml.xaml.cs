using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Serialization;
using System.IO;


namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataLoadingDataFromXml : Window
    {
        public PopulatingWithDataLoadingDataFromXml()
        {
            this.InitializeComponent();
        }
    }

    // >> radgridview-populating-with-data-loading-data-from-xml-block_2-cs
    public class XmlNodeItem
    {
        [XmlAttribute(AttributeName = "Team")]
        public string Team
        {
            get;
            set;
        }
        [XmlAttribute(AttributeName = "Country")]
        public string Country
        {
            get;
            set;
        }
    }
    // << radgridview-populating-with-data-loading-data-from-xml-block_2-cs       

    // >> radgridview-populating-with-data-loading-data-from-xml-block_3-cs
    [XmlRoot(ElementName = "Items")]
    public class XmlNodeItemList : ObservableCollection<XmlNodeItem>
    {
        public void AddRange(IEnumerable<XmlNodeItem> range)
        {
            foreach (XmlNodeItem node in range)
            {
                this.Add(node);
            }
        }
    }
    // << radgridview-populating-with-data-loading-data-from-xml-block_3-cs        

    // >> radgridview-populating-with-data-loading-data-from-xml-block_4-cs
    public class RadGridViewXmlDataSource : XmlNodeItemList
    {
        private string source;
        public string Source
        {
            get
            {
                return this.source;
            }
            set
            {
                this.source = value;
                AddRange(RetrieveData(Application.GetResourceStream(new Uri(value, UriKind.Relative)).Stream));
                AddRange(RetrieveData(File.Open(value, FileMode.Open)));
            }
        }
        private XmlNodeItemList RetrieveData(Stream xmlStream)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(XmlNodeItemList));
            StreamReader reader = new StreamReader(xmlStream);
            XmlNodeItemList list = (XmlNodeItemList)serializer.Deserialize(reader);
            return list;
        }
    }
    // << radgridview-populating-with-data-loading-data-from-xml-block_4-cs
}