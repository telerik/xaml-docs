Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesWraparound
        Inherits Window
        Private myRadMap As RadMap
        Private standardLocation As Location

        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-wraparound-block_2-vb
            Dim shiftedLocation = myRadMap.GetShiftedLocation(standardLocation)
            ' << radmap-features-wraparound-block_2-vb

            ' >> radmap-features-wraparound-block_3-vb
            Dim desiredLocation = myRadMap.GetCoercedLocation(shiftedLocation)
            ' << radmap-features-wraparound-block_3-vb
        End Sub



    End Class
End Namespace
