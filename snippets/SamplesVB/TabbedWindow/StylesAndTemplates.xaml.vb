Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TabbedWindow
    Public Partial Class StylesAndTemplates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radtabbedwindow-styles-and-templates-block_3-vb
    Public Class MyTabItemStyleSelector
        Inherits StyleSelector
        Public Property ProgressStyle As Style
        Public Property NormalStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim tab = TryCast(item, Global.DataBinding.Tab)
            If tab.Header.Contains("Progress") Then
                Return ProgressStyle
            End If

            Return NormalStyle
        End Function
    End Class
    ' << radtabbedwindow-styles-and-templates-block_3-vb
End Namespace
