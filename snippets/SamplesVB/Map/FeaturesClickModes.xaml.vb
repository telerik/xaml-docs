Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesClickModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-click-modes-block_3-vb
        Private Sub radMap_MapMouseClick(sender As Object, e As MapMouseRoutedEventArgs)
            'implement logic regarding single click here
        End Sub
        Private Sub radMap_MapMouseDoubleClick(sender As Object, e As MapMouseRoutedEventArgs)
            'implement logic regarding double click here
        End Sub
        ' << radmap-features-click-modes-block_3-vb

    End Class
End Namespace
