Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesZooming
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-features-zooming-enabling_zooming_in_code_behind-vb
            Me.radGridView.EnableMouseWheelScaling = True
            ' << radgridview-features-zooming-enabling_zooming_in_code_behind-vb

            ' >> radgridview-features-zooming-setting_the_scalefactor_property_in_code_behind-vb
            Me.radGridView.ScaleFactor = 2
            ' << radgridview-features-zooming-setting_the_scalefactor_property_in_code_behind-vb
        End Sub


    End Class
End Namespace
