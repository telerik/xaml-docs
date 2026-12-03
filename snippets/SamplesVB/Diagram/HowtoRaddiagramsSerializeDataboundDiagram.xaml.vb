Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports Telerik.Windows.Diagrams.Core
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsSerializeDataboundDiagram
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class WrapperClass2323
            ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_1-vb
            Public Interface ISerializableGraphSource
                Inherits IObservableGraphSource
                Sub SerializeNode(model As Object, info As SerializationInfo)
                Sub SerializeLink(link As ILink, info As SerializationInfo)

                Function DeserializeNode(shape As IShape, info As SerializationInfo) As Object
                Function DeserializeLink(connection As IConnection, info As SerializationInfo) As ILink
            End Interface
            ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_1-vb

            ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_2-vb

            Public MustInherit Class SerializableGraphSourceBase(Of TNode, TLink As ILink)
                Inherits ObservableGraphSourceBase(Of TNode, TLink)
                Implements ISerializableGraphSource
                Public Function DeserializeLink(connection As IConnection, info As SerializationInfo) As ILink Implements ISerializableGraphSource.DeserializeLink
                    Throw New NotImplementedException()
                End Function

                Public Function DeserializeNode(shape As IShape, info As SerializationInfo) As Object Implements ISerializableGraphSource.DeserializeNode
                    Throw New NotImplementedException()
                End Function

                Public MustOverride Function GetNodeUniqueId(node As TNode) As String

                Public Sub SerializeLink(link As ILink, info As SerializationInfo) Implements ISerializableGraphSource.SerializeLink
                    Throw New NotImplementedException()
                End Sub

                Public Sub SerializeNode(model As Object, info As SerializationInfo) Implements ISerializableGraphSource.SerializeNode
                    Throw New NotImplementedException()
                End Sub
            End Class

            ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_2-vb
        End Class


        ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_3-vb
        Public Class OrgItem
            Inherits HierarchicalNodeViewModel
            Public Sub New()
            End Sub

            Public Sub New(title As String)
                Me.Title = title
            End Sub

            Private titleField As String
            Public Property Title As String
                Get
                    Return titleField
                End Get
                Set(value As String)
                    If Not Equals(titleField, value) Then
                        titleField = value
                        OnPropertyChanged("Title")
                    End If
                End Set
            End Property

            Public Property Id As String
        End Class

        Public Class OrgLink
            Inherits LinkViewModelBase(Of OrgItem)
            Public Sub New()
            End Sub

            Public Sub New(source As OrgItem, target As OrgItem)
                MyBase.New(source, target)
            End Sub

            Public Property Id As String
        End Class
        ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_3-vb

        ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_4-vb
        Public Class GraphSource
            Inherits SerializableGraphSourceBase(Of OrgItem, OrgLink)
            Public Overrides Function GetNodeUniqueId(node As OrgItem) As String
                Return node.Id
            End Function

            Public Overrides Sub SerializeNode(node As OrgItem, info As SerializationInfo)
                MyBase.SerializeNode(node, info)
                info("Title") = node.Title
            End Sub

            Public Overrides Function DeserializeNode(shape As IShape, info As SerializationInfo) As OrgItem
                MyBase.DeserializeNode(shape, info)
                If info("Title") IsNot Nothing Then
                    Return New OrgItem(info("Title").ToString())
                End If
                Return Nothing
            End Function
        End Class
        ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_4-vb

        ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_6-vb        
        Private Sub BindGraphSource()
            Dim uniqueIdCounter = 0
            Dim source As GraphSource = New GraphSource()
            Dim rootItem As OrgItem = New OrgItem() With {
                .Title = "CEO",
                .Position = New Point(200, 20),
                .Id = Math.Min(System.Threading.Interlocked.Increment(uniqueIdCounter), uniqueIdCounter - 1).ToString()
            }
            source.AddNode(rootItem)

            Dim unitOne As OrgItem = New OrgItem() With {
                .Title = "Unit Manager USA",
                .Position = New Point(100, 100),
                .Id = Math.Min(System.Threading.Interlocked.Increment(uniqueIdCounter), uniqueIdCounter - 1).ToString()
            }
            source.AddNode(unitOne)
            source.AddLink(New OrgLink(rootItem, unitOne) With {
                .Id = Math.Min(System.Threading.Interlocked.Increment(uniqueIdCounter), uniqueIdCounter - 1).ToString()
            })

            Dim unitTwo As OrgItem = New OrgItem() With {
                .Title = "Unit Manager Europe",
                .Position = New Point(300, 100),
                .Id = Math.Min(System.Threading.Interlocked.Increment(uniqueIdCounter), uniqueIdCounter - 1).ToString()
            }
            source.AddNode(unitTwo)
            source.AddLink(New OrgLink(rootItem, unitTwo) With {
                .Id = Math.Min(System.Threading.Interlocked.Increment(uniqueIdCounter), uniqueIdCounter - 1).ToString()
            })

            Me.xDiagram.GraphSource = source
        End Sub
        ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_6-vb

        ' >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_7-vb
        Private diagramXMLString As String
        Private Sub CommandBinding_Executed_Save(sender As Object, e As ExecutedRoutedEventArgs)
            diagramXMLString = Me.xDiagram.Save()
        End Sub

        Private Sub CommandBinding_Executed_Open(sender As Object, e As ExecutedRoutedEventArgs)
            If Not Equals(diagramXMLString, Nothing) Then
                Me.xDiagram.Load(diagramXMLString)
            End If
        End Sub

        Private Sub CommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = Me.xDiagram.Items.Count > 0
        End Sub
        ' << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_7-vb
    End Class
End Namespace
