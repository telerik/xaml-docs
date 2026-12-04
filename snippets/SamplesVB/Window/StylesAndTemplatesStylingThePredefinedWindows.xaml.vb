Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class StylesAndTemplatesStylingThePredefinedWindows
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radwindow-styles-and-templates-styling-the-predefined-windows-block_3-vb
            Dim parameters As DialogParameters = New DialogParameters()
            parameters.ContentStyle = TryCast(Resources("RadAlertStyle"), Style)
            parameters.Content = "Hello"
            RadWindow.Alert(parameters)
            ' << radwindow-styles-and-templates-styling-the-predefined-windows-block_3-vb
        End Sub

        Private Sub WrapperClass()
            ' >> radwindow-styles-and-templates-styling-the-predefined-windows-block_6-vb
            Call RadWindow.Alert(New DialogParameters() With {
    .Content = "Hello",
    .IconTemplate = TryCast(Resources("IconTemplate"), DataTemplate)
})
            ' << radwindow-styles-and-templates-styling-the-predefined-windows-block_6-vb

            ' >> radwindow-styles-and-templates-styling-the-predefined-windows-block_9-vb
            Call RadWindow.Alert(New DialogParameters() With {
    .Content = "Hello",
    .WindowStyle = TryCast(Global.SamplesCS.App.Current.Resources("RadAlertWindowStyle"), Style)
})
            ' << radwindow-styles-and-templates-styling-the-predefined-windows-block_9-vb
        End Sub
    End Class
End Namespace
