using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Xml.Serialization;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class PopulatingWithDataBindingXml : Window
    {
        public PopulatingWithDataBindingXml()
        {
            this.InitializeComponent();
        }

        // >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs
        public class XmlNodeItem
        {
            [XmlAttribute(AttributeName = "Team")]
            public string Team { get; set; }

            [XmlAttribute(AttributeName = "Country")]
            public string Country { get; set; }
        }
        // << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs

        // >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs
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
        // << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs

        // >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs
        public class RadComboBoxXmlDataSource : XmlNodeItemList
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
                    AddRange(this.RetrieveData(Application.GetResourceStream(new Uri(value, UriKind.Relative)).Stream));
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
        // << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-cs
    }

    public class RadComboBoxDataSource : ObservableCollection<object>
    {
        public string Source { get; set; }
    }
}