Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtaskboard-features-selection-block_3-vb
            Me.radTaskBoard.CanUserSelect = False
            ' << radtaskboard-features-selection-block_3-vb
        End Sub



        ' >> radtaskboard-features-selection-block_5-vb
        Private Sub SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            Dim selectedItem = e.AddedItems(0)
        End Sub
        ' << radtaskboard-features-selection-block_5-vb

    End Class
End Namespace
