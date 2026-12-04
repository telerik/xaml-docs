Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Callout
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcallout-getting-started-example_3_setting_radcallout_in_code_behind-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout"
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-getting-started-example_3_setting_radcallout_in_code_behind-vb
    End Class
End Namespace
