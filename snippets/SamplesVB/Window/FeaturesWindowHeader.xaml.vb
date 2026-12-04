Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesWindowHeader
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetHeaderText()
            ' >> radwindow-features-window-header-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Header = "My RadWindow"
            ' << radwindow-features-window-header-block_2-vb
        End Sub

        Private Sub SetHeaderTemplate()
            ' >> radwindow-features-window-header-block_5-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.HeaderTemplate = TryCast(Resources("WindowHeaderTemplate"), DataTemplate)
            ' << radwindow-features-window-header-block_5-vb
        End Sub

    End Class
End Namespace
