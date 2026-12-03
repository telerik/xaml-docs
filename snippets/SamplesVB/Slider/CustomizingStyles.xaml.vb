Imports System.Windows
Imports System.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.Slider
    Public Partial Class CustomizingStyles
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radslider-customizing-styles-block_11-vb
    Public Class TickTemplateSelector
        Inherits DataTemplateSelector
        Public Property EllipseTemplate As DataTemplate
        Public Property EmptyTemplate As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim tick = Convert.ToDouble(item)
            If tick Mod 4 = 0.0 Then
                Return EllipseTemplate
            Else
                Return EmptyTemplate
            End If
        End Function
    End Class
    ' << radslider-customizing-styles-block_11-vb

End Namespace
