Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Xml.Serialization

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class PopulatingWithDataBindingXml
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb
        Public Class XmlNodeItem
            <XmlAttribute(AttributeName:="Team")>
            Public Property Team As String

            <XmlAttribute(AttributeName:="Country")>
            Public Property Country As String
        End Class
        ' << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb

        ' >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb
        <XmlRoot(ElementName:="Items")>
        Public Class XmlNodeItemList
            Inherits ObservableCollection(Of XmlNodeItem)
            Public Sub AddRange(range As IEnumerable(Of XmlNodeItem))
                For Each node In range
                    Add(node)
                Next
            End Sub
        End Class
        ' << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb

        ' >> radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb
        Public Class RadComboBoxXmlDataSource
            Inherits XmlNodeItemList
            Private sourceField As String

            Public Property Source As String
                Get
                    Return sourceField
                End Get
                Set(value As String)
                    sourceField = value
                    AddRange(RetrieveData(Application.GetResourceStream(New Uri(value, UriKind.Relative)).Stream))
                End Set
            End Property

            Private Function RetrieveData(xmlStream As Stream) As XmlNodeItemList
                Dim serializer As XmlSerializer = New XmlSerializer(GetType(XmlNodeItemList))
                Dim reader As StreamReader = New StreamReader(xmlStream)
                Dim list = CType(serializer.Deserialize(reader), XmlNodeItemList)
                Return list
            End Function
        End Class
        ' << radcombobox-populating-with-data-binding-xml-defining_the_xml_data_source-vb
    End Class

    Public Class RadComboBoxDataSource
        Inherits ObservableCollection(Of Object)
        Public Property Source As String
    End Class
End Namespace
