Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class AxesLabel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-axes-label-defining_the_template_selector-xaml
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
        ' << radchartview-axes-label-defining_the_template_selector-xaml
    End Class
End Namespace
