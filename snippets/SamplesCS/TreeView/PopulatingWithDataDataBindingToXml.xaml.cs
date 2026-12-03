using Telerik.Windows.Controls;
using System.Windows;
using System.Xml.Serialization;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.IO;
using System;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class PopulatingWithDataDataBindingToXml : Window
    {
        public PopulatingWithDataDataBindingToXml()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-populating-with-data-data-binding-to-xml-block_2-cs
        public class XmlNodeItem
        {
            public XmlNodeItem()
            {
                this.Items = new ObservableCollection<XmlNodeItem>();
            }
            [XmlAttribute(AttributeName = "Header")]
            public string Header
            {
                get;
                set;
            }
            public ObservableCollection<XmlNodeItem> Items
            {
                get;
                set;
            }
        }
        // << radtreeview-populating-with-data-data-binding-to-xml-block_2-cs

        // >> radtreeview-populating-with-data-data-binding-to-xml-block_4-cs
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
        // << radtreeview-populating-with-data-data-binding-to-xml-block_4-cs

        // >> radtreeview-populating-with-data-data-binding-to-xml-block_6-cs
        public class RadTreeViewXmlDataSource : XmlNodeItemList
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
        // << radtreeview-populating-with-data-data-binding-to-xml-block_6-cs

    }
    class RadTreeViewXmlDataSource
    {
        public string Source { get; set; }
    }

}