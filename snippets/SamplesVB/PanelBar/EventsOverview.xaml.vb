Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpanelbar-events-overview-block_1-vb
        Private Sub RadPanelBar_PreviewDragEnded(sender As Object, e As RadTreeViewDragEndedEventArgs)
            e.Handled = True
        End Sub
        ' << radpanelbar-events-overview-block_1-vb

    End Class
End Namespace
