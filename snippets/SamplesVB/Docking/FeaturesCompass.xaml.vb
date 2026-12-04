Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Docking
Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesCompass
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class CompassSample
        Inherits Window
        Private radDocking As RadDocking = New RadDocking()

        Private Sub InitializeComponent()
        End Sub

        ' >> raddocking-features-compass-example_1_handling_the_previewshowcompass_event-vb

        Public Sub New()
            InitializeComponent()

            AddHandler radDocking.PreviewShowCompass, New EventHandler(Of PreviewShowCompassEventArgs)(AddressOf radDocking_PreviewShowCompass)
        End Sub

        Private Sub radDocking_PreviewShowCompass(sender As Object, e As PreviewShowCompassEventArgs)
            ' The Compass property of the event arguments allows you to check whether the event is thrown for the Compass or the RootCompass
            If TypeOf e.Compass Is RootCompass Then
                e.Compass.IsLeftIndicatorVisible = False
                e.Compass.IsRightIndicatorVisible = False
            End If
        End Sub
        ' << raddocking-features-compass-example_1_handling_the_previewshowcompass_event-vb
    End Class
End Namespace
