Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.StepProgressBar
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radstepprogressbar-events-block_1-vb
        Private Sub RadStepProgressBar_StepClicked(sender As Object, e As Telerik.Windows.Controls.StepProgressBar.StepClickedEventArgs)
            Dim clickedItem = e.ClickedItem
            Dim newProgress = e.NewProgress
            Dim isSelectionCanceled = e.CancelSelection ' You can set the CancelSelection property to True in order to stop the selection of the step.
        End Sub
        ' << radstepprogressbar-events-block_1-vb

        ' >> radstepprogressbar-events-block_2-vb
        Private Sub RadStepProgressBar_SelectionChanged(sender As Object, e As Telerik.Windows.Controls.StepProgressBar.StepSelectionChangedEventArgs)
            Dim stepProgressBar = CType(sender, RadStepProgressBar)
            Dim selectedItem = stepProgressBar.SelectedItem ' This can contain a RadStepProgressBarItem if the Items collection is populated, or any other object type if the ItemsSource is used.
            Dim newProgress = e.NewProgress
        End Sub
        ' << radstepprogressbar-events-block_2-vb

    End Class
End Namespace
