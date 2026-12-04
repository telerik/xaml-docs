Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Callout
    Public Partial Class FeaturesPopupusageCalloutpopupservice
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcallout-features-popupusage-calloutpopupservice-example_1_disable_animation-vb
            CalloutPopupService.IsAnimationEnabled = False

            ' << radcallout-features-popupusage-calloutpopupservice-example_1_disable_animation-vb
        End Sub



    End Class
End Namespace
