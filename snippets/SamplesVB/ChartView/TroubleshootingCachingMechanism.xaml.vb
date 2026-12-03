Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class TroubleshootingCachingMechanism
        Inherits Window
        Private axis As LinearAxis
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-troubleshooting-caching-mechanism-example_1_updating_the_chart_s_api_by_resetting_the_labeltemplate-vb
            ' change the size here

            Dim template = axis.LabelTemplate
            axis.LabelTemplate = Nothing
            axis.LabelTemplate = template
            ' << radchartview-troubleshooting-caching-mechanism-example_1_updating_the_chart_s_api_by_resetting_the_labeltemplate-vb
        End Sub


    End Class
End Namespace
