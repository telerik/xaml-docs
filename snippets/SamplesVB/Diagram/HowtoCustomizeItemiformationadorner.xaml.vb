Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomizeItemiformationadorner
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    ' >> raddiagram-howto-customize-itemiformationadorner-block_5-vb
    Public Class MyTemplateSelector
        Inherits DataTemplateSelector
        Public Property SizeTemplate As DataTemplate
        Public Property PositionTemplate As DataTemplate
        Public Property RotationTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If TypeOf item Is Point Then
                Return PositionTemplate
            ElseIf TypeOf item Is Size Then
                Return SizeTemplate
            ElseIf TypeOf item Is Double Then
                Return RotationTemplate
            Else
                Return Nothing
            End If
        End Function
    End Class
    ' << raddiagram-howto-customize-itemiformationadorner-block_5-vb
End Namespace
