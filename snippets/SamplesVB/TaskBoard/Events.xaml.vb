Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtaskboard-events-block_1-vb
        Private Sub TaskBoard_AutoGeneratingColumn(sender As Object, e As TaskBoardAutoGeneratingColumnEventArgs)
            Dim column = e.Column
        End Sub
        ' << radtaskboard-events-block_1-vb

        ' >> radtaskboard-events-block_2-vb
        Private Sub TaskBoard_AutoGeneratingItem(sender As Object, e As TaskBoardAutoGeneratingItemEventArgs)
            Dim cardModel = e.Item
        End Sub
        ' << radtaskboard-events-block_2-vb

        ' >> radtaskboard-events-block_3-vb
        Private Sub RadTaskBoard_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If e.AddedItems.Count > 0 Then
                Dim selectedItem = e.AddedItems(0)
            End If
        End Sub
        ' << radtaskboard-events-block_3-vb

    End Class
End Namespace
