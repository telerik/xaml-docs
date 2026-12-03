Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimeline-features-selection-block_3-vb
        Private Sub RadTimeline_SelectionChanged(sender As Object, e As SelectionChangeEventArgs)
            Dim selectedItem = TryCast(sender, RadTimeline).SelectedItem

            If selectedItem IsNot Nothing Then
                'Do something with the selected item.
            End If
        End Sub
        ' << radtimeline-features-selection-block_3-vb

    End Class
End Namespace
