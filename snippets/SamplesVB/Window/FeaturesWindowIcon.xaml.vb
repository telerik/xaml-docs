Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media.Imaging
Imports System

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesWindowIcon
        Inherits Window


        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetIconFromImage()
            ' >> radwindow-features-window-icon-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Icon = New Image() With {
    .Source = New BitmapImage(New Uri("../../Images/WindowIcon.png", UriKind.Relative))
}
            ' << radwindow-features-window-icon-block_2-vb
        End Sub

        Private Sub SetIconTemplate()
            ' >> radwindow-features-window-icon-block_5-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.IconTemplate = TryCast(Resources("WindowIconTemplate"), DataTemplate)
            ' << radwindow-features-window-icon-block_5-vb
        End Sub

        Private Sub SetIconMargin()
            ' >> radwindow-features-window-icon-block_8-vb
            Me.radWindow.IconMargin = New Thickness(5, 0, 0, 0)
            ' << radwindow-features-window-icon-block_8-vb
        End Sub

    End Class
End Namespace
