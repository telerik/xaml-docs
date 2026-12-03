Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Collections
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.DragDrop
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class Migration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private LayoutRoot As Grid = New Grid()

        Public Class ApplicationInfo
        End Class

        ' >> dragdropmanager-migration-block_1-vb
        Private Sub OnDragQuery(sender As Object, e As DragDropQueryEventArgs)
            Dim listBoxItem As ListBoxItem = TryCast(e.Options.Source, ListBoxItem)
            Dim box As Controls.ListBox = TryCast(ItemsControl.ItemsControlFromItemContainer(listBoxItem), Controls.ListBox)
            If e.Options.Status = DragStatus.DragQuery AndAlso box IsNot Nothing Then
                e.Options.Payload = box.SelectedItem
                Dim cue As ContentControl = New ContentControl()
                cue.ContentTemplate = TryCast(Resources("ApplicationDragTemplate"), DataTemplate)
                cue.Content = box.SelectedItem
                e.Options.DragCue = cue
                e.Options.ArrowCue = RadDragAndDropManager.GenerateArrowCue()
            End If
            e.QueryResult = True
        End Sub
        ' << dragdropmanager-migration-block_1-vb

        ' >> dragdropmanager-migration-block_2-vb
        Private Sub OnDragInitialize(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All ' Coresponds to the QueryResult

            ' Coresponds to the payload setting
            Dim payload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(Nothing)
            payload.SetData("DragData", CType(args.OriginalSource, FrameworkElement).DataContext)
            args.Data = payload

            ' Coresponds to the cue setting (e.Options.DragCue)
            args.DragVisual = New ContentControl With {
                .Content = args.Data,
                .ContentTemplate = TryCast(LayoutRoot.Resources("ApplicationTemplate"), DataTemplate)
            }
        End Sub
        ' << dragdropmanager-migration-block_2-vb

        ' >> dragdropmanager-migration-block_3-vb
        Private Sub OnDragInfo(sender As Object, e As DragDropEventArgs)
            Dim listBoxItem As ListBoxItem = TryCast(e.Options.Source, ListBoxItem)
            Dim box As Controls.ListBox = TryCast(ItemsControl.ItemsControlFromItemContainer(listBoxItem), Controls.ListBox)
            Dim itemsSource As IList(Of ApplicationInfo) = TryCast(box.ItemsSource, IList(Of ApplicationInfo))
            Dim payload As ApplicationInfo = TryCast(e.Options.Payload, ApplicationInfo)
            If e.Options.Status = DragStatus.DragComplete Then
                If payload IsNot Nothing AndAlso itemsSource.Contains(payload) Then
                    itemsSource.Remove(payload)
                End If
            End If
        End Sub
        ' << dragdropmanager-migration-block_3-vb

        ' >> dragdropmanager-migration-block_4-vb
        Public Sub OnDragCompleted(sender As Object, args As DragDropCompletedEventArgs)
            If args.Effects <> DragDropEffects.Scroll AndAlso args.Effects <> DragDropEffects.Move Then
                Dim sourceControl = TryCast(sender, Controls.ListBox)
                Dim sourceItems = TryCast(sourceControl.ItemsSource, IList)
                Dim draggedData = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(args.Data, "DragData")

                If sourceItems IsNot Nothing Then
                    sourceItems.Remove(draggedData)
                End If
            End If
        End Sub
        ' << dragdropmanager-migration-block_4-vb

        ' >> dragdropmanager-migration-block_5-vb
        Private Sub OnDropInfo(sender As Object, e As DragDropEventArgs)
            Dim box As ItemsControl = TryCast(e.Options.Destination, ItemsControl)
            Dim itemsSource As IList(Of ApplicationInfo) = TryCast(box.ItemsSource, IList(Of ApplicationInfo))
            Dim payload As ApplicationInfo = TryCast(e.Options.Payload, ApplicationInfo)
            If e.Options.Status = DragStatus.DropComplete Then
                If Not itemsSource.Contains(payload) Then itemsSource.Add(payload)
            End If
        End Sub
        ' << dragdropmanager-migration-block_5-vb

        ' >> dragdropmanager-migration-block_6-vb
        Private Sub OnDrop(sender As Object, args As Telerik.Windows.DragDrop.DragEventArgs)
            Dim destinationControl = TryCast(sender, Controls.ListBox)
            Dim destinationItems = TryCast(destinationControl.ItemsSource, IList)
            Dim draggedData = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(args.Data, "DragData")

            If draggedData IsNot Nothing AndAlso args.Effects <> DragDropEffects.None Then
                destinationItems.Add(draggedData)
            End If
        End Sub
        ' << dragdropmanager-migration-block_6-vb

        ' >> dragdropmanager-migration-block_7-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            If Not (TypeOf e.OriginalSource Is FrameworkElement) Then
                e.Effects = DragDropEffects.None
                e.Handled = True
            End If
        End Sub
        ' << dragdropmanager-migration-block_7-vb

        ' >> dragdropmanager-migration-block_8-vb
        Private Sub OnGiveFeedback(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            args.SetCursor(Cursors.Arrow)
            args.Handled = True
        End Sub
        ' << dragdropmanager-migration-block_8-vb
    End Class
End Namespace
