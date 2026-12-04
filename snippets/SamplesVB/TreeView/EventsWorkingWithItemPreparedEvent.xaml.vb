Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System
Imports System.Windows.Automation

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class EventsWorkingWithItemPreparedEvent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-events-working-with-item-prepared-event-block_2-vb
        Public Class DataItem
            Public Sub New()
                Items = New List(Of DataItem)()
            End Sub

            Public Property Name As String

            Public Property CheckState As ToggleState

            Public Property Items As List(Of DataItem)
        End Class
        ' << radtreeview-events-working-with-item-prepared-event-block_2-vb

        ' >> radtreeview-events-working-with-item-prepared-event-block_4-vb
        Public Class RawDataSource
            Inherits List(Of DataItem)
            Public Sub New()
                Dim rand As Random = New Random(Date.Now.Ticks)
                For i = 1 To 10
                    Dim item As DataItem = New DataItem() With {
    .Name = String.Format("Item {0}", i.ToString()),
    .CheckState = GetToggleState(rand.Next(0, 3))
}
                    For j = 1 To 10
                        Dim subItem As DataItem = New DataItem() With {
    .Name = String.Format("Item {0}.{1}", i.ToString(), j.ToString()),
    .CheckState = GetToggleState(rand.Next(0, 3))
}
                        item.Items.Add(subItem)
                    Next
                    Add(item)
                Next
            End Sub

            Private Function GetToggleState(code As Integer) As ToggleState
                Select Case code
                    Case 0
                        Return ToggleState.Off
                    Case 1
                        Return ToggleState.On
                    Case 2
                        Return ToggleState.Indeterminate
                    Case Else
                        Return ToggleState.Off
                End Select
            End Function
        End Class
        ' << radtreeview-events-working-with-item-prepared-event-block_4-vb

        ' >> radtreeview-events-working-with-item-prepared-event-block_10-vb
        Private Sub radTreeView_ItemPrepared(sender As Object, e As RadTreeViewItemPreparedEventArgs)
            e.PreparedItem.CheckState = TryCast(e.PreparedItem.Item, DataItem).CheckState
        End Sub
        ' << radtreeview-events-working-with-item-prepared-event-block_10-vb

        ' >> radtreeview-events-working-with-item-prepared-event-block_12-vb
        Private Sub radTreeView_ItemPrepared2(sender As Object, e As RadTreeViewItemPreparedEventArgs)
            e.PreparedItem.CheckState = TryCast(e.PreparedItem.Item, DataItem).CheckState
            AddHandler e.PreparedItem.Checked, New EventHandler(Of Telerik.Windows.RadRoutedEventArgs)(AddressOf PreparedItem_Checked)
            AddHandler e.PreparedItem.Unchecked, New EventHandler(Of Telerik.Windows.RadRoutedEventArgs)(AddressOf PreparedItem_Unchecked)
        End Sub

        Private Sub PreparedItem_Unchecked(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item As RadTreeViewItem = TryCast(sender, RadTreeViewItem)
            If item IsNot Nothing Then
                TryCast(item.Item, DataItem).CheckState = ToggleState.Off
            End If
        End Sub

        Private Sub PreparedItem_Checked(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item As RadTreeViewItem = TryCast(sender, RadTreeViewItem)
            If item IsNot Nothing Then
                TryCast(item.Item, DataItem).CheckState = ToggleState.On
            End If
        End Sub
        ' << radtreeview-events-working-with-item-prepared-event-block_12-vb

    End Class
    Friend Class RawDataSource


    End Class
End Namespace
