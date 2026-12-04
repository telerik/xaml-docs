Imports System.Windows

Namespace WpfApplication.SamplesCS.BusyIndicator
    Public Partial Class FeaturesDelayedDisplay
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbusyindicator-features-delayed-display-enable_radbusyindicator-vb
        Private Sub showIndicatorButton_Click(sender As Object, e As RoutedEventArgs)
            Me.radBusyIndicator.IsBusy = True
        End Sub
        ' << radbusyindicator-features-delayed-display-enable_radbusyindicator-vb
    End Class
End Namespace
