Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToCustomizeTreeviewdragvisual
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-customize-treeviewdragvisual-block_1-vb
        Public Class CustomTreeView
            Inherits RadTreeView
            Protected Overrides Function CreateDragVisualContent(draggedItems As IList(Of Object)) As Object
                Dim text = String.Format("Dragging {0} items", draggedItems.Count)
                Return New TextBlock() With {
                    .Text = text,
                    .Margin = New Thickness(5)
                }
            End Function
        End Class
        ' << radtreeview-how-to-customize-treeviewdragvisual-block_1-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToCustomizeTreeviewdragvisualBlock2

    ' >> radtreeview-how-to-customize-treeviewdragvisual-block_2-vb
    Public Class CustomTreeView
        Inherits RadTreeView
        Protected Overrides Function CreateDragVisualContent(draggedItems As IList(Of Object)) As Object
            Dim headersList As List(Of String) = New List(Of String)()
            For Each item In draggedItems
                Dim treeItem As RadTreeViewItem = TryCast(item, RadTreeViewItem)
                If item IsNot Nothing Then
                    headersList.Add(treeItem.Header.ToString())
                End If
            Next
            Return headersList
        End Function
    End Class
    ' << radtreeview-how-to-customize-treeviewdragvisual-block_2-vb
End Namespace
