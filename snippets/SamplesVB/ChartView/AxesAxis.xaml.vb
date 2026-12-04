Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class AxesAxis
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class

    ' >> radchartview-axes-axis-binarytemplateselector_definition-vb
    Public Class BinaryTemplateSelector
        Inherits DataTemplateSelector
        Public Property Template1 As DataTemplate
        Public Property Template2 As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim tmp = Template1
            Template1 = Template2
            Template2 = tmp
            Return tmp
        End Function
    End Class
    ' << radchartview-axes-axis-binarytemplateselector_definition-vb
End Namespace
