Imports System.Windows
Imports System.Xml.Serialization
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports System.IO
Imports System

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataDataBindingToXml
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-populating-with-data-data-binding-to-xml-block_3-vb
        Public Class XmlNodeItem
            Public Sub New()
                Items = New ObservableCollection(Of XmlNodeItem)()
            End Sub
            <XmlAttribute(AttributeName:="Header")>
            Public Property Header As String
            Public Property Items As ObservableCollection(Of XmlNodeItem)
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-xml-block_3-vb

        ' >> radtreeview-populating-with-data-data-binding-to-xml-block_5-vb
        <XmlRoot(ElementName:="Items")>
        Public Class XmlNodeItemList
            Inherits ObservableCollection(Of XmlNodeItem)
            Public Sub AddRange(range As IEnumerable(Of XmlNodeItem))
                For Each node In range
                    Add(node)
                Next
            End Sub
        End Class
        ' << radtreeview-populating-with-data-data-binding-to-xml-block_5-vb

        ' >> radtreeview-populating-with-data-data-binding-to-xml-block_7-vb
        Public Class RadTreeViewXmlDataSource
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
        ' << radtreeview-populating-with-data-data-binding-to-xml-block_7-vb

    End Class
    Friend Class RadTreeViewXmlDataSource
        Public Property Source As String
    End Class

End Namespace
