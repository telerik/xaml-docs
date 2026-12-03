Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class StylesAndTemplatesStylingTheRadwindow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ApplyCustomStyle()
            ' >> radwindow-styles-and-templates-styling-the-radwindow-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Style = CType(Resources("CustomRadWindowStyle"), Style)
            ' << radwindow-styles-and-templates-styling-the-radwindow-block_2-vb
        End Sub

        Private Sub ApplyCustomTemplate()
            ' >> radwindow-styles-and-templates-styling-the-radwindow-block_4-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Template = CType(Resources("CustomRadWindowTemplate"), ControlTemplate)
            ' << radwindow-styles-and-templates-styling-the-radwindow-block_4-vb
        End Sub

    End Class
End Namespace
