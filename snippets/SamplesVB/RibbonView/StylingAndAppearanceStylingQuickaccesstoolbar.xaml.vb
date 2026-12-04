Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class StylingAndAppearanceStylingQuickaccesstoolbar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class

    ' >> radribbonview-styling-and-appearance-styling-quickaccesstoolbar-block_3-vb
    Public Class QATItemContainerStyleSelector
        Inherits StyleSelector
        Public Property SaveStyle As Style
        Public Property PrintStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim button = TryCast(item, RadRibbonButton)
            If button IsNot Nothing Then
                If Equals(button.Text, "Save") Then
                    Return SaveStyle
                ElseIf Equals(button.Text, "Print") Then
                    Return PrintStyle
                End If
            End If

            Return MyBase.SelectStyle(item, container)
        End Function
    End Class
    ' << radribbonview-styling-and-appearance-styling-quickaccesstoolbar-block_3-vb
End Namespace
