Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToBringALocationIntoView
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-how-to-bring-a-location-into-view-block_2-vb
        Private Sub BringLocationIntoView(desiredLocation As Location)
            Me.radMap.Center = desiredLocation
        End Sub
        ' << radmap-how-to-bring-a-location-into-view-block_2-vb

    End Class
End Namespace
