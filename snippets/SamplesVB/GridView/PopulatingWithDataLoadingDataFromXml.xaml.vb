Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Xml.Serialization
Imports System.IO


Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataLoadingDataFromXml
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radgridview-populating-with-data-loading-data-from-xml-block_2-vb
    Public Class XmlNodeItem
        <XmlAttribute(AttributeName:="Team")>
        Public Property Team As String
        <XmlAttribute(AttributeName:="Country")>
        Public Property Country As String
    End Class
    ' << radgridview-populating-with-data-loading-data-from-xml-block_2-vb       

    ' >> radgridview-populating-with-data-loading-data-from-xml-block_3-vb
    <XmlRoot(ElementName:="Items")>
    Public Class XmlNodeItemList
        Inherits ObservableCollection(Of XmlNodeItem)
        Public Sub AddRange(range As IEnumerable(Of XmlNodeItem))
            For Each node In range
                Add(node)
            Next
        End Sub
    End Class
    ' << radgridview-populating-with-data-loading-data-from-xml-block_3-vb        

    ' >> radgridview-populating-with-data-loading-data-from-xml-block_4-vb
    Public Class RadGridViewXmlDataSource
        Inherits XmlNodeItemList
        Private sourceField As String
        Public Property Source As String
            Get
                Return sourceField
            End Get
            Set(value As String)
                sourceField = value
                AddRange(RetrieveData(Application.GetResourceStream(New Uri(value, UriKind.Relative)).Stream))
                AddRange(RetrieveData(File.Open(value, FileMode.Open)))
            End Set
        End Property
        Private Function RetrieveData(xmlStream As Stream) As XmlNodeItemList
            Dim serializer As XmlSerializer = New XmlSerializer(GetType(XmlNodeItemList))
            Dim reader As StreamReader = New StreamReader(xmlStream)
            Dim list = CType(serializer.Deserialize(reader), XmlNodeItemList)
            Return list
        End Function
    End Class
    ' << radgridview-populating-with-data-loading-data-from-xml-block_4-vb
End Namespace
