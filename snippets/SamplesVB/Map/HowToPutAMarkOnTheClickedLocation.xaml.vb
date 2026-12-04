Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToPutAMarkOnTheClickedLocation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-how-to-put-a-mark-on-the-clicked-location-block_2-vb
        Private Sub radMap_MapMouseClick(sender As Object, eventArgs As MapMouseRoutedEventArgs)
            Me.informationLayer.Items.Clear()
            Me.informationLayer.Items.Add(eventArgs.Location)
        End Sub
        ' << radmap-how-to-put-a-mark-on-the-clicked-location-block_2-vb

    End Class
End Namespace
