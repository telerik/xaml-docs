Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub RadWindowSamples()
            ' >> radwindow-getting-started-block_3-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Width = 400
            radWindow.Height = 300
            ' << radwindow-getting-started-block_3-vb

            ' >> radwindow-getting-started-block_5-vb
            radWindow.Show()
            ' << radwindow-getting-started-block_5-vb

            ' >> radwindow-getting-started-block_7-vb
            Dim grid As Grid = New Grid()
            grid.Background = New SolidColorBrush(Color.FromArgb(255, 240, 255, 255))
            radWindow.Content = grid
            ' << radwindow-getting-started-block_7-vb

            ' >> radwindow-getting-started-block_9-vb
            RadWindow.Alert("Hello!")
            ' << radwindow-getting-started-block_9-vb

            ' >> radwindow-getting-started-block_11-vb
            Call RadWindow.Confirm(New DialogParameters() With {
    .Content = "Are you sure?"
})
            ' << radwindow-getting-started-block_11-vb

            ' >> radwindow-getting-started-block_13-vb
            Call RadWindow.Prompt(New DialogParameters() With {
    .Content = "Enter your name:"
})
            ' << radwindow-getting-started-block_13-vb
        End Sub

    End Class

    Public Class RadWindowControl
        Inherits RadWindow
    End Class
End Namespace
