Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class HowToChangeTheDefaultTheme
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowThemedWindow()
            ' >> radwindow-how-to-change-the-default-theme-block_3-vb
            Dim window = New RadWindow() With {
    .Width = 300,
    .Height = 300
}
            window.Show()
            ' << radwindow-how-to-change-the-default-theme-block_3-vb
        End Sub

        Private Sub ShowWindowWithStyleManagerTheme()
            ' >> radwindow-how-to-change-the-default-theme-block_7-vb
            Dim window = New RadWindow() With {
    .Width = 300,
    .Height = 300
}
            Call StyleManager.SetTheme(window, New Window8Theme())

            window.Show()
            ' << radwindow-how-to-change-the-default-theme-block_7-vb
        End Sub

        Private Sub SetApplicationTheme()
            ' >> radwindow-how-to-change-the-default-theme-block_9-vb
            StyleManager.ApplicationTheme = New Window8Theme()
            Me.InitializeComponent()
            ' << radwindow-how-to-change-the-default-theme-block_9-vb
        End Sub

    End Class
    Friend Class Window8Theme
        Inherits Theme
    End Class

End Namespace
